using System.Drawing.Drawing2D;
using NovaPlay.Models;

namespace NovaPlay.Controls;

/// <summary>
/// Pulsante nativo WinForms (100% compatibile JAWS, NVDA e ZoomText) con supporto completo
/// ai temi ad alto contrasto e focus ben visibile da tastiera.
/// </summary>
public sealed class AccessibleButton : Button
{
    private bool _isHovered;
    private bool _isPressed;
    private ThemePalette _palette = ThemePalette.FromTheme(ColorTheme.BiancoSuNero);

    public AccessibleButton()
    {
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        BackColor = _palette.ButtonBg;
        ForeColor = _palette.ButtonText;
        Font = new Font("Segoe UI", 11.5f, FontStyle.Regular, GraphicsUnit.Point);
        Cursor = Cursors.Hand;
        UseVisualStyleBackColor = false;
        AccessibleRole = AccessibleRole.PushButton;
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
    }

    public void ApplyTheme(ThemePalette palette)
    {
        _palette = palette;
        BackColor = palette.ButtonBg;
        ForeColor = palette.ButtonText;
        Invalidate();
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
            fillColor = _palette.ButtonDisabledBg;
            borderColor = _palette.ButtonDisabledBorder;
            textColor = _palette.ButtonDisabledText;
            borderWidth = 1.6f;
        }
        else if (Focused)
        {
            fillColor = _isPressed ? _palette.ButtonPressedBg : _palette.ButtonFocusBg;
            borderColor = _palette.ButtonFocusBorder;
            textColor = _palette.ButtonFocusText;
            borderWidth = 3.2f;
        }
        else if (_isPressed)
        {
            fillColor = _palette.ButtonPressedBg;
            borderColor = _palette.ButtonBorder;
            textColor = _palette.ButtonText;
            borderWidth = 2.0f;
        }
        else if (_isHovered)
        {
            fillColor = _palette.ButtonHoverBg;
            borderColor = _palette.ButtonBorder;
            textColor = _palette.ButtonText;
            borderWidth = 2.0f;
        }
        else
        {
            fillColor = _palette.ButtonBg;
            borderColor = _palette.ButtonBorder;
            textColor = _palette.ButtonText;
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
