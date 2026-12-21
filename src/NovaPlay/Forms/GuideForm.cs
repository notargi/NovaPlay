using NovaPlay.Controls;
using NovaPlay.Models;
using NovaPlay.Services;

namespace NovaPlay.Forms;

public sealed class GuideForm : Form
{
    private TextBox _txtGuide = null!;
    private AccessibleButton _btnOpenLog = null!;
    private AccessibleButton _btnClose = null!;

    public GuideForm(AppSettings settings)
    {
        float scale = Math.Min(settings.GetScaleFactor(), 1.32f);

        Text = $"Guida di NovaPlay {AppConfig.AppVersion} — NovAusili Tecnologie Assistive";
        BackColor = Color.FromArgb(22, 22, 22);
        ForeColor = Color.White;
        Size = new Size((int)(860 * Math.Min(scale, 1.2f)), (int)(600 * Math.Min(scale, 1.2f)));
        MinimumSize = new Size(700, 480);
        StartPosition = FormStartPosition.CenterParent;

        try
        {
            string iconPath = Path.Combine(AppContext.BaseDirectory, "Assets", "novaplay.ico");
            if (File.Exists(iconPath))
                Icon = new Icon(iconPath);
        }
        catch { }

        BuildUi(scale);
    }

    private void BuildUi(float scale)
    {
        var lblTitle = new Label
        {
            Dock = DockStyle.Top,
            Height = (int)(48 * scale),
            Text = $"Guida Rapida di NovaPlay {AppConfig.AppVersion} (JAWS, NVDA e ZoomText)",
            ForeColor = Color.FromArgb(255, 215, 0),
            Font = new Font("Segoe UI", 12.5f * scale, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(14, 0, 14, 0)
        };

        _txtGuide = new TextBox
        {
            Dock = DockStyle.Fill,
            Multiline = true,
            ReadOnly = true,
            ScrollBars = ScrollBars.Vertical,
            BackColor = Color.FromArgb(18, 18, 18),
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 12f * scale, FontStyle.Regular),
            BorderStyle = BorderStyle.FixedSingle,
            AccessibleName = "Testo della guida di NovaPlay",
            Text =
                $"Benvenuto in NovaPlay {AppConfig.AppVersion} — NovAusili Tecnologie Assistive\r\n" +
                "============================================================\r\n\r\n" +
                "1. COME CERCARE MUSICA O VIDEO SU YOUTUBE\r\n" +
                "- Appena apri NovaPlay il cursore si trova nella casella CERCA SU YOUTUBE.\r\n" +
                "- Scrivi il titolo di una canzone, un artista o incolla un link YouTube.\r\n" +
                "- Premi INVIO (oppure vai su CERCA) per avviare la ricerca.\r\n" +
                "- Al termine della ricerca il focus passa automaticamente sulla LISTA RISULTATI.\r\n\r\n" +
                "2. NAVIGAZIONE COMPLETA CON LE FRECCE (JAWS / NVDA / ZOOMTEXT)\r\n" +
                "- Frecce SU e GIÙ nella lista risultati: scorri i brani o i video trovati.\r\n" +
                "- Freccia DESTRA o INVIO su un risultato: passa subito ai pulsanti ANTEPRIMA, SCARICA AUDIO e SCARICA VIDEO.\r\n" +
                "- Frecce SINISTRA e DESTRA sui pulsanti: ti sposti tra i comandi della stessa riga.\r\n" +
                "- Frecce SU e GIÙ sui pulsanti: ti sposti tra la riga di ricerca, la barra azioni e la lista risultati.\r\n" +
                "- Freccia SINISTRA dalla lista risultati: torna subito nella casella CERCA SU YOUTUBE.\r\n" +
                "- Tasto ALT: apre la barra dei menu in alto (File, Impostazioni, Aiuto).\r\n" +
                "- TAB e MAIUSC+TAB funzionano sempre in modo classico su tutti i comandi.\r\n\r\n" +
                "3. DOVE VENGONO SALVATI I FILE\r\n" +
                "- SCARICA AUDIO salva il brano in MP3 nella cartella arancione MUSICA SCARICATA sul Desktop.\r\n" +
                "- SCARICA VIDEO salva il filmato in MP4 nella cartella arancione VIDEO SCARICATI sul Desktop.\r\n\r\n" +
                "4. COMANDI RAPIDI DA TASTIERA\r\n" +
                "- CTRL + F : vai subito alla casella di ricerca\r\n" +
                "- CTRL + , : apre le IMPOSTAZIONI (caratteri, qualità, suoni, aggiornamenti)\r\n" +
                "- ALT + A  : avvia ANTEPRIMA del risultato selezionato\r\n" +
                "- ALT + M  : avvia SCARICA AUDIO (MP3)\r\n" +
                "- ALT + V  : avvia SCARICA VIDEO (MP4)\r\n" +
                "- ESC      : annulla l'operazione in corso oppure torna alla ricerca\r\n" +
                "- F1       : apre questa guida\r\n\r\n" +
                "5. AGGIORNAMENTI AUTOMATICI E IMPOSTAZIONI\r\n" +
                "- Di default NovaPlay controlla e installa automaticamente gli aggiornamenti all'avvio.\r\n" +
                "- Puoi disattivarli o riattivarli in qualsiasi momento dalla finestra IMPOSTAZIONI."
        };

        var bottomPanel = new TableLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = (int)(64 * scale),
            ColumnCount = 2,
            RowCount = 1,
            Padding = new Padding(12, 8, 12, 10),
            BackColor = Color.FromArgb(26, 26, 26)
        };
        bottomPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        bottomPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
        bottomPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));

        _btnOpenLog = new AccessibleButton
        {
            Text = "APRI LOG DIAGNOSTICO",
            AccessibleName = "Apri file di log diagnostico",
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 0, 10, 0),
            Font = new Font("Segoe UI", 11f * scale, FontStyle.Bold)
        };
        _btnOpenLog.Click += (_, _) => LogService.OpenLogFile();

        _btnClose = new AccessibleButton
        {
            Text = "CHIUDI GUIDA",
            AccessibleName = "Chiudi guida",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 11f * scale, FontStyle.Bold)
        };
        _btnClose.Click += (_, _) => Close();

        bottomPanel.Controls.Add(_btnOpenLog, 0, 0);
        bottomPanel.Controls.Add(_btnClose, 1, 0);

        var padPanel = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(14, 4, 14, 4)
        };
        padPanel.Controls.Add(_txtGuide);

        Controls.Add(padPanel);
        Controls.Add(lblTitle);
        Controls.Add(bottomPanel);

        Shown += (_, _) =>
        {
            _txtGuide.SelectionStart = 0;
            _txtGuide.SelectionLength = 0;
            _txtGuide.Focus();
        };
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == Keys.Escape)
        {
            Close();
            return true;
        }

        if (ActiveControl == _btnOpenLog || ActiveControl == _btnClose)
        {
            if (keyData == Keys.Left || keyData == Keys.Right)
            {
                if (ActiveControl == _btnOpenLog) _btnClose.Focus();
                else _btnOpenLog.Focus();
                return true;
            }
            if (keyData == Keys.Up)
            {
                _txtGuide.Focus();
                return true;
            }
        }

        return base.ProcessCmdKey(ref msg, keyData);
    }
}
