using NovaPlay.Controls;
using NovaPlay.Models;
using NovaPlay.Services;

namespace NovaPlay.Forms;

public sealed class UpdateProgressForm : Form
{
    private readonly UpdateService _updateService;
    private readonly AppUpdateInfo _update;
    private readonly bool _soundEnabled;
    private readonly ThemePalette _palette;
    private readonly CancellationTokenSource _cts = new();

    private Label _lblTitle = null!;
    private Label _lblStatus = null!;
    private ProgressBar _progressBar = null!;
    private AccessibleButton _btnCancel = null!;

    public bool UpdateLaunched { get; private set; }

    public UpdateProgressForm(UpdateService updateService, AppUpdateInfo update, AppSettings settings)
    {
        _updateService = updateService;
        _update = update;
        _soundEnabled = settings.SoundEffectsEnabled;
        _palette = settings.GetPalette();

        float scale = settings.GetScaleFactor();

        Text = $"Aggiornamento NovaPlay {update.Version}";
        BackColor = _palette.WindowBg;
        ForeColor = _palette.TextPrimary;
        Size = new Size((int)(620 * Math.Min(scale, 1.25f)), (int)(260 * Math.Min(scale, 1.25f)));
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;

        try
        {
            string iconPath = Path.Combine(AppContext.BaseDirectory, "Assets", "novaplay.ico");
            if (File.Exists(iconPath))
                Icon = new Icon(iconPath);
        }
        catch { }

        BuildUi(scale);
        Shown += async (_, _) => await RunUpdateAsync();
        FormClosing += (_, _) => _cts.Cancel();
    }

    private void BuildUi(float scale)
    {
        var panel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = _palette.WindowBg,
            Padding = new Padding(22, 18, 22, 18)
        };

        _lblTitle = new Label
        {
            Dock = DockStyle.Top,
            Height = (int)(44 * scale),
            ForeColor = _palette.TextAccent,
            Font = new Font("Segoe UI", 13f * scale, FontStyle.Bold),
            Text = $"Aggiornamento NovaPlay alla versione {_update.Version} in corso...",
            TextAlign = ContentAlignment.MiddleLeft
        };

        _lblStatus = new Label
        {
            Dock = DockStyle.Top,
            Height = (int)(42 * scale),
            ForeColor = _palette.TextPrimary,
            Font = new Font("Segoe UI", 11f * scale, FontStyle.Regular),
            Text = "Scaricamento in corso: 0%. NovaPlay si riavvierà da solo al termine.",
            TextAlign = ContentAlignment.MiddleLeft
        };

        _progressBar = new ProgressBar
        {
            Dock = DockStyle.Top,
            Height = 28,
            Minimum = 0,
            Maximum = 100,
            Style = ProgressBarStyle.Continuous
        };

        var spacer = new Panel { Dock = DockStyle.Top, Height = 16 };

        _btnCancel = new AccessibleButton
        {
            Text = "ANNULLA AGGIORNAMENTO",
            AccessibleName = "Annulla aggiornamento",
            Dock = DockStyle.Bottom,
            Height = (int)(46 * scale),
            Font = new Font("Segoe UI", 11f * scale, FontStyle.Bold)
        };
        _btnCancel.ApplyTheme(_palette);
        _btnCancel.Click += (_, _) =>
        {
            _cts.Cancel();
            Close();
        };

        panel.Controls.Add(_btnCancel);
        panel.Controls.Add(spacer);
        panel.Controls.Add(_progressBar);
        panel.Controls.Add(_lblStatus);
        panel.Controls.Add(_lblTitle);

        Controls.Add(panel);
    }

    private async Task RunUpdateAsync()
    {
        _btnCancel.Focus();
        ScreenReaderAnnouncer.Announce(
            this,
            $"Aggiornamento di NovaPlay alla versione {_update.Version} in corso. Attendere, il programma si riavvierà automaticamente al termine.",
            interrupt: true);

        bool announced50 = false;
        var prog = new Progress<int>(pct =>
        {
            if (IsDisposed) return;
            _progressBar.Value = Math.Clamp(pct, 0, 100);
            _lblStatus.Text = $"Scaricamento in corso: {pct}%. NovaPlay si riavvierà da solo al termine.";

            if (!announced50 && pct >= 50 && pct < 95)
            {
                announced50 = true;
                ScreenReaderAnnouncer.Announce(this, "Aggiornamento al 50 percento.");
            }
        });

        try
        {
            string installerPath = await _updateService.DownloadInstallerAsync(_update, prog, _cts.Token);
            if (IsDisposed) return;

            _progressBar.Value = 100;
            _btnCancel.Enabled = false;
            _lblStatus.Text = "Installazione silenziosa in corso... Riavvio automatico di NovaPlay.";
            ScreenReaderAnnouncer.Announce(
                this,
                "Scaricamento completato. Installazione in corso, NovaPlay si riaprirà automaticamente tra pochi secondi.",
                interrupt: true);

            await Task.Delay(500);
            UpdateService.LaunchSilentInstaller(installerPath);
            UpdateLaunched = true;
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (OperationCanceledException)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
        catch (Exception ex)
        {
            LogService.LogError("Aggiornamento automatico NovaPlay", ex);
            SoundFeedbackService.PlayError(_soundEnabled);
            ScreenReaderAnnouncer.Announce(this, "Aggiornamento non riuscito.", interrupt: true);
            MessageBox.Show(
                this,
                $"Impossibile completare l'aggiornamento automatico:\n{ex.Message}",
                "Errore aggiornamento",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            DialogResult = DialogResult.Abort;
            Close();
        }
    }
}
