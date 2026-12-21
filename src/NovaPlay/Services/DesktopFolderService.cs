using System.Diagnostics;
using System.Runtime.InteropServices;

namespace NovaPlay.Services;

public static class DesktopFolderService
{
    private const int SHCNE_ASSOCCHANGED = 0x08000000;
    private const uint SHCNF_IDLIST = 0x0000;

    [DllImport("shell32.dll")]
    private static extern void SHChangeNotify(int wEventId, uint uFlags, IntPtr dwItem1, IntPtr dwItem2);

    public static string DesktopPath =>
        Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);

    public static string MusicFolderPath =>
        Path.Combine(DesktopPath, "MUSICA SCARICATA");

    public static string VideoFolderPath =>
        Path.Combine(DesktopPath, "VIDEO SCARICATI");

    public static void EnsureDesktopFolders()
    {
        try
        {
            string assetsDir = Path.Combine(AppContext.BaseDirectory, "Assets");
            string musicIcon = Path.Combine(assetsDir, "folder_musica.ico");
            string videoIcon = Path.Combine(assetsDir, "folder_video.ico");

            bool changed1 = EnsureFolderWithIcon(MusicFolderPath, musicIcon, "Musica scaricata con NovaPlay");
            bool changed2 = EnsureFolderWithIcon(VideoFolderPath, videoIcon, "Video scaricati con NovaPlay");

            if (changed1 || changed2)
            {
                SHChangeNotify(SHCNE_ASSOCCHANGED, SHCNF_IDLIST, IntPtr.Zero, IntPtr.Zero);
            }
        }
        catch (Exception ex)
        {
            LogService.LogError("Creazione cartelle Desktop", ex);
        }
    }

    private static bool EnsureFolderWithIcon(string folderPath, string iconPath, string infoTip)
    {
        bool createdOrUpdated = false;

        if (!Directory.Exists(folderPath))
        {
            Directory.CreateDirectory(folderPath);
            createdOrUpdated = true;
        }

        if (!File.Exists(iconPath))
            return createdOrUpdated;

        string desktopIniPath = Path.Combine(folderPath, "desktop.ini");
        string desiredContent =
            "[.ShellClassInfo]\r\n" +
            $"IconResource={iconPath},0\r\n" +
            $"InfoTip={infoTip}\r\n";

        try
        {
            bool needsWrite = true;
            if (File.Exists(desktopIniPath))
            {
                string existing = File.ReadAllText(desktopIniPath);
                if (existing.Contains(iconPath, StringComparison.OrdinalIgnoreCase))
                    needsWrite = false;
            }

            if (needsWrite)
            {
                if (File.Exists(desktopIniPath))
                    File.SetAttributes(desktopIniPath, FileAttributes.Normal);

                File.WriteAllText(desktopIniPath, desiredContent);
                File.SetAttributes(desktopIniPath, FileAttributes.Hidden | FileAttributes.System);
                createdOrUpdated = true;
            }

            var dirAttrs = File.GetAttributes(folderPath);
            if ((dirAttrs & FileAttributes.ReadOnly) == 0)
            {
                File.SetAttributes(folderPath, dirAttrs | FileAttributes.ReadOnly);
                createdOrUpdated = true;
            }
        }
        catch
        {
        }

        return createdOrUpdated;
    }

    public static void OpenFolder(string folderPath)
    {
        EnsureDesktopFolders();
        if (!Directory.Exists(folderPath))
            Directory.CreateDirectory(folderPath);

        Process.Start(new ProcessStartInfo
        {
            FileName = "explorer.exe",
            Arguments = $"\"{folderPath}\"",
            UseShellExecute = true
        });
    }
}
