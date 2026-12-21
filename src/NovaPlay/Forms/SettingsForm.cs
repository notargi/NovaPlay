using NovaPlay.Controls;
using NovaPlay.Models;
using NovaPlay.Services;

namespace NovaPlay.Forms;

public sealed class SettingsForm : Form
{
    private readonly YouTubeService _ytService;
    private readonly UpdateService _updateService;
    private readonly AppSettings _working;
    private CancellationTokenSource? _actionCts;

    private Label _lblHeader = null!;
    private Panel _bottomPanel = null!;
    private AccessibleButton _btnAutoUpdate = null!;
    private AccessibleButton _btnColorTheme = null!;
    private AccessibleButton _btnFontScale = null!;
    private AccessibleButton _btnVideoQuality = null!;
    private AccessibleButton _btnMaxResults = null!;
    private AccessibleButton _btnSoundEffects = null!;
    private AccessibleButton _btnCheckAppUpdate = null!;
    private AccessibleButton _btnUpdateYtDlp = null!;
    private AccessibleButton _btnSave = null!;
    private AccessibleButton _btnCancel = null!;

    private AccessibleButton[] _verticalItems = Array.Empty<AccessibleButton>();

    public AppSettings ResultSettings => _working;
    public bool UpdateTriggeredAndExiting { get; private set; }

    public SettingsForm(AppSettings currentSettings, YouTubeService ytService, UpdateService updateService)
    {
        _working = currentSettings.Clone();
        _ytService = ytService;
        _updateService = updateService;

        float scale = Math.Min(_working.GetScaleFactor(), 1.25f);

        Text = "Impostazioni di NovaPlay";
        Size = new Size((int)(800 * scale), (int)(700 * scale));
        MinimumSize = new Size(700, 580);
        StartPosition = FormStartPosition.CenterParent;

        try
        {
            string iconPath = Path.Combine(AppContext.BaseDirectory, "Assets", "novaplay.ico");
            if (File.Exists(iconPath))
                Icon = new Icon(iconPath);
        }
        catch { }

        BuildUi(scale);
        ApplyThemeLive();
        RefreshButtonLabels();

        Shown += (_, _) =>
        {
            _btnAutoUpdate.Focus();
            ScreenReaderAnnouncer.Announce(
                this,
                "Finestra Impostazioni. Usa frecce su e giù per scorrere le opzioni, Invio, Spazio oppure frecce sinistra e destra per cambiare un valore.",
                interrupt: false);
        };

        FormClosing += (_, _) => _actionCts?.Cancel();
    }

    private void BuildUi(float scale)
    {
        _lblHeader = new Label
        {
            Dock = DockStyle.Top,
            Height = (int)(50 * scale),
            Text = "IMPOSTAZIONI NOVAPLAY  —  Su/Giù per scegliere, Invio o Destra/Sinistra per cambiare",
            Font = new Font("Segoe UI", 11f * scale, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(16, 4, 16, 4)
        };

        var table = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 8,
            Padding = new Padding(16, 4, 16, 8),
            BackColor = Color.Transparent
        };
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        for (int i = 0; i < 8; i++)
            table.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / 8f));

        float btnFontSize = 11f * scale;

        _btnAutoUpdate = CreateOptionBtn(btnFontSize, "Attiva o disattiva gli aggiornamenti automatici all'avvio di NovaPlay", 0);
        _btnColorTheme = CreateOptionBtn(btnFontSize, "Scegli i colori dello schermo ad alto contrasto: Bianco su Nero, Nero su Bianco, Giallo su Nero o Verde su Nero", 1);
        _btnFontScale = CreateOptionBtn(btnFontSize, "Cambia la dimensione dei caratteri per facilitare la lettura", 2);
        _btnVideoQuality = CreateOptionBtn(btnFontSize, "Scegli tra qualità video Standard 720p o Alta 1080p", 3);
        _btnMaxResults = CreateOptionBtn(btnFontSize, "Scegli quanti risultati mostrare per ogni ricerca su YouTube", 4);
        _btnSoundEffects = CreateOptionBtn(btnFontSize, "Attiva o disattiva i segnali acustici di conferma", 5);
        _btnCheckAppUpdate = CreateOptionBtn(btnFontSize, "Controlla subito su GitHub se esiste una nuova versione di NovaPlay", 6);
        _btnUpdateYtDlp = CreateOptionBtn(btnFontSize, "Aggiorna subito il componente interno che collega NovaPlay a YouTube", 7);

        _btnAutoUpdate.Click += (_, _) => ToggleAutoUpdate();
        _btnColorTheme.Click += (_, _) => CycleColorTheme(+1);
        _btnFontScale.Click += (_, _) => CycleFontScale(+1);
        _btnVideoQuality.Click += (_, _) => ToggleVideoQuality();
        _btnMaxResults.Click += (_, _) => CycleMaxResults(+1);
        _btnSoundEffects.Click += (_, _) => ToggleSoundEffects();
        _btnCheckAppUpdate.Click += async (_, _) => await CheckAppUpdateNowAsync();
        _btnUpdateYtDlp.Click += async (_, _) => await UpdateYtDlpNowAsync();

        table.Controls.Add(_btnAutoUpdate, 0, 0);
        table.Controls.Add(_btnColorTheme, 0, 1);
        table.Controls.Add(_btnFontScale, 0, 2);
        table.Controls.Add(_btnVideoQuality, 0, 3);
        table.Controls.Add(_btnMaxResults, 0, 4);
        table.Controls.Add(_btnSoundEffects, 0, 5);
        table.Controls.Add(_btnCheckAppUpdate, 0, 6);
        table.Controls.Add(_btnUpdateYtDlp, 0, 7);

        var bottomTable = new TableLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = (int)(64 * scale),
            ColumnCount = 2,
            RowCount = 1,
            Padding = new Padding(16, 8, 16, 10)
        };
        bottomTable.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        bottomTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55f));
        bottomTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45f));
        _bottomPanel = bottomTable;

        _btnSave = new AccessibleButton
        {
            Text = "SALVA E CHIUDI",
            AccessibleName = "Salva e chiudi impostazioni",
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 0, 10, 0),
            Font = new Font("Segoe UI", 11f * scale, FontStyle.Bold),
            TabIndex = 8
        };
        _btnSave.Click += (_, _) =>
        {
            DialogResult = DialogResult.OK;
            Close();
        };

        _btnCancel = new AccessibleButton
        {
            Text = "ANNULLA",
            AccessibleName = "Annulla e chiudi senza salvare",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 11f * scale, FontStyle.Bold),
            TabIndex = 9
        };
        _btnCancel.Click += (_, _) =>
        {
            DialogResult = DialogResult.Cancel;
            Close();
        };

        bottomTable.Controls.Add(_btnSave, 0, 0);
        bottomTable.Controls.Add(_btnCancel, 1, 0);

        Controls.Add(table);
        Controls.Add(_lblHeader);
        Controls.Add(bottomTable);

        _verticalItems = new[]
        {
            _btnAutoUpdate,
            _btnColorTheme,
            _btnFontScale,
            _btnVideoQuality,
            _btnMaxResults,
            _btnSoundEffects,
            _btnCheckAppUpdate,
            _btnUpdateYtDlp,
            _btnSave
        };
    }

    private void ApplyThemeLive()
    {
        var p = _working.GetPalette();
        BackColor = p.WindowBg;
        ForeColor = p.TextPrimary;
        _lblHeader.ForeColor = p.TextAccent;
        _bottomPanel.BackColor = p.StatusBg;

        foreach (var b in _verticalItems)
            b.ApplyTheme(p);
        _btnCancel.ApplyTheme(p);
    }

    private static AccessibleButton CreateOptionBtn(float fontSize, string desc, int tabIndex)
    {
        return new AccessibleButton
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 3, 0, 3),
            Font = new Font("Segoe UI", fontSize, FontStyle.Bold),
            AccessibleDescription = desc,
            TabIndex = tabIndex
        };
    }

    private void RefreshButtonLabels()
    {
        string autoText = _working.AutoUpdateEnabled ? "ATTIVI" : "DISATTIVATI";
        _btnAutoUpdate.Text = $"AGGIORNAMENTI AUTOMATICI ALL'AVVIO:  {autoText}";
        _btnAutoUpdate.AccessibleName = _btnAutoUpdate.Text;

        string themeText = AppSettings.GetThemeLabel(_working.Theme).ToUpperInvariant();
        _btnColorTheme.Text = $"COLORI SCHERMATA:  {themeText}";
        _btnColorTheme.AccessibleName = _btnColorTheme.Text;

        string fontText = AppSettings.GetFontScaleLabel(_working.FontScale).ToUpperInvariant();
        _btnFontScale.Text = $"DIMENSIONE CARATTERI:  {fontText}";
        _btnFontScale.AccessibleName = _btnFontScale.Text;

        string qualText = AppSettings.GetVideoQualityLabel(_working.VideoQuality).ToUpperInvariant();
        _btnVideoQuality.Text = $"QUALITÀ VIDEO:  {qualText}";
        _btnVideoQuality.AccessibleName = _btnVideoQuality.Text;

        _btnMaxResults.Text = $"NUMERO RISULTATI PER RICERCA:  {_working.MaxSearchResults}";
        _btnMaxResults.AccessibleName = _btnMaxResults.Text;

        string soundText = _working.SoundEffectsEnabled ? "ATTIVI" : "DISATTIVATI";
        _btnSoundEffects.Text = $"SEGNALI ACUSTICI DI CONFERMA:  {soundText}";
        _btnSoundEffects.AccessibleName = _btnSoundEffects.Text;

        _btnCheckAppUpdate.Text = $"CONTROLLA AGGIORNAMENTI NOVAPLAY (Versione attuale: {AppConfig.AppVersion})";
        _btnCheckAppUpdate.AccessibleName = _btnCheckAppUpdate.Text;

        _btnUpdateYtDlp.Text = "AGGIORNA MOTORE YOUTUBE (yt-dlp)";
        _btnUpdateYtDlp.AccessibleName = _btnUpdateYtDlp.Text;
    }

    private void ToggleAutoUpdate()
    {
        _working.AutoUpdateEnabled = !_working.AutoUpdateEnabled;
        RefreshButtonLabels();
        ScreenReaderAnnouncer.Announce(this, _btnAutoUpdate.Text, interrupt: true);
    }

    private void CycleColorTheme(int step)
    {
        int next = ((int)_working.Theme + step + 4) % 4;
        _working.Theme = (ColorTheme)next;
        ApplyThemeLive();
        RefreshButtonLabels();
        ScreenReaderAnnouncer.Announce(this, _btnColorTheme.Text, interrupt: true);
    }

    private void CycleFontScale(int step)
    {
        int next = ((int)_working.FontScale + step + 3) % 3;
        _working.FontScale = (FontScaleLevel)next;
        RefreshButtonLabels();
        ScreenReaderAnnouncer.Announce(this, _btnFontScale.Text, interrupt: true);
    }

    private void ToggleVideoQuality()
    {
        _working.VideoQuality = _working.VideoQuality == VideoQualityPreference.Alta1080p
            ? VideoQualityPreference.Standard720p
            : VideoQualityPreference.Alta1080p;
        RefreshButtonLabels();
        ScreenReaderAnnouncer.Announce(this, _btnVideoQuality.Text, interrupt: true);
    }

    private void CycleMaxResults(int step)
    {
        int[] values = { 10, 15, 25 };
        int idx = Array.IndexOf(values, _working.MaxSearchResults);
        if (idx < 0) idx = 1;
        _working.MaxSearchResults = values[(idx + step + values.Length) % values.Length];
        RefreshButtonLabels();
        ScreenReaderAnnouncer.Announce(this, _btnMaxResults.Text, interrupt: true);
    }

    private void ToggleSoundEffects()
    {
        _working.SoundEffectsEnabled = !_working.SoundEffectsEnabled;
        RefreshButtonLabels();
        ScreenReaderAnnouncer.Announce(this, _btnSoundEffects.Text, interrupt: true);
        if (_working.SoundEffectsEnabled)
            SoundFeedbackService.PlaySearchComplete(true);
    }

    private void SetActionsEnabled(bool enabled)
    {
        _btnCheckAppUpdate.Enabled = enabled;
        _btnUpdateYtDlp.Enabled = enabled;
        _btnSave.Enabled = enabled;
    }

    private async Task CheckAppUpdateNowAsync()
    {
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

        SetActionsEnabled(false);
        _btnCheckAppUpdate.Text = "VERIFICA CONNESSIONE E CONTROLLO IN CORSO...";
        ScreenReaderAnnouncer.Announce(this, "Controllo aggiornamenti di NovaPlay in corso.", interrupt: true);

        _actionCts = new CancellationTokenSource();
        try
        {
            if (!await NetworkService.HasInternetConnectionAsync(_actionCts.Token))
            {
                SoundFeedbackService.PlayError(_working.SoundEffectsEnabled);
                ScreenReaderAnnouncer.Announce(this, "Connessione internet assente.", interrupt: true);
                MessageBox.Show(
                    this,
                    "Connessione internet assente.\nVerifica il collegamento di rete e riprova.",
                    "Connessione assente",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            var update = await _updateService.CheckForAppUpdateAsync(_actionCts.Token);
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

            SettingsService.Save(_working);
            using var progressDlg = new UpdateProgressForm(_updateService, update, _working);
            progressDlg.ShowDialog(this);
            if (progressDlg.UpdateLaunched)
            {
                UpdateTriggeredAndExiting = true;
                DialogResult = DialogResult.OK;
                Close();
            }
        }
        catch (Exception ex)
        {
            LogService.LogError("Controllo manuale aggiornamento NovaPlay", ex);
            MessageBox.Show(this, $"Errore durante il controllo aggiornamenti:\n{ex.Message}", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        finally
        {
            if (!IsDisposed)
            {
                SetActionsEnabled(true);
                RefreshButtonLabels();
                _btnCheckAppUpdate.Focus();
            }
        }
    }

    private async Task UpdateYtDlpNowAsync()
    {
        SetActionsEnabled(false);
        _btnUpdateYtDlp.Text = "AGGIORNAMENTO MOTORE YOUTUBE IN CORSO...";
        ScreenReaderAnnouncer.Announce(this, "Aggiornamento del motore YouTube in corso. Attendere.", interrupt: true);

        _actionCts = new CancellationTokenSource();
        try
        {
            if (!await NetworkService.HasInternetConnectionAsync(_actionCts.Token))
            {
                SoundFeedbackService.PlayError(_working.SoundEffectsEnabled);
                ScreenReaderAnnouncer.Announce(this, "Connessione internet assente.", interrupt: true);
                MessageBox.Show(
                    this,
                    "Connessione internet assente.\nVerifica il collegamento di rete e riprova.",
                    "Connessione assente",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string result = await _ytService.UpdateEngineAsync(_actionCts.Token);
            _updateService.MarkYtDlpChecked();
            SoundFeedbackService.PlaySearchComplete(_working.SoundEffectsEnabled);
            ScreenReaderAnnouncer.Announce(this, "Aggiornamento motore YouTube completato.", interrupt: true);
            MessageBox.Show(this, result, "Aggiornamento Motore YouTube", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            LogService.LogError("Aggiornamento manuale yt-dlp", ex);
            MessageBox.Show(this, $"Errore durante l'aggiornamento:\n{ex.Message}", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        finally
        {
            if (!IsDisposed)
            {
                SetActionsEnabled(true);
                RefreshButtonLabels();
                _btnUpdateYtDlp.Focus();
            }
        }
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == Keys.Escape)
        {
            DialogResult = DialogResult.Cancel;
            Close();
            return true;
        }

        // Attivazione garantita con Invio o Spazio anche con JAWS/NVDA attivi
        if ((keyData == Keys.Enter || keyData == Keys.Space) && ActiveControl is AccessibleButton activeBtn && activeBtn.Enabled)
        {
            activeBtn.PerformClick();
            return true;
        }

        if (ActiveControl == _btnSave || ActiveControl == _btnCancel)
        {
            if (keyData == Keys.Left || keyData == Keys.Right)
            {
                if (ActiveControl == _btnSave) _btnCancel.Focus();
                else if (_btnSave.Enabled) _btnSave.Focus();
                return true;
            }
            if (keyData == Keys.Up)
            {
                _btnUpdateYtDlp.Focus();
                return true;
            }
            if (keyData == Keys.Down)
            {
                _btnAutoUpdate.Focus();
                return true;
            }
        }

        int vIdx = Array.IndexOf(_verticalItems, ActiveControl);
        if (vIdx >= 0)
        {
            if (keyData == Keys.Down)
            {
                int next = (vIdx + 1) % _verticalItems.Length;
                _verticalItems[next].Focus();
                return true;
            }
            if (keyData == Keys.Up)
            {
                int prev = (vIdx - 1 + _verticalItems.Length) % _verticalItems.Length;
                _verticalItems[prev].Focus();
                return true;
            }

            if (keyData == Keys.Right || keyData == Keys.Left)
            {
                int step = keyData == Keys.Right ? +1 : -1;
                if (ActiveControl == _btnAutoUpdate) { ToggleAutoUpdate(); return true; }
                if (ActiveControl == _btnColorTheme) { CycleColorTheme(step); return true; }
                if (ActiveControl == _btnFontScale) { CycleFontScale(step); return true; }
                if (ActiveControl == _btnVideoQuality) { ToggleVideoQuality(); return true; }
                if (ActiveControl == _btnMaxResults) { CycleMaxResults(step); return true; }
                if (ActiveControl == _btnSoundEffects) { ToggleSoundEffects(); return true; }
            }
        }

        return base.ProcessCmdKey(ref msg, keyData);
    }
}
