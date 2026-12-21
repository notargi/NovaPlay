using NovaPlay.Models;

namespace NovaPlay.Controls;

public sealed class DarkMenuRenderer : ToolStripProfessionalRenderer
{
    private readonly ThemePalette _palette;

    public DarkMenuRenderer() : this(ThemePalette.FromTheme(ColorTheme.BiancoSuNero))
    {
    }

    public DarkMenuRenderer(ThemePalette palette) : base(new ThemedColorTable(palette))
    {
        _palette = palette;
        RoundedEdges = false;
    }

    protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
    {
        if (!e.Item.Enabled)
        {
            e.TextColor = _palette.ButtonDisabledText;
        }
        else if (e.Item.Selected || e.Item.Pressed)
        {
            e.TextColor = _palette.MenuSelectedText;
        }
        else
        {
            e.TextColor = _palette.MenuText;
        }
        base.OnRenderItemText(e);
    }

    protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
    {
        var rect = new Rectangle(Point.Empty, e.Item.Size);
        Color bg = (e.Item.Selected || e.Item.Pressed)
            ? _palette.MenuSelectedBg
            : _palette.MenuBg;

        using var brush = new SolidBrush(bg);
        e.Graphics.FillRectangle(brush, rect);

        if (e.Item.Selected)
        {
            using var pen = new Pen(_palette.MenuFocusBorder, 2f);
            e.Graphics.DrawRectangle(pen, 1, 1, rect.Width - 3, rect.Height - 3);
        }
    }

    private sealed class ThemedColorTable : ProfessionalColorTable
    {
        private readonly ThemePalette _p;
        public ThemedColorTable(ThemePalette p) => _p = p;

        public override Color MenuStripGradientBegin => _p.MenuBg;
        public override Color MenuStripGradientEnd => _p.MenuBg;
        public override Color ToolStripDropDownBackground => _p.MenuBg;
        public override Color ImageMarginGradientBegin => _p.MenuBg;
        public override Color ImageMarginGradientMiddle => _p.MenuBg;
        public override Color ImageMarginGradientEnd => _p.MenuBg;
        public override Color MenuBorder => _p.MenuBorder;
        public override Color MenuItemBorder => _p.MenuFocusBorder;
        public override Color MenuItemSelected => _p.MenuSelectedBg;
        public override Color MenuItemPressedGradientBegin => _p.MenuSelectedBg;
        public override Color MenuItemPressedGradientEnd => _p.MenuSelectedBg;
        public override Color SeparatorDark => _p.MenuBorder;
        public override Color SeparatorLight => _p.MenuBorder;
        public override Color CheckBackground => Color.FromArgb(245, 118, 10);
        public override Color CheckSelectedBackground => Color.FromArgb(245, 118, 10);
    }
}
