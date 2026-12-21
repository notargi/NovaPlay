using System.Drawing.Drawing2D;

namespace NovaPlay.Controls;

public sealed class HeaderBanner : Panel
{
    private Image? _appIconImage;
    private Image? _novausiliLogo;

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
            Color.FromArgb(88, 88, 88),
            Color.FromArgb(72, 72, 72),
            LinearGradientMode.Vertical))
        {
            g.FillRectangle(bgBrush, ClientRectangle);
        }

        using (var bottomPen = new Pen(Color.FromArgb(35, 35, 35), 2f))
        {
            g.DrawLine(bottomPen, 0, Height - 1, Width, Height - 1);
        }

        using var titleFont = new Font("Segoe UI", 23f, FontStyle.Bold, GraphicsUnit.Point);
        using var versionFont = new Font("Segoe UI", 8.5f, FontStyle.Regular, GraphicsUnit.Point);
        using var whiteBrush = new SolidBrush(Color.White);
        using var lightGreyBrush = new SolidBrush(Color.FromArgb(215, 215, 215));

        int x = 16;
        int titleY = 14;

        g.DrawString("Nova", titleFont, whiteBrush, x, titleY);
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
        g.DrawString("Play", titleFont, whiteBrush, playX, titleY);
        var playSize = g.MeasureString("Play", titleFont);

        g.DrawString($"NovaPlay Versione {AppConfig.AppVersion}", versionFont, lightGreyBrush, x + 4, 61);

        int sepX = playX + (int)playSize.Width + 12;
        using (var sepPen = new Pen(Color.FromArgb(145, 145, 145), 1.2f))
        {
            g.DrawLine(sepPen, sepX, 16, sepX, Height - 16);
        }

        using var subFont = new Font("Segoe UI", 10.5f, FontStyle.Regular, GraphicsUnit.Point);
        string subtitle = "Software Semplificato per la ricerca di Musica e Video";
        int subX = sepX + 12;
        int subY = 34;
        g.DrawString(subtitle, subFont, whiteBrush, subX, subY);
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

        int waveStartX = subX + (int)subSize.Width + 10;
        int waveEndX = logoX - 18;
        if (waveEndX - waveStartX > 60)
        {
            DrawAudioWaveform(g, waveStartX, waveEndX, Height / 2);
        }
    }

    private static void DrawAudioWaveform(Graphics g, int startX, int endX, int centerY)
    {
        int width = endX - startX;
        int pointsCount = Math.Max(40, width / 2);
        var pts = new PointF[pointsCount];

        for (int i = 0; i < pointsCount; i++)
        {
            float t = (float)i / (pointsCount - 1);
            float x = startX + t * width;

            double env = Math.Exp(-Math.Pow((t - 0.62) / 0.18, 2)) * 31.0
                       + Math.Exp(-Math.Pow((t - 0.38) / 0.14, 2)) * 10.0
                       + 2.5;

            double wave = Math.Sin(t * 95.0) * 0.65 + Math.Sin(t * 210.0) * 0.35;
            float y = centerY + (float)(wave * env);
            pts[i] = new PointF(x, Math.Clamp(y, 10, 76));
        }

        using var brush = new LinearGradientBrush(
            new PointF(startX, centerY),
            new PointF(endX, centerY),
            Color.FromArgb(255, 220, 40),
            Color.FromArgb(235, 30, 125));

        var blend = new ColorBlend
        {
            Colors = new[]
            {
                Color.FromArgb(255, 215, 35),
                Color.FromArgb(255, 130, 30),
                Color.FromArgb(240, 45, 70),
                Color.FromArgb(230, 25, 135)
            },
            Positions = new[] { 0f, 0.35f, 0.68f, 1f }
        };
        brush.InterpolationColors = blend;

        using var pen = new Pen(brush, 2.0f)
        {
            LineJoin = LineJoin.Round
        };
        g.DrawLines(pen, pts);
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
