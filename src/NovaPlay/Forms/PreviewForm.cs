using LibVLCSharp.Shared;
using LibVLCSharp.WinForms;
using NovaPlay.Controls;
using NovaPlay.Models;
using NovaPlay.Services;

namespace NovaPlay.Forms;

public sealed class PreviewForm : Form
{
    private readonly string _videoTitle;
    private readonly string _streamUrl;
    private readonly ThemePalette _palette;

    private LibVLC? _libVLC;
    private MediaPlayer? _mediaPlayer;
    private VideoView? _videoView;

    private AccessibleButton _btnPlayPause = null!;
    private AccessibleButton _btnBack = null!;
    private AccessibleButton _btnForward = null!;
    private AccessibleButton _btnVolDown = null!;
    private AccessibleButton _btnVolUp = null!;
    private AccessibleButton _btnClose = null!;
    private Label _lblInfo = null!;
    private AccessibleButton[] _buttons = Array.Empty<AccessibleButton>();

    private int _volume = 85;

    public PreviewForm(string videoTitle, string streamUrl, AppSettings settings)
    {
        _videoTitle = videoTitle;
        _streamUrl = streamUrl;
        _palette = settings.GetPalette();
        float scale = Math.Min(settings.GetScaleFactor(), 1.30f);

        Text = $"NovaPlay — Anteprima: {videoTitle}";
        BackColor = _palette.WindowBg;
        ForeColor = _palette.TextPrimary;
        Size = new Size(940, 640);
        MinimumSize = new Size(780, 500);
        StartPosition = FormStartPosition.CenterParent;
        KeyPreview = true;

        try
        {
            string iconPath = Path.Combine(AppContext.BaseDirectory, "Assets", "novaplay.ico");
            if (File.Exists(iconPath))
                Icon = new Icon(iconPath);
        }
        catch { }

        BuildUi(scale);
        Load += OnPreviewLoad;
        FormClosing += OnPreviewClosing;
    }

    private void BuildUi(float scale)
    {
        var bottomPanel = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = (int)(116 * scale),
            BackColor = _palette.StatusBg,
            Padding = new Padding(12, 8, 12, 10)
        };

        _lblInfo = new Label
        {
            Dock = DockStyle.Top,
            Height = (int)(30 * scale),
            ForeColor = _palette.TextAccent,
            Font = new Font("Segoe UI", 10.5f * scale, FontStyle.Bold),
            Text = $"Caricamento anteprima: {_videoTitle}  |  Frecce Sinistra/Destra sui comandi, Spazio Pausa, Esc Chiudi",
            TextAlign = ContentAlignment.MiddleLeft,
            AccessibleName = "Stato anteprima"
        };

        var btnTable = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 6,
            RowCount = 1,
            BackColor = Color.Transparent,
            Padding = new Padding(0, 6, 0, 0)
        };
        btnTable.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        for (int i = 0; i < 6; i++)
            btnTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / 6f));

        float bf = 10.5f * scale;
        _btnPlayPause = CreateBtn("PAUSA", "Metti in pausa o riprendi la riproduzione (Spazio)", bf);
        _btnBack = CreateBtn("INDIETRO 10s", "Torna indietro di 10 secondi", bf);
        _btnForward = CreateBtn("AVANTI 10s", "Vai avanti di 10 secondi", bf);
        _btnVolDown = CreateBtn("VOLUME -", "Abbassa il volume", bf);
        _btnVolUp = CreateBtn("VOLUME +", "Alza il volume", bf);
        _btnClose = CreateBtn("CHIUDI", "Chiudi la finestra di anteprima (Esc)", bf);

        _btnPlayPause.Click += (_, _) => TogglePlayPause();
        _btnBack.Click += (_, _) => SeekRelative(-10_000);
        _btnForward.Click += (_, _) => SeekRelative(10_000);
        _btnVolDown.Click += (_, _) => ChangeVolume(-10);
        _btnVolUp.Click += (_, _) => ChangeVolume(+10);
        _btnClose.Click += (_, _) => Close();

        _buttons = new[] { _btnPlayPause, _btnBack, _btnForward, _btnVolDown, _btnVolUp, _btnClose };

        for (int i = 0; i < _buttons.Length; i++)
        {
            _buttons[i].TabIndex = i;
            _buttons[i].ApplyTheme(_palette);
            btnTable.Controls.Add(_buttons[i], i, 0);
        }

        bottomPanel.Controls.Add(btnTable);
        bottomPanel.Controls.Add(_lblInfo);

        _videoView = new VideoView
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Black,
            TabStop = false
        };

        Controls.Add(_videoView);
        Controls.Add(bottomPanel);
    }

    private static AccessibleButton CreateBtn(string text, string desc, float fontSize)
    {
        return new AccessibleButton
        {
            Text = text,
            AccessibleName = text,
            AccessibleDescription = desc,
            Dock = DockStyle.Fill,
            Margin = new Padding(5, 2, 5, 2),
            Font = new Font("Segoe UI", fontSize, FontStyle.Bold)
        };
    }

    private void OnPreviewLoad(object? sender, EventArgs e)
    {
        try
        {
            _libVLC = new LibVLC("--no-video-title-show");
            _mediaPlayer = new MediaPlayer(_libVLC);
            _mediaPlayer.Volume = _volume;

            if (_videoView != null)
                _videoView.MediaPlayer = _mediaPlayer;

            using var media = new Media(_libVLC, _streamUrl, FromType.FromLocation);
            _mediaPlayer.Play(media);

            _lblInfo.Text = $"In riproduzione: {_videoTitle}  |  Volume {_volume}%";
            _btnPlayPause.Focus();
            ScreenReaderAnnouncer.Announce(this, $"Anteprima avviata: {_videoTitle}. Usa frecce sinistra e destra per i comandi, oppure Esc per chiudere.", interrupt: true);
        }
        catch (Exception ex)
        {
            LogService.LogError("Lettore anteprima LibVLC", ex);
            MessageBox.Show(
                this,
                $"Impossibile avviare il lettore di anteprima:\n{ex.Message}",
                "Errore Anteprima",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            Close();
        }
    }

    private void TogglePlayPause()
    {
        if (_mediaPlayer == null) return;

        if (_mediaPlayer.IsPlaying)
        {
            _mediaPlayer.Pause();
            _btnPlayPause.Text = "RIPRODUCI";
            _btnPlayPause.AccessibleName = "RIPRODUCI";
            _lblInfo.Text = $"In pausa: {_videoTitle}  |  Volume {_volume}%";
            ScreenReaderAnnouncer.Announce(this, "Riproduzione in pausa.", interrupt: true);
        }
        else
        {
            _mediaPlayer.Play();
            _btnPlayPause.Text = "PAUSA";
            _btnPlayPause.AccessibleName = "PAUSA";
            _lblInfo.Text = $"In riproduzione: {_videoTitle}  |  Volume {_volume}%";
            ScreenReaderAnnouncer.Announce(this, "Riproduzione ripresa.", interrupt: true);
        }
    }

    private void SeekRelative(long deltaMs)
    {
        if (_mediaPlayer == null || !_mediaPlayer.IsSeekable) return;
        long target = Math.Max(0, _mediaPlayer.Time + deltaMs);
        _mediaPlayer.Time = target;
        string msg = deltaMs > 0 ? "Avanti di 10 secondi." : "Indietro di 10 secondi.";
        ScreenReaderAnnouncer.Announce(this, msg, interrupt: true);
    }

    private void ChangeVolume(int delta)
    {
        if (_mediaPlayer == null) return;
        _volume = Math.Clamp(_volume + delta, 0, 100);
        _mediaPlayer.Volume = _volume;
        _lblInfo.Text = $"{(_mediaPlayer.IsPlaying ? "In riproduzione" : "In pausa")}: {_videoTitle}  |  Volume {_volume}%";
        ScreenReaderAnnouncer.Announce(this, $"Volume {_volume} percento.", interrupt: true);
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == Keys.Escape)
        {
            Close();
            return true;
        }

        if (keyData == Keys.Enter && ActiveControl is AccessibleButton activeBtn && activeBtn.Enabled)
        {
            activeBtn.PerformClick();
            return true;
        }

        if (keyData == Keys.Space && ActiveControl != _btnClose)
        {
            TogglePlayPause();
            return true;
        }

        if (keyData == Keys.Right || keyData == Keys.Left)
        {
            int idx = Array.IndexOf(_buttons, ActiveControl);
            if (idx < 0) idx = 0;
            int next = keyData == Keys.Right
                ? (idx + 1) % _buttons.Length
                : (idx - 1 + _buttons.Length) % _buttons.Length;

            _buttons[next].Focus();
            return true;
        }

        if (keyData == Keys.Up)
        {
            ChangeVolume(+10);
            return true;
        }

        if (keyData == Keys.Down)
        {
            ChangeVolume(-10);
            return true;
        }

        return base.ProcessCmdKey(ref msg, keyData);
    }

    private void OnPreviewClosing(object? sender, FormClosingEventArgs e)
    {
        var mp = _mediaPlayer;
        var vlc = _libVLC;
        _mediaPlayer = null;
        _libVLC = null;

        if (_videoView != null)
            _videoView.MediaPlayer = null;

        Task.Run(() =>
        {
            try { mp?.Stop(); } catch { }
            try { mp?.Dispose(); } catch { }
            try { vlc?.Dispose(); } catch { }
        });
    }
}
