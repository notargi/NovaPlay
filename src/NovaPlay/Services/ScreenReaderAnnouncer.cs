using System.Windows.Forms.Automation;

namespace NovaPlay.Services;

/// <summary>
/// Invia notifiche vocali native via UI Automation a JAWS, NVDA e ZoomText senza spostare il focus.
/// </summary>
public static class ScreenReaderAnnouncer
{
    public static void Announce(Control? targetControl, string message, bool interrupt = false)
    {
        if (targetControl == null || targetControl.IsDisposed || string.IsNullOrWhiteSpace(message))
            return;

        void Raise()
        {
            try
            {
                if (!targetControl.IsHandleCreated || targetControl.IsDisposed)
                    return;

                var processing = interrupt
                    ? AutomationNotificationProcessing.ImportantMostRecent
                    : AutomationNotificationProcessing.MostRecent;

                targetControl.AccessibilityObject.RaiseAutomationNotification(
                    AutomationNotificationKind.ActionCompleted,
                    processing,
                    message);
            }
            catch
            {
            }
        }

        if (targetControl.InvokeRequired)
        {
            try { targetControl.BeginInvoke(Raise); } catch { }
        }
        else
        {
            Raise();
        }
    }
}
