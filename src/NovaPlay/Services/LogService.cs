using System.Diagnostics;

namespace NovaPlay.Services;

public static class LogService
{
    private static readonly object Sync = new();

    public static string LogDirectory =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "NovaPlay");

    public static string LogFilePath =>
        Path.Combine(LogDirectory, "novaplay.log");

    public static void LogInfo(string message) => Write("INFO", message);

    public static void LogError(string context, Exception ex) =>
        Write("ERRORE", $"{context}: {ex.Message}");

    public static void LogError(string context, string details) =>
        Write("ERRORE", $"{context}: {details}");

    private static void Write(string level, string message)
    {
        try
        {
            lock (Sync)
            {
                Directory.CreateDirectory(LogDirectory);

                // Mantieni il log leggero (max ~512 KB)
                if (File.Exists(LogFilePath) && new FileInfo(LogFilePath).Length > 512 * 1024)
                {
                    string backup = Path.Combine(LogDirectory, "novaplay_prev.log");
                    File.Move(LogFilePath, backup, overwrite: true);
                }

                string line = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{level}] {message}{Environment.NewLine}";
                File.AppendAllText(LogFilePath, line);
            }
        }
        catch
        {
        }
    }

    public static void OpenLogFile()
    {
        try
        {
            Directory.CreateDirectory(LogDirectory);
            if (!File.Exists(LogFilePath))
                File.WriteAllText(LogFilePath, $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [INFO] Log diagnostico NovaPlay {AppConfig.AppVersion}{Environment.NewLine}");

            Process.Start(new ProcessStartInfo
            {
                FileName = LogFilePath,
                UseShellExecute = true
            });
        }
        catch
        {
        }
    }
}
