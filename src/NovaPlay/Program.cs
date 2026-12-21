using NovaPlay.Forms;
using NovaPlay.Services;

namespace NovaPlay;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        // Mutex condiviso con Inno Setup (AppMutex) per gestire in modo pulito gli aggiornamenti silenziosi
        using var appMutex = new Mutex(false, "NovaPlay_SingleInstance_Mutex");

        ApplicationConfiguration.Initialize();

        try
        {
            LibVLCSharp.Shared.Core.Initialize();
        }
        catch (Exception ex)
        {
            LogService.LogError("Inizializzazione LibVLC", ex);
        }

        DesktopFolderService.EnsureDesktopFolders();
        Application.Run(new MainForm());

        GC.KeepAlive(appMutex);
    }
}
