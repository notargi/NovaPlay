using System.Diagnostics;
using System.Net.Http.Headers;
using System.Text.Json;
using NovaPlay.Models;

namespace NovaPlay.Services;

public sealed class UpdateService
{
    private static readonly HttpClient Http = CreateHttpClient();

    private static HttpClient CreateHttpClient()
    {
        var client = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
        client.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue("NovaPlay", AppConfig.AppVersion));
        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/vnd.github+json"));
        return client;
    }

    private static string StateDirectory =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "NovaPlay");

    private static string YtDlpStampFile =>
        Path.Combine(StateDirectory, "last_ytdlp_check.txt");

    public bool ShouldAutoUpdateYtDlp(int intervalDays = 7)
    {
        try
        {
            if (!File.Exists(YtDlpStampFile))
                return true;

            string raw = File.ReadAllText(YtDlpStampFile).Trim();
            if (DateTime.TryParse(raw, out DateTime lastCheck))
            {
                return (DateTime.UtcNow - lastCheck.ToUniversalTime()).TotalDays >= intervalDays;
            }
            return true;
        }
        catch
        {
            return false;
        }
    }

    public void MarkYtDlpChecked()
    {
        try
        {
            Directory.CreateDirectory(StateDirectory);
            File.WriteAllText(YtDlpStampFile, DateTime.UtcNow.ToString("O"));
        }
        catch
        {
        }
    }

    public async Task<AppUpdateInfo?> CheckForAppUpdateAsync(CancellationToken ct)
    {
        if (!AppConfig.IsGitHubConfigured)
            return null;

        string apiUrl = $"https://api.github.com/repos/{AppConfig.GitHubOwner}/{AppConfig.GitHubRepo}/releases/latest";
        using var response = await Http.GetAsync(apiUrl, ct);
        if (!response.IsSuccessStatusCode)
            return null;

        string json = await response.Content.ReadAsStringAsync(ct);
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;

        string tagName = root.TryGetProperty("tag_name", out var tagProp) && tagProp.ValueKind == JsonValueKind.String
            ? tagProp.GetString() ?? string.Empty
            : string.Empty;

        string cleanRemote = tagName.Trim().TrimStart('v', 'V');
        if (!Version.TryParse(cleanRemote, out Version? remoteVer) ||
            !Version.TryParse(AppConfig.AppVersion, out Version? localVer))
        {
            return null;
        }

        if (remoteVer <= localVer)
            return null;

        string? installerUrl = null;
        string? installerName = null;

        if (root.TryGetProperty("assets", out var assets) && assets.ValueKind == JsonValueKind.Array)
        {
            foreach (var asset in assets.EnumerateArray())
            {
                string name = asset.TryGetProperty("name", out var n) && n.ValueKind == JsonValueKind.String
                    ? n.GetString() ?? string.Empty
                    : string.Empty;

                string dlUrl = asset.TryGetProperty("browser_download_url", out var u) && u.ValueKind == JsonValueKind.String
                    ? u.GetString() ?? string.Empty
                    : string.Empty;

                if (name.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(dlUrl))
                {
                    installerName = name;
                    installerUrl = dlUrl;
                    if (name.Contains("Setup", StringComparison.OrdinalIgnoreCase))
                        break;
                }
            }
        }

        if (string.IsNullOrWhiteSpace(installerUrl) || string.IsNullOrWhiteSpace(installerName))
            return null;

        string notes = root.TryGetProperty("body", out var bodyProp) && bodyProp.ValueKind == JsonValueKind.String
            ? bodyProp.GetString() ?? string.Empty
            : string.Empty;

        return new AppUpdateInfo(cleanRemote, installerUrl, installerName, notes);
    }

    public async Task<string> DownloadInstallerAsync(
        AppUpdateInfo update,
        IProgress<int>? progress,
        CancellationToken ct)
    {
        string tempPath = Path.Combine(Path.GetTempPath(), update.FileName);

        using var response = await Http.GetAsync(update.DownloadUrl, HttpCompletionOption.ResponseHeadersRead, ct);
        response.EnsureSuccessStatusCode();

        long? totalBytes = response.Content.Headers.ContentLength;
        await using var input = await response.Content.ReadAsStreamAsync(ct);
        await using (var output = new FileStream(tempPath, FileMode.Create, FileAccess.Write, FileShare.None, 81920, useAsync: true))
        {
            var buffer = new byte[81920];
            long totalRead = 0;
            int read;
            while ((read = await input.ReadAsync(buffer, ct)) > 0)
            {
                await output.WriteAsync(buffer.AsMemory(0, read), ct);
                totalRead += read;
                if (totalBytes.HasValue && totalBytes.Value > 0)
                {
                    int pct = (int)Math.Clamp(totalRead * 100 / totalBytes.Value, 0, 100);
                    progress?.Report(pct);
                }
            }
        }

        return tempPath;
    }

    /// <summary>
    /// Avvia l'installer Inno Setup in modalita 100% silenziosa (zero clic):
    /// aggiorna i file in pochi secondi e riapre automaticamente NovaPlay aggiornato.
    /// </summary>
    public static void LaunchSilentInstaller(string installerPath)
    {
        LogService.LogInfo($"Avvio installazione silenziosa aggiornamento: {installerPath}");
        Process.Start(new ProcessStartInfo
        {
            FileName = installerPath,
            Arguments = "/VERYSILENT /SUPPRESSMSGBOXES /NORESTART /CLOSEAPPLICATIONS /FORCECLOSEAPPLICATIONS",
            UseShellExecute = true
        });
    }
}
