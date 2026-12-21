using System.Reflection;

namespace NovaPlay;

/// <summary>
/// Configurazione centrale di NovaPlay.
/// 
/// Per cambiare versione nelle future release, modifica solo &lt;Version&gt; dentro NovaPlay.csproj.
/// </summary>
public static class AppConfig
{
    public const string GitHubOwner = "notargi";
    public const string GitHubRepo = "NovaPlay";

    public static string AppVersion { get; } = ReadAppVersion();

    public static bool IsGitHubConfigured =>
        !string.IsNullOrWhiteSpace(GitHubOwner) &&
        !GitHubOwner.Equals("notargi", StringComparison.OrdinalIgnoreCase);

    private static string ReadAppVersion()
    {
        try
        {
            var asm = Assembly.GetExecutingAssembly();
            var info = asm.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;
            if (!string.IsNullOrWhiteSpace(info))
            {
                int plusIdx = info.IndexOf('+');
                if (plusIdx > 0) info = info[..plusIdx];
                return info.Trim();
            }

            var ver = asm.GetName().Version;
            if (ver != null)
                return $"{ver.Major}.{ver.Minor}.{Math.Max(0, ver.Build)}";
        }
        catch
        {
        }
        return "1.0.0";
    }
}
