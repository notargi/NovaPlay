using System.Media;

namespace NovaPlay.Services;

/// <summary>
/// Riproduce segnali acustici discreti e non bloccanti per utenti non vedenti (JAWS/NVDA).
/// </summary>
public static class SoundFeedbackService
{
    public static void PlaySearchComplete(bool enabled)
    {
        if (!enabled) return;
        Task.Run(() =>
        {
            try
            {
                Console.Beep(784, 80);
                Console.Beep(1046, 110);
            }
            catch
            {
                try { SystemSounds.Asterisk.Play(); } catch { }
            }
        });
    }

    public static void PlayDownloadComplete(bool enabled)
    {
        if (!enabled) return;
        Task.Run(() =>
        {
            try
            {
                Console.Beep(659, 90);
                Console.Beep(880, 90);
                Console.Beep(1175, 160);
            }
            catch
            {
                try { SystemSounds.Asterisk.Play(); } catch { }
            }
        });
    }

    public static void PlayError(bool enabled)
    {
        if (!enabled) return;
        Task.Run(() =>
        {
            try
            {
                SystemSounds.Hand.Play();
            }
            catch
            {
                try { Console.Beep(320, 220); } catch { }
            }
        });
    }
}
