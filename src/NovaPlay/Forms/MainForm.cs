using NovaPlay.Controls;
using NovaPlay.Models;
using NovaPlay.Services;

namespace NovaPlay.Forms;

public sealed class MainForm : Form
{
    private readonly YouTubeService _ytService = new();
    private readonly UpdateService _updateService = new();
    private AppSettings _settings;
    private ThemePalette _palette;
    private CancellationTokenSource? _currentCts;
    private bool _isBusy;

    // Menu superiore nativo Windows (accessibile con Alt su JAWS / NVDA)
    private MenuStrip _menuStrip = null!;
    private ToolStripMenuItem _miAutoUpdate = null!;
    private ToolStripMenuItem _miSoundEffects = null!;
    private ToolStripMenuItem _miThemeWhiteBlack = null!;
    private ToolStripMenuItem _miThemeBlackWhite = null!;
    private ToolStripMenuItem _miThemeYellowBlack = null!;
    private ToolStripMenuItem _miThemeGreenBlack = null!;
    private ToolStripMenuItem _miFontNormale = null!;
    private ToolStripMenuItem _miFontGrande = null!;
    private ToolStripMenuItem _miFontMoltoGrande = null!;
    private ToolStripMenuItem _miQuality720 = null!;
    private ToolStripMenuItem _miQuality1080 = null!;

    // Controlli principali
    private HeaderBanner _header = null!;
    private Panel _mainContainer = null!;
    private Panel _searchBoxBorder = null!;
    private TableLayoutPanel _row1Panel = null!;
    private TableLayoutPanel _row2Panel = null!;
    private Panel _statusPanel = null!;

    private Label _lblSearch = null!;
    private TextBox _txtSearch = null!;
    private AccessibleButton _btnSearch = null!;
    private AccessibleButton _btnCancel = null!;
    private AccessibleButton _btnSettings = null!;
    private AccessibleButton _btnGuide = null!;

    private AccessibleButton _btnPreview = null!;
    private AccessibleButton _btnDownloadAudio = null!;
    private AccessibleButton _btnDownloadVideo = null!;
    private AccessibleButton _btnOpenMusic = null!;
    private AccessibleButton _btnOpenVideo = null!;

    private ListBox _lstResults = null!;
    private Label _lblStatus = null!;
    private ProgressBar _progressBar = null!;

    private Control[] _row1Controls = Array.Empty<Control>();
    private AccessibleButton[] _row2Buttons = Array.Empty<AccessibleButton>();

    public MainForm()
    {
        _settings = SettingsService.Load();
        _palette = _settings.GetPalette();

        Text = "NovaPlay";
        BackColor = _palette.WindowBg;
        ForeColor = _palette.TextPrimary;
        Size = new Size(1220, 730);
        MinimumSize = new Size(1020, 620);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 11f, FontStyle.Regular);

        try
        {
            string iconPath = Path.Combine(AppContext.BaseDirectory, "Assets", "novaplay.ico");
            if (File.Exists(iconPath))
                Icon = new Icon(iconPath);
        }
        catch { }

        BuildMenu();
        BuildUi();
        ApplySettingsToUi();
        UpdateButtonsState();

        Shown += (_, _) =>
        {
            _txtSearch.Focus();
            ScreenReaderAnnouncer.Announce(
                this,
                "NovaPlay pronto. Scrivi cosa cercare su YouTube e premi Invio, oppure usa le frecce per spostarti tra i comandi.",
                interrupt: false);

            _ = RunStartupUpdateChecksAsync();
        };

        FormClosing += (_, _) =>
        {
            _currentCts?.Cancel();
            _ytService.CancelCurrentOperation();
        };
    }

    private void BuildMenu()
    {
        _menuStrip = new MenuStrip
        {
            Dock = DockStyle.Top,
            Padding = new Padding(8, 3, 8, 3),
            AccessibleName = "Barra dei menu principale"
        };

        // --- FILE ---
        var mFile = new ToolStripMenuItem("&File");
        var miOpenMusic = new ToolStripMenuItem("Apri cartella Musica scaricata", null, (_, _) => OpenMusicFolder());
        var miOpenVideo = new ToolStripMenuItem("Apri cartella Video scaricati", null, (_, _) => OpenVideoFolder());
        var miExit = new ToolStripMenuItem("Esci", null, (_, _) => Close()) { ShortcutKeyDisplayString = "Alt+F4" };
        mFile.DropDownItems.AddRange(new ToolStripItem[] { miOpenMusic, miOpenVideo, new ToolStripSeparator(), miExit });

        // --- IMPOSTAZIONI ---
        var mSettings = new ToolStripMenuItem("&Impostazioni");
        var miOpenSettings = new ToolStripMenuItem("Apri finestra Impostazioni...", null, (_, _) => OpenSettingsDialog())
        {
            ShortcutKeyDisplayString = "Ctrl+,"
        };

        _miAutoUpdate = new ToolStripMenuItem("Aggiornamenti automatici all'avvio") { CheckOnClick = false };
        _miAutoUpdate.Click += (_, _) =>
        {
            _settings.AutoUpdateEnabled = !_settings.AutoUpdateEnabled;
            SettingsService.Save(_settings);
            SyncMenuChecks();
            string stato = _settings.AutoUpdateEnabled ? "attivati" : "disattivati";
            SetStatusAndAnnounce($"Aggiornamenti automatici all'avvio {stato}.", interrupt: true);
        };

        _miSoundEffects = new ToolStripMenuItem("Segnali acustici di conferma") { CheckOnClick = false };
        _miSoundEffects.Click += (_, _) =>
        {
            _settings.SoundEffectsEnabled = !_settings.SoundEffectsEnabled;
            SettingsService.Save(_settings);
            SyncMenuChecks();
            string stato = _settings.SoundEffectsEnabled ? "attivati" : "disattivati";
            SetStatusAndAnnounce($"Segnali acustici {stato}.", interrupt: true);
        };

        var mColors = new ToolStripMenuItem("Colori schermata");
        _miThemeWhiteBlack = new ToolStripMenuItem("Bianco su Nero (Predefinito)", null, (_, _) => SetColorTheme(ColorTheme.BiancoSuNero));
        _miThemeBlackWhite = new ToolStripMenuItem("Nero su Bianco", null, (_, _) => SetColorTheme(ColorTheme.NeroSuBianco));
        _miThemeYellowBlack = new ToolStripMenuItem("Giallo su Nero", null, (_, _) => SetColorTheme(ColorTheme.GialloSuNero));
        _miThemeGreenBlack = new ToolStripMenuItem("Verde su Nero", null, (_, _) => SetColorTheme(ColorTheme.VerdeSuNero));
        mColors.DropDownItems.AddRange(new ToolStripItem[] { _miThemeWhiteBlack, _miThemeBlackWhite, _miThemeYellowBlack, _miThemeGreenBlack });

        var mFont = new ToolStripMenuItem("Dimensione caratteri");
        _miFontNormale = new ToolStripMenuItem("Normale", null, (_, _) => SetFontScale(FontScaleLevel.Normale));
        _miFontGrande = new ToolStripMenuItem("Grande", null, (_, _) => SetFontScale(FontScaleLevel.Grande));
        _miFontMoltoGrande = new ToolStripMenuItem("Molto grande", null, (_, _) => SetFontScale(FontScaleLevel.MoltoGrande));
        mFont.DropDownItems.AddRange(new ToolStripItem[] { _miFontNormale, _miFontGrande, _miFontMoltoGrande });

        var mQuality = new ToolStripMenuItem("Qualità video");
        _miQuality720 = new ToolStripMenuItem("Standard (720p - più veloce)", null, (_, _) => SetVideoQuality(VideoQualityPreference.Standard720p));
        _miQuality1080 = new ToolStripMenuItem("Alta (1080p HD)", null, (_, _) => SetVideoQuality(VideoQualityPreference.Alta1080p));
        mQuality.DropDownItems.AddRange(new ToolStripItem[] { _miQuality720, _miQuality1080 });

        mSettings.DropDownItems.AddRange(new ToolStripItem[]
        {
            miOpenSettings,
            new ToolStripSeparator(),
            _miAutoUpdate,
            _miSoundEffects,
            new ToolStripSeparator(),
            mColors,
            mFont,
            mQuality
        });

        // --- AIUTO ---
        var mHelp = new ToolStripMenuItem("&Aiuto");
        var miGuide = new ToolStripMenuItem("Guida rapida", null, (_, _) => OpenGuide()) { ShortcutKeyDisplayString = "F1" };
        var miCheckUpdate = new ToolStripMenuItem("Controlla aggiornamenti NovaPlay...", null, async (_, _) => await CheckAppUpdateManuallyAsync());
        var miUpdateYt = new ToolStripMenuItem("Aggiorna motore YouTube (yt-dlp)", null, async (_, _) => await UpdateYtDlpManuallyAsync());
        var miOpenLog = new ToolStripMenuItem("Apri file di log diagnostico", null, (_, _) => LogService.OpenLogFile());
        mHelp.DropDownItems.AddRange(new ToolStripItem[]
        {
            miGuide,
            new ToolStripSeparator(),
            miCheckUpdate,
            miUpdateYt,
            new ToolStripSeparator(),
            miOpenLog
        });

        _menuStrip.Items.AddRange(new ToolStripItem[] { mFile, mSettings, mHelp });
        MainMenuStrip = _menuStrip;
    }

    private void BuildUi()
    {
        _header = new HeaderBanner();

        _mainContainer = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(16, 10, 16, 10)
        };

        // --- RIGA 1: CERCA SU YOUTUBE + TextBox + CERCA + ANNULLA + IMPOSTAZIONI + GUIDA ---
        _row1Panel = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 52,
            ColumnCount = 6,
            RowCount = 1,
            BackColor = Color.Transparent,
            Margin = new Padding(0)
        };
        _row1Panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        _row1Panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 200));
        _row1Panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        _row1Panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 106));
        _row1Panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 118));
        _row1Panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 162));
        _row1Panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100));

        _lblSearch = new Label
        {
            Text = "CERCA SU YOUTUBE",
            BackColor = Color.Transparent,
            AutoSize = false,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Margin = new Padding(0, 0, 4, 0)
        };

        _searchBoxBorder = new Panel
        {
            Size = new Size(200, 38),
            Dock = DockStyle.Fill,
            Padding = new Padding(4, 5, 4, 4),
            Margin = new Padding(4, 4, 8, 4)
        };

        _txtSearch = new TextBox
        {
            Dock = DockStyle.Fill,
            BorderStyle = BorderStyle.None,
            TabIndex = 0,
            AccessibleName = "Cerca su YouTube",
            AccessibleDescription = "Scrivi il titolo del brano o del video e premi Invio, oppure Freccia Destra a fine testo per i pulsanti Cerca, Annulla, Impostazioni e Guida"
        };
        _txtSearch.TextChanged += (_, _) => UpdateButtonsState();
        _txtSearch.GotFocus += (_, _) => _searchBoxBorder.BackColor = _palette.InputFocusBorder;
        _txtSearch.LostFocus += (_, _) => _searchBoxBorder.BackColor = _palette.InputBorder;
        _searchBoxBorder.Controls.Add(_txtSearch);

        _btnSearch = new AccessibleButton
        {
            Text = "CERCA",
            AccessibleName = "Cerca su YouTube",
            AccessibleDescription = "Avvia la ricerca su YouTube",
            Dock = DockStyle.Fill,
            Margin = new Padding(3, 3, 3, 3),
            TabIndex = 1
        };
        _btnSearch.Click += async (_, _) => await StartSearchAsync();

        _btnCancel = new AccessibleButton
        {
            Text = "ANNULLA",
            AccessibleName = "Annulla",
            AccessibleDescription = "Annulla l'operazione in corso oppure svuota la ricerca",
            Dock = DockStyle.Fill,
            Margin = new Padding(3, 3, 3, 3),
            TabIndex = 2
        };
        _btnCancel.Click += (_, _) => HandleCancel();

        _btnSettings = new AccessibleButton
        {
            Text = "IMPOSTAZIONI",
            AccessibleName = "Impostazioni",
            AccessibleDescription = "Apre le impostazioni di NovaPlay (Ctrl+Virgola)",
            Dock = DockStyle.Fill,
            Margin = new Padding(3, 3, 3, 3),
            TabIndex = 3
        };
        _btnSettings.Click += (_, _) => OpenSettingsDialog();

        _btnGuide = new AccessibleButton
        {
            Text = "GUIDA",
            AccessibleName = "Guida",
            AccessibleDescription = "Apre la guida rapida di NovaPlay (F1)",
            Dock = DockStyle.Fill,
            Margin = new Padding(3, 3, 0, 3),
            TabIndex = 4
        };
        _btnGuide.Click += (_, _) => OpenGuide();

        _row1Panel.Controls.Add(_lblSearch, 0, 0);
        _row1Panel.Controls.Add(_searchBoxBorder, 1, 0);
        _row1Panel.Controls.Add(_btnSearch, 2, 0);
        _row1Panel.Controls.Add(_btnCancel, 3, 0);
        _row1Panel.Controls.Add(_btnSettings, 4, 0);
        _row1Panel.Controls.Add(_btnGuide, 5, 0);

        // --- RIGA 2: 5 PULSANTI GRANDI AZIONI ---
        _row2Panel = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 66,
            ColumnCount = 5,
            RowCount = 1,
            BackColor = Color.Transparent,
            Padding = new Padding(0, 10, 0, 8)
        };
        _row2Panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        _row2Panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15.5f));
        _row2Panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18.5f));
        _row2Panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18.5f));
        _row2Panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 23.75f));
        _row2Panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 23.75f));

        _btnPreview = CreateActionButton("ANTEPRIMA", "Ascolta e guarda l'anteprima del risultato selezionato (Alt+A)", 5);
        _btnDownloadAudio = CreateActionButton("SCARICA AUDIO", "Scarica il brano in MP3 nella cartella Musica Scaricata sul Desktop (Alt+M)", 6);
        _btnDownloadVideo = CreateActionButton("SCARICA VIDEO", "Scarica il filmato in MP4 nella cartella Video Scaricati sul Desktop (Alt+V)", 7);
        _btnOpenMusic = CreateActionButton("APRI CARTELLA MUSICA", "Apre la cartella Musica Scaricata sul Desktop", 8);
        _btnOpenVideo = CreateActionButton("APRI CARTELLA VIDEO", "Apre la cartella Video Scaricati sul Desktop", 9);

        _btnPreview.Click += async (_, _) => await OpenPreviewAsync();
        _btnDownloadAudio.Click += async (_, _) => await DownloadSelectedAsync(isVideo: false);
        _btnDownloadVideo.Click += async (_, _) => await DownloadSelectedAsync(isVideo: true);
        _btnOpenMusic.Click += (_, _) => OpenMusicFolder();
        _btnOpenVideo.Click += (_, _) => OpenVideoFolder();

        _row2Panel.Controls.Add(_btnPreview, 0, 0);
        _row2Panel.Controls.Add(_btnDownloadAudio, 1, 0);
        _row2Panel.Controls.Add(_btnDownloadVideo, 2, 0);
        _row2Panel.Controls.Add(_btnOpenMusic, 3, 0);
        _row2Panel.Controls.Add(_btnOpenVideo, 4, 0);

        // --- RIGA 3: LISTA RISULTATI AD ALTO CONTRASTO ---
        var resultsPanel = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(0, 6, 0, 6),
            BackColor = Color.Transparent
        };

        _lstResults = new ListBox
        {
            Dock = DockStyle.Fill,
            BorderStyle = BorderStyle.FixedSingle,
            DrawMode = DrawMode.OwnerDrawFixed,
            ItemHeight = 44,
            IntegralHeight = false,
            TabIndex = 10,
            AccessibleName = "Lista risultati di YouTube",
            AccessibleDescription = "Usa frecce su e giù per scegliere un brano o video, poi premi freccia destra o Invio per le azioni"
        };
        _lstResults.DrawItem += OnDrawResultItem;
        _lstResults.SelectedIndexChanged += (_, _) => UpdateButtonsState();
        _lstResults.DoubleClick += async (_, _) =>
        {
            if (_lstResults.SelectedItem is VideoItem)
                await OpenPreviewAsync();
        };

        resultsPanel.Controls.Add(_lstResults);

        // --- BARRA DI STATO INFERIORE ---
        _statusPanel = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 44,
            Padding = new Padding(10, 6, 10, 6)
        };

        _progressBar = new ProgressBar
        {
            Dock = DockStyle.Right,
            Width = 230,
            Visible = false,
            Style = ProgressBarStyle.Continuous,
            Minimum = 0,
            Maximum = 100
        };

        _lblStatus = new Label
        {
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Text = "Pronto. Scrivi cosa cercare su YouTube e premi Invio, oppure usa le frecce.",
            AccessibleName = "Barra di stato"
        };

        _statusPanel.Controls.Add(_lblStatus);
        _statusPanel.Controls.Add(_progressBar);

        _mainContainer.Controls.Add(resultsPanel);
        _mainContainer.Controls.Add(_row2Panel);
        _mainContainer.Controls.Add(_row1Panel);
        _mainContainer.Controls.Add(_statusPanel);

        Controls.Add(_mainContainer);
        Controls.Add(_header);
        Controls.Add(_menuStrip);

        _row1Controls = new Control[] { _txtSearch, _btnSearch, _btnCancel, _btnSettings, _btnGuide };
        _row2Buttons = new[] { _btnPreview, _btnDownloadAudio, _btnDownloadVideo, _btnOpenMusic, _btnOpenVideo };
    }

    private static AccessibleButton CreateActionButton(string text, string description, int tabIndex)
    {
        return new AccessibleButton
        {
            Text = text,
            AccessibleName = text,
            AccessibleDescription = description,
            Dock = DockStyle.Fill,
            Margin = new Padding(4, 0, 4, 0),
            TabIndex = tabIndex
        };
    }

    private void ApplySettingsToUi()
    {
        _palette = _settings.GetPalette();
        float scale = _settings.GetScaleFactor();

        // Colori tema
        BackColor = _palette.WindowBg;
        ForeColor = _palette.TextPrimary;
        _mainContainer.BackColor = _palette.WindowBg;

        _menuStrip.BackColor = _palette.MenuBg;
        _menuStrip.ForeColor = _palette.MenuText;
        _menuStrip.Renderer = new DarkMenuRenderer(_palette);
        _menuStrip.Font = new Font("Segoe UI", 10.5f * Math.Min(scale, 1.25f), FontStyle.Regular);

        _header.ApplyTheme(_palette);

        _lblSearch.ForeColor = _palette.TextPrimary;
        _lblSearch.Font = new Font("Segoe UI", 12f * scale, FontStyle.Regular);

        _txtSearch.BackColor = _palette.InputBg;
        _txtSearch.ForeColor = _palette.InputText;
        _txtSearch.Font = new Font("Segoe UI", 13f * scale, FontStyle.Bold);
        _searchBoxBorder.BackColor = _txtSearch.Focused ? _palette.InputFocusBorder : _palette.InputBorder;

        var r1BtnFont = new Font("Segoe UI", 11f * scale, FontStyle.Regular);
        foreach (var btn in new[] { _btnSearch, _btnCancel, _btnSettings, _btnGuide })
        {
            btn.Font = r1BtnFont;
            btn.ApplyTheme(_palette);
        }

        var r2BtnFont = new Font("Segoe UI", 11.5f * scale, FontStyle.Regular);
        foreach (var btn in _row2Buttons)
        {
            btn.Font = r2BtnFont;
            btn.ApplyTheme(_palette);
        }

        _lstResults.BackColor = _palette.SurfaceBg;
        _lstResults.ForeColor = _palette.TextPrimary;
        _lstResults.Font = new Font("Segoe UI", 12.5f * scale, FontStyle.Regular);
        _lstResults.ItemHeight = (int)Math.Round(44 * scale);

        _statusPanel.BackColor = _palette.StatusBg;
        _lblStatus.ForeColor = _palette.StatusText;
        _lblStatus.Font = new Font("Segoe UI", 10.5f * scale, FontStyle.Bold);

        // Dimensioni adattive per scala caratteri
        _row1Panel.Height = (int)Math.Round(52 * scale);
        _row1Panel.ColumnStyles[0].Width = (int)Math.Round(198 * scale);
        _row1Panel.ColumnStyles[2].Width = (int)Math.Round(102 * scale);
        _row1Panel.ColumnStyles[3].Width = (int)Math.Round(116 * scale);
        _row1Panel.ColumnStyles[4].Width = (int)Math.Round(158 * scale);
        _row1Panel.ColumnStyles[5].Width = (int)Math.Round(98 * scale);

        _row2Panel.Height = (int)Math.Round(66 * scale);
        _statusPanel.Height = (int)Math.Round(44 * scale);

        SyncMenuChecks();
        _lstResults.Invalidate();
    }

    private void SyncMenuChecks()
    {
        _miAutoUpdate.Checked = _settings.AutoUpdateEnabled;
        _miSoundEffects.Checked = _settings.SoundEffectsEnabled;

        _miThemeWhiteBlack.Checked = _settings.Theme == ColorTheme.BiancoSuNero;
        _miThemeBlackWhite.Checked = _settings.Theme == ColorTheme.NeroSuBianco;
        _miThemeYellowBlack.Checked = _settings.Theme == ColorTheme.GialloSuNero;
        _miThemeGreenBlack.Checked = _settings.Theme == ColorTheme.VerdeSuNero;

        _miFontNormale.Checked = _settings.FontScale == FontScaleLevel.Normale;
        _miFontGrande.Checked = _settings.FontScale == FontScaleLevel.Grande;
        _miFontMoltoGrande.Checked = _settings.FontScale == FontScaleLevel.MoltoGrande;

        _miQuality720.Checked = _settings.VideoQuality == VideoQualityPreference.Standard720p;
        _miQuality1080.Checked = _settings.VideoQuality == VideoQualityPreference.Alta1080p;
    }

    private void SetColorTheme(ColorTheme theme)
    {
        _settings.Theme = theme;
        SettingsService.Save(_settings);
        ApplySettingsToUi();
        SetStatusAndAnnounce($"Colori schermata impostati su {AppSettings.GetThemeLabel(theme)}.", interrupt: true);
    }

    private void SetFontScale(FontScaleLevel level)
    {
        _settings.FontScale = level;
        SettingsService.Save(_settings);
        ApplySettingsToUi();
        SetStatusAndAnnounce($"Dimensione caratteri impostata su {AppSettings.GetFontScaleLabel(level)}.", interrupt: true);
    }

    private void SetVideoQuality(VideoQualityPreference quality)
    {
        _settings.VideoQuality = quality;
        SettingsService.Save(_settings);
        SyncMenuChecks();
        SetStatusAndAnnounce($"Qualità video impostata su {AppSettings.GetVideoQualityLabel(quality)}.", interrupt: true);
    }

    private void OnDrawResultItem(object? sender, DrawItemEventArgs e)
    {
        if (e.Index < 0 || e.Index >= _lstResults.Items.Count)
            return;

        bool isSelected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
        bool hasFocus = _lstResults.Focused;

        Color bgColor;
        Color textColor;

        if (isSelected)
        {
            bgColor = hasFocus ? _palette.ListSelectedFocusBg : _palette.ListSelectedUnfocusedBg;
            textColor = hasFocus ? _palette.ListSelectedFocusText : _palette.ListSelectedUnfocusedText;
        }
        else
        {
            bgColor = e.Index % 2 == 0 ? _palette.SurfaceBg : _palette.SurfaceAltBg;
            textColor = _palette.TextPrimary;
        }

        using (var bgBrush = new SolidBrush(bgColor))
        {
            e.Graphics.FillRectangle(bgBrush, e.Bounds);
        }

        using (var sepPen = new Pen(_palette.ListSeparator, 1f))
        {
            e.Graphics.DrawLine(sepPen, e.Bounds.Left, e.Bounds.Bottom - 1, e.Bounds.Right, e.Bounds.Bottom - 1);
        }

        if (isSelected && hasFocus)
        {
            using var focusPen = new Pen(_palette.ListSelectedFocusBorder, 2.5f);
            e.Graphics.DrawRectangle(
                focusPen,
                e.Bounds.Left + 1,
                e.Bounds.Top + 1,
                e.Bounds.Width - 3,
                e.Bounds.Height - 3);
        }

        string text = $"{e.Index + 1}.  {_lstResults.Items[e.Index]}";
        var textRect = new Rectangle(e.Bounds.Left + 12, e.Bounds.Top, e.Bounds.Width - 24, e.Bounds.Height);

        using var itemFont = new Font(
            _lstResults.Font.FontFamily,
            _lstResults.Font.Size,
            isSelected ? FontStyle.Bold : FontStyle.Regular);

        TextRenderer.DrawText(
            e.Graphics,
            text,
            itemFont,
            textRect,
            textColor,
            TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);
    }

    private void UpdateButtonsState()
    {
        bool hasQuery = !string.IsNullOrWhiteSpace(_txtSearch.Text);
        bool hasSelection = _lstResults.SelectedItem is VideoItem;

        _btnSearch.Enabled = !_isBusy && hasQuery;
        _btnCancel.Enabled = true;
        _btnSettings.Enabled = !_isBusy;
        _btnGuide.Enabled = !_isBusy;

        _btnPreview.Enabled = !_isBusy && hasSelection;
        _btnDownloadAudio.Enabled = !_isBusy && hasSelection;
        _btnDownloadVideo.Enabled = !_isBusy && hasSelection;

        _btnOpenMusic.Enabled = true;
        _btnOpenVideo.Enabled = true;
    }

    private void SetBusy(bool busy, string statusText, bool indeterminateProgress = false)
    {
        _isBusy = busy;
        _lblStatus.Text = statusText;
        _progressBar.Visible = busy;
        if (busy)
        {
            _progressBar.Style = indeterminateProgress ? ProgressBarStyle.Marquee : ProgressBarStyle.Continuous;
            if (!indeterminateProgress) _progressBar.Value = 0;
        }
        UpdateButtonsState();
    }

    private async Task<bool> EnsureInternetOrNotifyAsync(Control? focusAfter, CancellationToken ct)
    {
        if (await NetworkService.HasInternetConnectionAsync(ct))
            return true;

        SetBusy(false, "Connessione internet assente. Verifica il collegamento di rete e riprova.");
        SoundFeedbackService.PlayError(_settings.SoundEffectsEnabled);
        ScreenReaderAnnouncer.Announce(
            this,
            "Connessione internet assente. Verifica il collegamento di rete e riprova.",
            interrupt: true);

        MessageBox.Show(
            this,
            "Connessione internet assente.\nVerifica che il computer sia collegato a Internet e riprova.",
            "Connessione assente",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning);

        if (focusAfter != null && !focusAfter.IsDisposed && focusAfter.CanFocus)
            focusAfter.Focus();

        return false;
    }

    private async Task StartSearchAsync()
    {
        if (_isBusy) return;

        string query = _txtSearch.Text.Trim();
        if (string.IsNullOrWhiteSpace(query))
        {
            SetStatusAndAnnounce("Scrivi prima qualcosa da cercare su YouTube.", interrupt: true);
            _txtSearch.Focus();
            return;
        }

        _currentCts?.Cancel();
        _currentCts = new CancellationTokenSource();

        SetBusy(true, $"Verifica connessione e ricerca in corso per: {query}...", indeterminateProgress: true);

        if (!await EnsureInternetOrNotifyAsync(_txtSearch, _currentCts.Token))
            return;

        ScreenReaderAnnouncer.Announce(this, "Ricerca in corso, attendere.", interrupt: true);

        try
        {
            var items = await _ytService.SearchAsync(query, maxResults: _settings.MaxSearchResults, _currentCts.Token);

            _lstResults.BeginUpdate();
            _lstResults.Items.Clear();
            foreach (var item in items)
                _lstResults.Items.Add(item);
            _lstResults.EndUpdate();

            SetBusy(false, $"Trovati {items.Count} risultati per \"{query}\". Usa su e giù per scegliere, poi freccia destra o Invio per le azioni.");

            if (items.Count > 0)
            {
                SoundFeedbackService.PlaySearchComplete(_settings.SoundEffectsEnabled);
                _lstResults.SelectedIndex = 0;
                _lstResults.Focus();
                ScreenReaderAnnouncer.Announce(
                    this,
                    $"Trovati {items.Count} risultati. Primo risultato: {items[0]}. Usa frecce su e giù per scegliere, freccia destra o Invio per le azioni.",
                    interrupt: true);
            }
            else
            {
                SoundFeedbackService.PlayError(_settings.SoundEffectsEnabled);
                _txtSearch.Focus();
                ScreenReaderAnnouncer.Announce(this, "Nessun risultato trovato. Prova con parole diverse.", interrupt: true);
            }
        }
        catch (OperationCanceledException)
        {
            SetBusy(false, "Ricerca annullata.");
            ScreenReaderAnnouncer.Announce(this, "Ricerca annullata.", interrupt: true);
            _txtSearch.Focus();
        }
        catch (Exception ex)
        {
            SetBusy(false, "Errore durante la ricerca.");
            SoundFeedbackService.PlayError(_settings.SoundEffectsEnabled);
            ScreenReaderAnnouncer.Announce(this, $"Errore: {ex.Message}", interrupt: true);
            MessageBox.Show(this, ex.Message, "Errore di ricerca", MessageBoxButtons.OK, MessageBoxIcon.Error);
            _txtSearch.Focus();
        }
    }

    private async Task OpenPreviewAsync()
    {
        if (_isBusy || _lstResults.SelectedItem is not VideoItem item)
            return;

        _currentCts?.Cancel();
        _currentCts = new CancellationTokenSource();

        SetBusy(true, $"Preparazione anteprima: {item.Title}...", indeterminateProgress: true);

        if (!await EnsureInternetOrNotifyAsync(_lstResults, _currentCts.Token))
            return;

        ScreenReaderAnnouncer.Announce(this, "Caricamento anteprima in corso, attendere.", interrupt: true);

        try
        {
            string streamUrl = await _ytService.GetPreviewStreamUrlAsync(item.Url, _currentCts.Token);
            SetBusy(false, $"Anteprima aperta: {item.Title}");

            using var preview = new PreviewForm(item.Title, streamUrl, _settings);
            preview.ShowDialog(this);

            _lblStatus.Text = $"Anteprima chiusa. Selezionato: {item.Title}";
            _lstResults.Focus();
            ScreenReaderAnnouncer.Announce(this, "Anteprima chiusa. Sei tornato nella lista risultati.", interrupt: true);
        }
        catch (OperationCanceledException)
        {
            SetBusy(false, "Anteprima annullata.");
            ScreenReaderAnnouncer.Announce(this, "Anteprima annullata.", interrupt: true);
            _lstResults.Focus();
        }
        catch (Exception ex)
        {
            SetBusy(false, "Impossibile aprire l'anteprima.");
            SoundFeedbackService.PlayError(_settings.SoundEffectsEnabled);
            ScreenReaderAnnouncer.Announce(this, $"Errore anteprima: {ex.Message}", interrupt: true);
            MessageBox.Show(this, ex.Message, "Errore Anteprima", MessageBoxButtons.OK, MessageBoxIcon.Error);
            _lstResults.Focus();
        }
    }

    private async Task DownloadSelectedAsync(bool isVideo)
    {
        if (_isBusy || _lstResults.SelectedItem is not VideoItem item)
            return;

        DesktopFolderService.EnsureDesktopFolders();
        string destFolder = isVideo ? DesktopFolderService.VideoFolderPath : DesktopFolderService.MusicFolderPath;
        string tipoLabel = isVideo ? "video MP4" : "audio MP3";
        string folderLabel = isVideo ? "VIDEO SCARICATI" : "MUSICA SCARICATA";

        _currentCts?.Cancel();
        _currentCts = new CancellationTokenSource();

        SetBusy(true, $"Verifica connessione e avvio download {tipoLabel}: {item.Title}...", indeterminateProgress: false);

        if (!await EnsureInternetOrNotifyAsync(_lstResults, _currentCts.Token))
            return;

        ScreenReaderAnnouncer.Announce(this, $"Download {tipoLabel} avviato per {item.Title}.", interrupt: true);

        bool announcedHalf = false;
        var progress = new Progress<DownloadProgressInfo>(info =>
        {
            if (IsDisposed) return;
            _progressBar.Style = ProgressBarStyle.Continuous;
            _progressBar.Value = Math.Clamp(info.Percent, 0, 100);
            _lblStatus.Text = $"{info.StatusText} — {item.Title}";

            if (!announcedHalf && info.Percent >= 50 && info.Percent < 95)
            {
                announcedHalf = true;
                ScreenReaderAnnouncer.Announce(this, "Download al 50 percento.");
            }
        });

        try
        {
            if (isVideo)
                await _ytService.DownloadVideoAsync(item, destFolder, _settings.VideoQuality, progress, _currentCts.Token);
            else
                await _ytService.DownloadAudioAsync(item, destFolder, progress, _currentCts.Token);

            SetBusy(false, $"Download {tipoLabel} completato! Salvato sul Desktop nella cartella {folderLabel}.");
            SoundFeedbackService.PlayDownloadComplete(_settings.SoundEffectsEnabled);
            ScreenReaderAnnouncer.Announce(
                this,
                $"Download {tipoLabel} completato e salvato nella cartella {folderLabel} sul Desktop.",
                interrupt: true);

            _lstResults.Focus();
        }
        catch (OperationCanceledException)
        {
            SetBusy(false, "Download annullato.");
            ScreenReaderAnnouncer.Announce(this, "Download annullato.", interrupt: true);
            _lstResults.Focus();
        }
        catch (Exception ex)
        {
            SetBusy(false, $"Errore durante il download {tipoLabel}.");
            SoundFeedbackService.PlayError(_settings.SoundEffectsEnabled);
            ScreenReaderAnnouncer.Announce(this, $"Errore download: {ex.Message}", interrupt: true);
            MessageBox.Show(this, ex.Message, "Errore Download", MessageBoxButtons.OK, MessageBoxIcon.Error);
            _lstResults.Focus();
        }
    }

    private void HandleCancel()
    {
        if (_isBusy)
        {
            _currentCts?.Cancel();
            _ytService.CancelCurrentOperation();
            SetStatusAndAnnounce("Operazione annullata.", interrupt: true);
            return;
        }

        _txtSearch.Clear();
        _lstResults.Items.Clear();
        UpdateButtonsState();
        _txtSearch.Focus();
        SetStatusAndAnnounce("Ricerca svuotata. Scrivi un nuovo titolo da cercare.", interrupt: true);
    }

    private void OpenSettingsDialog()
    {
        if (_isBusy) return;

        using var dlg = new SettingsForm(_settings, _ytService, _updateService);
        var res = dlg.ShowDialog(this);
        if (dlg.UpdateTriggeredAndExiting)
        {
            Application.Exit();
            return;
        }

        if (res == DialogResult.OK)
        {
            _settings = dlg.ResultSettings;
            SettingsService.Save(_settings);
            ApplySettingsToUi();
            SetStatusAndAnnounce("Impostazioni salvate.", interrupt: true);
        }
        else
        {
            ScreenReaderAnnouncer.Announce(this, "Impostazioni chiuse.", interrupt: true);
        }
    }

    private void OpenGuide()
    {
        using var guide = new GuideForm(_settings);
        guide.ShowDialog(this);
        ScreenReaderAnnouncer.Announce(this, "Guida chiusa.", interrupt: true);
    }

    private async Task CheckAppUpdateManuallyAsync()
    {
        if (_isBusy) return;

        if (!AppConfig.IsGitHubConfigured)
        {
            MessageBox.Show(
                this,
                "Il collegamento a GitHub non è ancora configurato.\nInserisci il tuo username GitHub nel file AppConfig.cs e ricompila.",
                "Aggiornamenti NovaPlay",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        _currentCts?.Cancel();
        _currentCts = new CancellationTokenSource();
        SetBusy(true, "Controllo aggiornamenti di NovaPlay in corso...", indeterminateProgress: true);

        if (!await EnsureInternetOrNotifyAsync(_txtSearch, _currentCts.Token))
            return;

        try
        {
            var update = await _updateService.CheckForAppUpdateAsync(_currentCts.Token);
            SetBusy(false, "Controllo aggiornamenti completato.");

            if (update == null)
            {
                ScreenReaderAnnouncer.Announce(this, $"NovaPlay {AppConfig.AppVersion} è già aggiornato.", interrupt: true);
                MessageBox.Show(
                    this,
                    $"NovaPlay versione {AppConfig.AppVersion} è già aggiornato all'ultima versione disponibile.",
                    "Nessun aggiornamento",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            using var progressDlg = new UpdateProgressForm(_updateService, update, _settings);
            progressDlg.ShowDialog(this);
            if (progressDlg.UpdateLaunched)
                Application.Exit();
        }
        catch (Exception ex)
        {
            SetBusy(false, "Errore durante il controllo aggiornamenti.");
            LogService.LogError("Controllo aggiornamento da menu", ex);
            MessageBox.Show(this, $"Errore durante il controllo aggiornamenti:\n{ex.Message}", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private async Task UpdateYtDlpManuallyAsync()
    {
        if (_isBusy) return;

        _currentCts?.Cancel();
        _currentCts = new CancellationTokenSource();
        SetBusy(true, "Aggiornamento motore YouTube (yt-dlp) in corso...", indeterminateProgress: true);

        if (!await EnsureInternetOrNotifyAsync(_txtSearch, _currentCts.Token))
            return;

        try
        {
            string res = await _ytService.UpdateEngineAsync(_currentCts.Token);
            _updateService.MarkYtDlpChecked();
            SetBusy(false, "Motore YouTube aggiornato.");
            SoundFeedbackService.PlaySearchComplete(_settings.SoundEffectsEnabled);
            ScreenReaderAnnouncer.Announce(this, "Aggiornamento motore YouTube completato.", interrupt: true);
            MessageBox.Show(this, res, "Aggiornamento Motore YouTube", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            SetBusy(false, "Errore aggiornamento motore YouTube.");
            MessageBox.Show(this, $"Errore durante l'aggiornamento:\n{ex.Message}", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void OpenMusicFolder()
    {
        DesktopFolderService.OpenFolder(DesktopFolderService.MusicFolderPath);
        SetStatusAndAnnounce("Aperta la cartella MUSICA SCARICATA sul Desktop.", interrupt: true);
    }

    private void OpenVideoFolder()
    {
        DesktopFolderService.OpenFolder(DesktopFolderService.VideoFolderPath);
        SetStatusAndAnnounce("Aperta la cartella VIDEO SCARICATI sul Desktop.", interrupt: true);
    }

    private void SetStatusAndAnnounce(string text, bool interrupt = false)
    {
        _lblStatus.Text = text;
        ScreenReaderAnnouncer.Announce(this, text, interrupt);
    }

    private bool IsTopMenuOpen()
    {
        if (_menuStrip.Focused || _menuStrip.ContainsFocus)
            return true;

        foreach (ToolStripItem item in _menuStrip.Items)
        {
            if (item is ToolStripMenuItem mi && mi.DropDown.Visible)
                return true;
        }
        return false;
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (IsTopMenuOpen())
            return base.ProcessCmdKey(ref msg, keyData);

        if (keyData == Keys.F1 && _btnGuide.Enabled)
        {
            OpenGuide();
            return true;
        }
        if (keyData == (Keys.Control | Keys.Oemcomma) && _btnSettings.Enabled)
        {
            OpenSettingsDialog();
            return true;
        }
        if (keyData == (Keys.Control | Keys.F))
        {
            _txtSearch.Focus();
            _txtSearch.SelectAll();
            ScreenReaderAnnouncer.Announce(this, "Casella cerca su YouTube.", interrupt: true);
            return true;
        }
        if (keyData == (Keys.Alt | Keys.A) && _btnPreview.Enabled)
        {
            _ = OpenPreviewAsync();
            return true;
        }
        if (keyData == (Keys.Alt | Keys.M) && _btnDownloadAudio.Enabled)
        {
            _ = DownloadSelectedAsync(isVideo: false);
            return true;
        }
        if (keyData == (Keys.Alt | Keys.V) && _btnDownloadVideo.Enabled)
        {
            _ = DownloadSelectedAsync(isVideo: true);
            return true;
        }
        if (keyData == Keys.Escape)
        {
            if (_isBusy)
            {
                HandleCancel();
            }
            else
            {
                _txtSearch.Focus();
                _txtSearch.SelectAll();
                ScreenReaderAnnouncer.Announce(this, "Tornato alla casella cerca su YouTube.", interrupt: true);
            }
            return true;
        }

        Control? active = ActiveControl;

        // Attivazione garantita con Invio o Spazio su TUTTI i pulsanti (compatibilita piena JAWS / NVDA)
        if ((keyData == Keys.Enter || keyData == Keys.Space) && active is AccessibleButton focusedBtn && focusedBtn.Enabled)
        {
            focusedBtn.PerformClick();
            return true;
        }

        // 1. Casella di ricerca:
        //    - Invio -> cerca
        //    - Freccia Destra quando il cursore e' alla fine del testo -> passa ai pulsanti CERCA, ANNULLA, IMPOSTAZIONI, GUIDA!
        //    - Freccia Giu -> scende alla riga azioni
        if (active == _txtSearch)
        {
            if (keyData == Keys.Enter)
            {
                if (_btnSearch.Enabled)
                    _ = StartSearchAsync();
                else
                    SetStatusAndAnnounce("Scrivi prima qualcosa da cercare su YouTube.", interrupt: true);
                return true;
            }
            if (keyData == Keys.Right && _txtSearch.SelectionLength == 0 && _txtSearch.SelectionStart >= _txtSearch.TextLength)
            {
                FocusFirstEnabledRow1Button();
                return true;
            }
            if (keyData == Keys.Down)
            {
                FocusFirstEnabledInRow2();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        // 2. Pulsanti Riga 1 (CERCA, ANNULLA, IMPOSTAZIONI, GUIDA)
        int r1Idx = Array.IndexOf(_row1Controls, active);
        if (r1Idx > 0)
        {
            if (keyData == Keys.Right)
            {
                MoveHorizontal(_row1Controls, r1Idx, +1);
                if (ActiveControl == _txtSearch)
                {
                    _txtSearch.SelectionStart = _txtSearch.TextLength;
                    _txtSearch.SelectionLength = 0;
                }
                return true;
            }
            if (keyData == Keys.Left)
            {
                MoveHorizontal(_row1Controls, r1Idx, -1);
                if (ActiveControl == _txtSearch)
                {
                    _txtSearch.SelectionStart = _txtSearch.TextLength;
                    _txtSearch.SelectionLength = 0;
                }
                return true;
            }
            if (keyData == Keys.Down)
            {
                FocusFirstEnabledInRow2();
                return true;
            }
        }

        // 3. Pulsanti Riga 2 (ANTEPRIMA, SCARICA AUDIO, SCARICA VIDEO, APRI CARTELLA MUSICA, APRI CARTELLA VIDEO)
        int r2Idx = Array.IndexOf(_row2Buttons, active);
        if (r2Idx >= 0)
        {
            if (keyData == Keys.Right)
            {
                MoveHorizontal(_row2Buttons, r2Idx, +1);
                return true;
            }
            if (keyData == Keys.Left)
            {
                MoveHorizontal(_row2Buttons, r2Idx, -1);
                return true;
            }
            if (keyData == Keys.Up)
            {
                // Dai pulsanti a destra (APRI CARTELLA MUSICA / VIDEO) salendo con Su si raggiunge direttamente CERCA / IMPOSTAZIONI!
                if (r2Idx == 3)
                {
                    FocusFirstEnabledRow1Button();
                }
                else if (r2Idx == 4)
                {
                    if (_btnSettings.Enabled) _btnSettings.Focus();
                    else if (_btnGuide.Enabled) _btnGuide.Focus();
                    else _txtSearch.Focus();
                }
                else
                {
                    _txtSearch.Focus();
                }
                return true;
            }
            if (keyData == Keys.Down)
            {
                FocusResultsList();
                return true;
            }
        }

        // 4. Lista risultati
        if (active == _lstResults)
        {
            if (keyData == Keys.Right || keyData == Keys.Enter)
            {
                if (_lstResults.SelectedItem is VideoItem)
                {
                    FocusFirstEnabledInRow2();
                    return true;
                }
            }
            if (keyData == Keys.Left)
            {
                _txtSearch.Focus();
                return true;
            }
            if (keyData == Keys.Up && _lstResults.Items.Count == 0)
            {
                FocusFirstEnabledInRow2();
                return true;
            }
        }

        return base.ProcessCmdKey(ref msg, keyData);
    }

    private void FocusFirstEnabledRow1Button()
    {
        for (int i = 1; i < _row1Controls.Length; i++)
        {
            if (_row1Controls[i].Enabled && _row1Controls[i].Visible)
            {
                _row1Controls[i].Focus();
                return;
            }
        }
    }

    private void MoveHorizontal(Control[] group, int currentIdx, int step)
    {
        int len = group.Length;
        for (int offset = 1; offset <= len; offset++)
        {
            int nextIdx = (currentIdx + step * offset + len * 2) % len;
            if (group[nextIdx].Enabled && group[nextIdx].Visible)
            {
                group[nextIdx].Focus();
                return;
            }
        }
    }

    private void FocusFirstEnabledInRow2()
    {
        foreach (var btn in _row2Buttons)
        {
            if (btn.Enabled && btn.Visible)
            {
                btn.Focus();
                return;
            }
        }
    }

    private void FocusResultsList()
    {
        if (_lstResults.Items.Count > 0)
        {
            if (_lstResults.SelectedIndex < 0)
                _lstResults.SelectedIndex = 0;
            _lstResults.Focus();
        }
        else
        {
            ScreenReaderAnnouncer.Announce(this, "La lista risultati è vuota. Effettua prima una ricerca.", interrupt: true);
        }
    }

    private async Task RunStartupUpdateChecksAsync()
    {
        try
        {
            if (!_settings.AutoUpdateEnabled)
                return;

            await Task.Delay(1500);
            if (IsDisposed) return;

            using var netCts = new CancellationTokenSource(TimeSpan.FromSeconds(4));
            if (!await NetworkService.HasInternetConnectionAsync(netCts.Token))
                return;

            // 1. Controllo automatico nuova versione di NovaPlay su GitHub Releases -> aggiornamento silenzioso!
            if (AppConfig.IsGitHubConfigured && !IsDisposed)
            {
                using var ctsApp = new CancellationTokenSource(TimeSpan.FromSeconds(15));
                var update = await _updateService.CheckForAppUpdateAsync(ctsApp.Token);
                if (update != null && !IsDisposed && !_isBusy)
                {
                    using var progressDlg = new UpdateProgressForm(_updateService, update, _settings);
                    progressDlg.ShowDialog(this);
                    if (progressDlg.UpdateLaunched)
                    {
                        Application.Exit();
                        return;
                    }
                }
            }

            // 2. Aggiornamento silenzioso automatico ogni 2 giorni del motore yt-dlp per massima stabilita con YouTube
            if (!IsDisposed && !_isBusy && _ytService.IsYtDlpAvailable() && _updateService.ShouldAutoUpdateYtDlp(intervalDays: 2))
            {
                try
                {
                    using var ctsYt = new CancellationTokenSource(TimeSpan.FromSeconds(25));
                    await _ytService.UpdateEngineAsync(ctsYt.Token);
                    _updateService.MarkYtDlpChecked();
                }
                catch
                {
                }
            }
        }
        catch (Exception ex)
        {
            LogService.LogError("Controllo aggiornamenti all'avvio", ex);
        }
    }
}
