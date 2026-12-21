using System.Diagnostics;
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using NovaPlay.Models;

namespace NovaPlay.Services;

public sealed class YouTubeService
{
    private static readonly Regex ProgressRegex = new(
        @"\[download\]\s+(\d+(?:\.\d+)?)%",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    private readonly object _procLock = new();
    private Process? _activeProcess;
    private bool _hasSelfUpdatedThisSession;

    public string ToolsDirectory
    {
        get
        {
            string localTools = Path.Combine(AppContext.BaseDirectory, "Tools");
            if (Directory.Exists(localTools) && File.Exists(Path.Combine(localTools, "yt-dlp.exe")))
                return localTools;

            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            for (int i = 0; i < 6 && dir != null; i++)
            {
                string candidate = Path.Combine(dir.FullName, "Tools");
                if (Directory.Exists(candidate) && File.Exists(Path.Combine(candidate, "yt-dlp.exe")))
                    return candidate;
                dir = dir.Parent;
            }

            if (Directory.Exists(localTools))
                return localTools;

            return AppContext.BaseDirectory;
        }
    }

    public string YtDlpPath => ResolveToolPath("yt-dlp.exe");
    public string FfmpegPath => ResolveToolPath("ffmpeg.exe");
    public string DenoPath => ResolveToolPath("deno.exe");

    private string ResolveToolPath(string exeName)
    {
        string candidate = Path.Combine(ToolsDirectory, exeName);
        if (File.Exists(candidate))
            return candidate;

        string rootCandidate = Path.Combine(AppContext.BaseDirectory, exeName);
        if (File.Exists(rootCandidate))
            return rootCandidate;

        return exeName;
    }

    public bool IsYtDlpAvailable() => File.Exists(YtDlpPath) || ExistsOnPath("yt-dlp.exe");
    public bool IsFfmpegAvailable() => File.Exists(FfmpegPath) || ExistsOnPath("ffmpeg.exe");
    public bool IsDenoAvailable() => File.Exists(DenoPath) || ExistsOnPath("deno.exe");

    private string BuildJsRuntimeArgs()
    {
        if (File.Exists(DenoPath))
            return $"--js-runtimes \"deno:{DenoPath}\" ";
        if (ExistsOnPath("deno.exe"))
            return "--js-runtimes deno ";
        return string.Empty;
    }

    private static bool ExistsOnPath(string exeName)
    {
        string? envPath = Environment.GetEnvironmentVariable("PATH");
        if (string.IsNullOrWhiteSpace(envPath)) return false;

        foreach (string dir in envPath.Split(Path.PathSeparator))
        {
            try
            {
                if (File.Exists(Path.Combine(dir.Trim(), exeName)))
                    return true;
            }
            catch { }
        }
        return false;
    }

    public void CancelCurrentOperation()
    {
        lock (_procLock)
        {
            if (_activeProcess != null)
            {
                try
                {
                    if (!_activeProcess.HasExited)
                        _activeProcess.Kill(entireProcessTree: true);
                }
                catch { }
            }
        }
    }

    public async Task<List<VideoItem>> SearchAsync(string query, int maxResults, CancellationToken ct)
    {
        EnsureYtDlp();

        string trimmed = query.Trim();
        bool isDirectUrl = trimmed.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
                        || trimmed.StartsWith("https://", StringComparison.OrdinalIgnoreCase);

        string targetArg = isDirectUrl
            ? $"\"{trimmed}\""
            : $"\"ytsearch{maxResults}:{trimmed.Replace("\"", "")}\"";

        string jsArgs = BuildJsRuntimeArgs();
        string args = isDirectUrl
            ? $"-4 {jsArgs}--dump-json --no-playlist --no-warnings --encoding utf-8 {targetArg}"
            : $"-4 {jsArgs}--dump-json --flat-playlist --no-warnings --encoding utf-8 {targetArg}";

        var results = new List<VideoItem>();
        var errorLines = new List<string>();

        int exitCode = await RunYtDlpAsync(
            args,
            onStdout: line =>
            {
                if (string.IsNullOrWhiteSpace(line) || !line.TrimStart().StartsWith("{"))
                    return;

                var item = ParseJsonVideo(line);
                if (item != null)
                    results.Add(item);
            },
            onStderr: err =>
            {
                if (!string.IsNullOrWhiteSpace(err))
                    errorLines.Add(err);
            },
            ct);

        ct.ThrowIfCancellationRequested();

        if (results.Count == 0 && exitCode != 0 && errorLines.Count > 0)
        {
            string errMsg = errorLines.Last();
            LogService.LogError("Ricerca YouTube", errMsg);
            throw new InvalidOperationException("Errore durante la ricerca su YouTube: " + errMsg);
        }

        return results;
    }

    public async Task<string> GetPreviewStreamUrlAsync(string videoUrl, CancellationToken ct)
    {
        EnsureYtDlp();

        string jsArgs = BuildJsRuntimeArgs();
        string argsPrimary =
            $"-4 {jsArgs}--extractor-args \"youtube:player_client=default,-web_embedded\" " +
            $"-f \"best[ext=mp4][vcodec!=none][acodec!=none]/best[vcodec!=none][acodec!=none]/best\" -g --no-playlist --no-warnings \"{videoUrl}\"";

        string? streamUrl = await GetFirstOutputLineAsync(argsPrimary, ct);
        if (!string.IsNullOrWhiteSpace(streamUrl) && streamUrl.StartsWith("http", StringComparison.OrdinalIgnoreCase))
            return streamUrl.Trim();

        string argsFallback = $"-4 {jsArgs}-f \"bestaudio/best\" -g --no-playlist --no-warnings \"{videoUrl}\"";
        streamUrl = await GetFirstOutputLineAsync(argsFallback, ct);

        if (!string.IsNullOrWhiteSpace(streamUrl) && streamUrl.StartsWith("http", StringComparison.OrdinalIgnoreCase))
            return streamUrl.Trim();

        LogService.LogError("Anteprima", $"Flusso non disponibile per {videoUrl}");
        throw new InvalidOperationException("Impossibile ottenere il flusso per l'anteprima di questo contenuto.");
    }

    public async Task DownloadAudioAsync(
        VideoItem item,
        string outputDirectory,
        IProgress<DownloadProgressInfo> progress,
        CancellationToken ct)
    {
        EnsureYtDlp();
        EnsureFfmpeg();

        Directory.CreateDirectory(outputDirectory);
        string outTemplate = Path.Combine(outputDirectory, "%(title).120s.%(ext)s");
        string ffmpegLocation = Path.GetDirectoryName(FfmpegPath) ?? ToolsDirectory;
        string jsArgs = BuildJsRuntimeArgs();

        string[] attempts =
        {
            $"-4 {jsArgs}--extractor-args \"youtube:player_client=default,-web_embedded\" " +
            $"-x --audio-format mp3 --audio-quality 0 " +
            $"--ffmpeg-location \"{ffmpegLocation}\" " +
            $"--no-playlist --newline --encoding utf-8 --no-warnings " +
            $"-o \"{outTemplate}\" \"{item.Url}\"",

            $"-4 {jsArgs}--no-cache-dir " +
            $"-x --audio-format mp3 --audio-quality 0 " +
            $"--ffmpeg-location \"{ffmpegLocation}\" " +
            $"--no-playlist --newline --encoding utf-8 --no-warnings " +
            $"-o \"{outTemplate}\" \"{item.Url}\""
        };

        await RunDownloadWithFallbackAsync(attempts, "Download audio", progress, ct);
    }

    public async Task DownloadVideoAsync(
        VideoItem item,
        string outputDirectory,
        VideoQualityPreference quality,
        IProgress<DownloadProgressInfo> progress,
        CancellationToken ct)
    {
        EnsureYtDlp();
        EnsureFfmpeg();

        Directory.CreateDirectory(outputDirectory);
        string outTemplate = Path.Combine(outputDirectory, "%(title).120s.%(ext)s");
        string ffmpegLocation = Path.GetDirectoryName(FfmpegPath) ?? ToolsDirectory;
        string jsArgs = BuildJsRuntimeArgs();
        int maxH = (int)quality;

        string[] attempts =
        {
            $"-4 {jsArgs}--extractor-args \"youtube:player_client=default,-web_embedded\" " +
            $"-f \"bestvideo[height<={maxH}]+bestaudio/best[height<={maxH}]/best\" " +
            $"-S \"ext:mp4:m4a,vcodec:h264\" " +
            $"--merge-output-format mp4 " +
            $"--ffmpeg-location \"{ffmpegLocation}\" " +
            $"--no-playlist --newline --encoding utf-8 --no-warnings " +
            $"-o \"{outTemplate}\" \"{item.Url}\"",

            $"-4 {jsArgs}--no-cache-dir " +
            $"-f \"bestvideo[height<={maxH}]+bestaudio/best\" " +
            $"--merge-output-format mp4 " +
            $"--ffmpeg-location \"{ffmpegLocation}\" " +
            $"--no-playlist --newline --encoding utf-8 --no-warnings " +
            $"-o \"{outTemplate}\" \"{item.Url}\"",

            $"-4 {jsArgs}--no-cache-dir --extractor-args \"youtube:player_client=default,-web_embedded,-android_sdkless\" " +
            $"-f \"best[ext=mp4]/best\" " +
            $"--recode-video mp4 " +
            $"--ffmpeg-location \"{ffmpegLocation}\" " +
            $"--no-playlist --newline --encoding utf-8 --no-warnings " +
            $"-o \"{outTemplate}\" \"{item.Url}\""
        };

        await RunDownloadWithFallbackAsync(attempts, "Download video", progress, ct);
    }

    private async Task RunDownloadWithFallbackAsync(
        string[] attemptArgsList,
        string label,
        IProgress<DownloadProgressInfo> progress,
        CancellationToken ct)
    {
        List<string> lastErrors = new();
        int lastExitCode = -1;

        for (int i = 0; i < attemptArgsList.Length; i++)
        {
            ct.ThrowIfCancellationRequested();
            if (i > 0)
            {
                progress.Report(new DownloadProgressInfo(0, $"{label}: nuovo tentativo automatico ({i + 1}/{attemptArgsList.Length})..."));
            }

            var errorLines = new List<string>();
            int exitCode = await RunYtDlpAsync(
                attemptArgsList[i],
                onStdout: line => ParseProgressLine(line, label, progress),
                onStderr: err =>
                {
                    if (!string.IsNullOrWhiteSpace(err))
                        errorLines.Add(err);
                },
                ct);

            ct.ThrowIfCancellationRequested();

            if (exitCode == 0)
                return;

            lastExitCode = exitCode;
            lastErrors = errorLines;
        }

        string details = lastErrors.Count > 0 ? lastErrors.Last() : $"Codice uscita {lastExitCode}";

        if (details.Contains("403", StringComparison.OrdinalIgnoreCase) && !_hasSelfUpdatedThisSession)
        {
            _hasSelfUpdatedThisSession = true;
            LogService.LogInfo("Rilevato HTTP 403: avvio aggiornamento automatico yt-dlp.");
            progress.Report(new DownloadProgressInfo(0, "Aggiornamento automatico motore YouTube in corso..."));
            try
            {
                await UpdateEngineAsync(ct);
                progress.Report(new DownloadProgressInfo(0, $"{label}: nuovo tentativo dopo aggiornamento motore..."));

                var retryErrors = new List<string>();
                int retryCode = await RunYtDlpAsync(
                    attemptArgsList[0],
                    onStdout: line => ParseProgressLine(line, label, progress),
                    onStderr: err => { if (!string.IsNullOrWhiteSpace(err)) retryErrors.Add(err); },
                    ct);

                ct.ThrowIfCancellationRequested();
                if (retryCode == 0)
                    return;

                if (retryErrors.Count > 0)
                    details = retryErrors.Last();
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                LogService.LogError("Auto-aggiornamento yt-dlp su 403", ex);
            }
        }

        if (!IsDenoAvailable() && details.Contains("403", StringComparison.OrdinalIgnoreCase))
        {
            details += Environment.NewLine +
                       "Suggerimento: manca deno.exe nella cartella Tools. Esegui 01_SCARICA_MOTORI.bat.";
        }

        LogService.LogError(label, details);
        throw new InvalidOperationException($"{label} non riuscito: {details}");
    }

    public async Task<string> UpdateEngineAsync(CancellationToken ct)
    {
        EnsureYtDlp();
        var lines = new List<string>();

        await RunYtDlpAsync(
            "-U",
            onStdout: l => { if (!string.IsNullOrWhiteSpace(l)) lines.Add(l.Trim()); },
            onStderr: l => { if (!string.IsNullOrWhiteSpace(l)) lines.Add(l.Trim()); },
            ct);

        string output = lines.Count > 0
            ? string.Join(Environment.NewLine, lines)
            : "Controllo aggiornamento completato.";

        LogService.LogInfo($"Aggiornamento yt-dlp: {output.Replace(Environment.NewLine, " | ")}");
        return output;
    }

    private async Task<string?> GetFirstOutputLineAsync(string args, CancellationToken ct)
    {
        string? firstUrl = null;
        await RunYtDlpAsync(
            args,
            onStdout: line =>
            {
                if (firstUrl == null && !string.IsNullOrWhiteSpace(line))
                    firstUrl = line.Trim();
            },
            onStderr: _ => { },
            ct);
        return firstUrl;
    }

    private static void ParseProgressLine(string line, string label, IProgress<DownloadProgressInfo> progress)
    {
        if (string.IsNullOrWhiteSpace(line))
            return;

        if (line.Contains("[ExtractAudio]", StringComparison.OrdinalIgnoreCase) ||
            line.Contains("[Merger]", StringComparison.OrdinalIgnoreCase) ||
            line.Contains("[VideoConvertor]", StringComparison.OrdinalIgnoreCase))
        {
            progress.Report(new DownloadProgressInfo(99, $"{label}: conversione finale in corso..."));
            return;
        }

        var match = ProgressRegex.Match(line);
        if (match.Success &&
            double.TryParse(match.Groups[1].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out double pct))
        {
            int value = Math.Clamp((int)Math.Round(pct), 0, 100);
            progress.Report(new DownloadProgressInfo(value, $"{label}: {value}%"));
        }
    }

    private async Task<int> RunYtDlpAsync(
        string arguments,
        Action<string> onStdout,
        Action<string> onStderr,
        CancellationToken ct)
    {
        var psi = new ProcessStartInfo
        {
            FileName = YtDlpPath,
            Arguments = arguments,
            WorkingDirectory = ToolsDirectory,
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true,
            StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8
        };

        string currentPath = Environment.GetEnvironmentVariable("PATH") ?? string.Empty;
        psi.EnvironmentVariables["PATH"] = $"{ToolsDirectory}{Path.PathSeparator}{currentPath}";

        using var proc = new Process { StartInfo = psi, EnableRaisingEvents = true };

        lock (_procLock)
        {
            _activeProcess = proc;
        }

        using var reg = ct.Register(() =>
        {
            try
            {
                if (!proc.HasExited)
                    proc.Kill(entireProcessTree: true);
            }
            catch { }
        });

        try
        {
            proc.Start();

            var stdoutTask = Task.Run(async () =>
            {
                string? line;
                while ((line = await proc.StandardOutput.ReadLineAsync()) != null)
                {
                    onStdout(line);
                }
            }, CancellationToken.None);

            var stderrTask = Task.Run(async () =>
            {
                string? line;
                while ((line = await proc.StandardError.ReadLineAsync()) != null)
                {
                    onStderr(line);
                }
            }, CancellationToken.None);

            await Task.WhenAll(stdoutTask, stderrTask, proc.WaitForExitAsync(CancellationToken.None));
            return proc.ExitCode;
        }
        finally
        {
            lock (_procLock)
            {
                if (ReferenceEquals(_activeProcess, proc))
                    _activeProcess = null;
            }
        }
    }

    private static VideoItem? ParseJsonVideo(string jsonLine)
    {
        try
        {
            using var doc = JsonDocument.Parse(jsonLine);
            var root = doc.RootElement;

            string id = GetString(root, "id");
            string title = GetString(root, "title");
            if (string.IsNullOrWhiteSpace(title))
                return null;

            string channel = GetString(root, "channel");
            if (string.IsNullOrWhiteSpace(channel))
                channel = GetString(root, "uploader");
            if (string.IsNullOrWhiteSpace(channel))
                channel = "YouTube";

            string url = GetString(root, "webpage_url");
            if (string.IsNullOrWhiteSpace(url))
                url = GetString(root, "url");

            if (!string.IsNullOrWhiteSpace(url) && !url.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                url = $"https://www.youtube.com/watch?v={url}";
            else if (string.IsNullOrWhiteSpace(url) && !string.IsNullOrWhiteSpace(id))
                url = $"https://www.youtube.com/watch?v={id}";

            string durationText = string.Empty;
            if (root.TryGetProperty("duration", out var durProp) && durProp.ValueKind == JsonValueKind.Number)
            {
                double secs = durProp.GetDouble();
                if (secs > 0)
                {
                    var ts = TimeSpan.FromSeconds(secs);
                    durationText = ts.TotalHours >= 1
                        ? $"{(int)ts.TotalHours}:{ts.Minutes:D2}:{ts.Seconds:D2}"
                        : $"{ts.Minutes:D2}:{ts.Seconds:D2}";
                }
            }
            else
            {
                durationText = GetString(root, "duration_string");
            }

            return new VideoItem
            {
                Id = id,
                Title = title,
                Channel = channel,
                DurationText = durationText,
                Url = url
            };
        }
        catch
        {
            return null;
        }
    }

    private static string GetString(JsonElement el, string propName)
    {
        if (el.TryGetProperty(propName, out var p) && p.ValueKind == JsonValueKind.String)
            return p.GetString() ?? string.Empty;
        return string.Empty;
    }

    private void EnsureYtDlp()
    {
        if (!IsYtDlpAvailable())
        {
            throw new FileNotFoundException(
                "Motore yt-dlp.exe non trovato nella cartella Tools. Esegui 01_SCARICA_MOTORI.bat.");
        }
    }

    private void EnsureFfmpeg()
    {
        if (!IsFfmpegAvailable())
        {
            throw new FileNotFoundException(
                "Motore ffmpeg.exe non trovato nella cartella Tools. Necessario per salvare MP3 e MP4.");
        }
    }
}
