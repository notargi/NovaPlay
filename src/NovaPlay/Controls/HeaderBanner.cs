using System.Drawing.Drawing2D;
using NovaPlay.Models;

namespace NovaPlay.Controls;

public sealed class HeaderBanner : Panel
{
    private Image? _appIconImage;
    private Image? _novausiliLogo;
    private ThemePalette _palette = ThemePalette.FromTheme(ColorTheme.BiancoSuNero);

    public HeaderBanner()
    {
        Height = 88;
        Dock = DockStyle.Top;
        TabStop = false;
        AccessibleRole = AccessibleRole.Graphic;
        AccessibleName = "Intestazione NovaPlay NovAusili Tecnologie Assistive";
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);

        LoadImages();
    }

    public void ApplyTheme(ThemePalette palette)
    {
        _palette = palette;
        Invalidate();
    }

    private void LoadImages()
    {
        string assetsDir = Path.Combine(AppContext.BaseDirectory, "Assets");
        string iconPath = Path.Combine(assetsDir, "novaplay_icon.png");
        string logoPath = Path.Combine(assetsDir, "novausili_logo.png");

        try
        {
            if (File.Exists(iconPath))
                _appIconImage = Image.FromFile(iconPath);
        }
        catch { }

        try
        {
            if (File.Exists(logoPath))
                _novausiliLogo = Image.FromFile(logoPath);
        }
        catch { }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        using (var bgBrush = new LinearGradientBrush(
            ClientRectangle,
            _palette.HeaderTopBg,
            _palette.HeaderBottomBg,
            LinearGradientMode.Vertical))
        {
            g.FillRectangle(bgBrush, ClientRectangle);
        }

        using (var bottomPen = new Pen(_palette.HeaderSeparator, 2f))
        {
            g.DrawLine(bottomPen, 0, Height - 1, Width, Height - 1);
        }

        using var titleFont = new Font("Segoe UI", 23f, FontStyle.Bold, GraphicsUnit.Point);
        using var versionFont = new Font("Segoe UI", 8.5f, FontStyle.Regular, GraphicsUnit.Point);
        using var titleBrush = new SolidBrush(_palette.HeaderText);
        using var subBrush = new SolidBrush(_palette.HeaderSubText);

        int x = 16;
        int titleY = 14;

        g.DrawString("Nova", titleFont, titleBrush, x, titleY);
        var novaSize = g.MeasureString("Nova", titleFont);
        int iconX = x + (int)novaSize.Width - 8;
        int iconSize = 44;

        if (_appIconImage != null)
        {
            g.DrawImage(_appIconImage, new Rectangle(iconX, 18, iconSize, iconSize));
        }
        else
        {
            using var orangeBrush = new SolidBrush(Color.FromArgb(245, 118, 10));
            g.FillEllipse(orangeBrush, iconX, 18, iconSize, iconSize);
        }

        int playX = iconX + iconSize;
        g.DrawString("Play", titleFont, titleBrush, playX, titleY);
        var playSize = g.MeasureString("Play", titleFont);

        g.DrawString($"NovaPlay Versione {AppConfig.AppVersion}", versionFont, subBrush, x + 4, 61);

        int sepX = playX + (int)playSize.Width + 12;
        using (var sepPen = new Pen(_palette.HeaderSeparator, 1.3f))
        {
            g.DrawLine(sepPen, sepX, 16, sepX, Height - 16);
        }

        using var subFont = new Font("Segoe UI", 10.5f, FontStyle.Regular, GraphicsUnit.Point);
        string subtitle = "Software Accessibile per la ricerca di Musica e Video";
        int subX = sepX + 12;
        int subY = 34;
        g.DrawString(subtitle, subFont, titleBrush, subX, subY);
        var subSize = g.MeasureString(subtitle, subFont);

        int rightMargin = 16;
        int logoBoxW = 205;
        int logoBoxH = 60;
        int logoX = Width - logoBoxW - rightMargin;
        int logoY = (Height - logoBoxH) / 2;

        if (_novausiliLogo != null && logoX > subX + 100)
        {
            float aspect = (float)_novausiliLogo.Width / _novausiliLogo.Height;
            int drawH = logoBoxH;
            int drawW = (int)(drawH * aspect);
            if (drawW > 220)
            {
                drawW = 220;
                drawH = (int)(drawW / aspect);
            }
            logoX = Width - drawW - rightMargin;
            logoY = (Height - drawH) / 2;
            g.DrawImage(_novausiliLogo, new Rectangle(logoX, logoY, drawW, drawH));
        }

        // Motivo grafico centrale: pentagramma fluente con note musicali e badge video
        int motifStartX = subX + (int)subSize.Width + 18;
        int motifEndX = logoX - 22;
        if (motifEndX - motifStartX > 100)
        {
            DrawMusicalMotif(g, motifStartX, motifEndX, Height);
        }
    }

    private void DrawMusicalMotif(Graphics g, int startX, int endX, int height)
    {
        int width = endX - startX;
        float centerY = height * 0.52f;

        // 1. Pentagramma sinuoso a 5 linee sottili
        Color staffColor = _palette.IsLightTheme
            ? Color.FromArgb(95, 30, 40, 95)
            : Color.FromArgb(90, _palette.HeaderText.R, _palette.HeaderText.G, _palette.HeaderText.B);

        using var staffPen = new Pen(staffColor, 1.15f);
        int samples = Math.Max(36, width / 6);

        for (int line = -2; line <= 2; line++)
        {
            var pts = new PointF[samples];
            float lineOffset = line * 6.5f;
            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / (samples - 1);
                float px = startX + t * width;
                float curve = (float)Math.Sin(t * Math.PI * 2.15) * 9.5f;
                pts[i] = new PointF(px, centerY + lineOffset + curve);
            }
            g.DrawCurve(staffPen, pts, 0.45f);
        }

        // Palette note coordinata al tema e al marchio NovAusili (arancione, oro, blu/bianco)
        Color cOrange = Color.FromArgb(255, 138, 12);
        Color cGold = _palette.IsLightTheme ? Color.FromArgb(215, 108, 0) : Color.FromArgb(255, 215, 45);
        Color cAccent = _palette.IsLightTheme ? Color.FromArgb(22, 34, 118) : _palette.HeaderText;

        // 2. Coppia di crome legate a sinistra
        float x1 = startX + width * 0.14f;
        float y1 = centerY + (float)Math.Sin(0.14 * Math.PI * 2.15) * 9.5f + 6f;
        DrawBeamedNotes(g, x1, y1, x1 + 26f, y1 - 8f, cOrange);

        // 3. Nota singola con coda al centro-sinistra
        float x2 = startX + width * 0.36f;
        float y2 = centerY + (float)Math.Sin(0.36 * Math.PI * 2.15) * 9.5f - 2f;
        DrawSingleEighthNote(g, x2, y2, cGold);

        // 4. Piccolo badge pellicola/play centrale (richiama "Musica e Video")
        float xMid = startX + width * 0.56f;
        float yMid = centerY + (float)Math.Sin(0.56 * Math.PI * 2.15) * 9.5f;
        DrawMiniVideoBadge(g, xMid, yMid, cOrange, cAccent);

        // 5. Coppia di crome legate a destra
        float x3 = startX + width * 0.74f;
        float y3 = centerY + (float)Math.Sin(0.74 * Math.PI * 2.15) * 9.5f + 4f;
        DrawBeamedNotes(g, x3, y3, x3 + 24f, y3 - 10f, cAccent);

        // 6. Piccola nota finale brillante
        if (width > 240)
        {
            float x4 = startX + width * 0.91f;
            float y4 = centerY + (float)Math.Sin(0.91 * Math.PI * 2.15) * 9.5f - 4f;
            DrawSingleEighthNote(g, x4, y4, cOrange);
        }
    }

    private static void DrawNoteHead(Graphics g, float cx, float cy, Color color)
    {
        var state = g.Save();
        g.TranslateTransform(cx, cy);
        g.RotateTransform(-22f);
        using var brush = new SolidBrush(color);
        g.FillEllipse(brush, -6.5f, -4.5f, 13f, 9f);
        g.Restore(state);
    }

    private static void DrawBeamedNotes(Graphics g, float x1, float y1, float x2, float y2, Color color)
    {
        float stemH = 26f;
        float sx1 = x1 + 5.2f;
        float sx2 = x2 + 5.2f;
        float topY1 = y1 - stemH;
        float topY2 = y2 - stemH;

        DrawNoteHead(g, x1, y1, color);
        DrawNoteHead(g, x2, y2, color);

        using var stemPen = new Pen(color, 2.3f);
        g.DrawLine(stemPen, sx1, y1, sx1, topY1);
        g.DrawLine(stemPen, sx2, y2, sx2, topY2);

        using var beamBrush = new SolidBrush(color);
        var beam = new[]
        {
            new PointF(sx1 - 1f, topY1),
            new PointF(sx2 + 1f, topY2),
            new PointF(sx2 + 1f, topY2 + 5.2f),
            new PointF(sx1 - 1f, topY1 + 5.2f)
        };
        g.FillPolygon(beamBrush, beam);
    }

    private static void DrawSingleEighthNote(Graphics g, float x, float y, Color color)
    {
        float stemH = 25f;
        float sx = x + 5.2f;
        float topY = y - stemH;

        DrawNoteHead(g, x, y, color);

        using var stemPen = new Pen(color, 2.3f);
        g.DrawLine(stemPen, sx, y, sx, topY);

        using var flagPen = new Pen(color, 2.6f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
        g.DrawBezier(
            flagPen,
            new PointF(sx, topY + 1f),
            new PointF(sx + 10f, topY + 4f),
            new PointF(sx + 12f, topY + 12f),
            new PointF(sx + 6f, topY + 17f));
    }

    private static void DrawMiniVideoBadge(Graphics g, float cx, float cy, Color ringColor, Color triColor)
    {
        float r = 13.5f;
        using var fill = new SolidBrush(Color.FromArgb(40, ringColor.R, ringColor.G, ringColor.B));
        using var pen = new Pen(ringColor, 2.0f);
        g.FillEllipse(fill, cx - r, cy - r, r * 2, r * 2);
        g.DrawEllipse(pen, cx - r, cy - r, r * 2, r * 2);

        var tri = new[]
        {
            new PointF(cx - 3.5f, cy - 5.5f),
            new PointF(cx + 6.5f, cy),
            new PointF(cx - 3.5f, cy + 5.5f)
        };
        using var triBrush = new SolidBrush(triColor);
        g.FillPolygon(triBrush, tri);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _appIconImage?.Dispose();
            _novausiliLogo?.Dispose();
        }
        base.Dispose(disposing);
    }
}
