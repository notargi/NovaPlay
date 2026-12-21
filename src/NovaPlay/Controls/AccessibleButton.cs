using System.Drawing.Drawing2D;

namespace NovaPlay.Controls;

/// <summary>
/// Pulsante nativo WinForms (100% compatibile JAWS, NVDA e ZoomText) con alto contrasto
/// e bordo giallo oro evidente quando riceve il focus da tastiera.
/// </summary>
public sealed class AccessibleButton : Button
{
    private bool _isHovered;
    private bool _isPressed;

    public AccessibleButton()
    {
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        BackColor = Color.FromArgb(24, 24, 24);
        ForeColor = Color.White;
        Font = new Font("Segoe UI", 11.5f, FontStyle.Regular, GraphicsUnit.Point);
        Cursor = Cursors.Hand;
        UseVisualStyleBackColor = false;
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        _isHovered = true;
        Invalidate();
        base.OnMouseEnter(e);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        _isHovered = false;
        _isPressed = false;
        Invalidate();
        base.OnMouseLeave(e);
    }

    protected override void OnMouseDown(MouseEventArgs mevent)
    {
        if (mevent.Button == MouseButtons.Left)
        {
            _isPressed = true;
            Invalidate();
        }
        base.OnMouseDown(mevent);
    }

    protected override void OnMouseUp(MouseEventArgs mevent)
    {
        _isPressed = false;
        Invalidate();
        base.OnMouseUp(mevent);
    }

    protected override void OnGotFocus(EventArgs e)
    {
        Invalidate();
        base.OnGotFocus(e);
    }

    protected override void OnLostFocus(EventArgs e)
    {
        Invalidate();
        base.OnLostFocus(e);
    }

    protected override void OnEnabledChanged(EventArgs e)
    {
        Invalidate();
        base.OnEnabledChanged(e);
    }

    protected override void OnPaint(PaintEventArgs pevent)
    {
        var g = pevent.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        Color fillColor;
        Color borderColor;
        Color textColor;
        float borderWidth;

        if (!Enabled)
        {
            fillColor = Color.FromArgb(26, 26, 26);
            borderColor = Color.FromArgb(145, 145, 145);
            textColor = Color.FromArgb(120, 120, 120);
            borderWidth = 1.6f;
        }
        else if (Focused)
        {
            fillColor = _isPressed ? Color.FromArgb(24, 72, 120) : Color.FromArgb(20, 52, 86);
            borderColor = Color.FromArgb(255, 215, 0);
            textColor = Color.White;
            borderWidth = 3.2f;
        }
        else if (_isPressed)
        {
            fillColor = Color.FromArgb(62, 62, 62);
            borderColor = Color.White;
            textColor = Color.White;
            borderWidth = 2.0f;
        }
        else if (_isHovered)
        {
            fillColor = Color.FromArgb(44, 44, 44);
            borderColor = Color.White;
            textColor = Color.White;
            borderWidth = 2.0f;
        }
        else
        {
            fillColor = Color.FromArgb(22, 22, 22);
            borderColor = Color.FromArgb(235, 235, 235);
            textColor = Color.White;
            borderWidth = 1.8f;
        }

        using var bgBrush = new SolidBrush(fillColor);
        g.FillRectangle(bgBrush, ClientRectangle);

        float inset = borderWidth / 2f;
        using var pen = new Pen(borderColor, borderWidth);
        g.DrawRectangle(pen, inset, inset, Width - borderWidth - 0.5f, Height - borderWidth - 0.5f);

        TextFormatFlags flags = TextFormatFlags.HorizontalCenter |
                                TextFormatFlags.VerticalCenter |
                                TextFormatFlags.EndEllipsis |
                                TextFormatFlags.SingleLine;

        TextRenderer.DrawText(g, Text, Font, ClientRectangle, textColor, flags);
    }
}
