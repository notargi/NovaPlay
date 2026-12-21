namespace NovaPlay.Controls;

public sealed class DarkMenuRenderer : ToolStripProfessionalRenderer
{
    public DarkMenuRenderer() : base(new DarkColorTable())
    {
        RoundedEdges = false;
    }

    protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
    {
        e.TextColor = e.Item.Enabled ? Color.White : Color.FromArgb(130, 130, 130);
        base.OnRenderItemText(e);
    }

    protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
    {
        var rect = new Rectangle(Point.Empty, e.Item.Size);
        Color bg = (e.Item.Selected || e.Item.Pressed)
            ? Color.FromArgb(20, 62, 108)
            : Color.FromArgb(34, 34, 34);

        using var brush = new SolidBrush(bg);
        e.Graphics.FillRectangle(brush, rect);

        if (e.Item.Selected)
        {
            using var pen = new Pen(Color.FromArgb(255, 215, 0), 2f);
            e.Graphics.DrawRectangle(pen, 1, 1, rect.Width - 3, rect.Height - 3);
        }
    }

    private sealed class DarkColorTable : ProfessionalColorTable
    {
        public override Color MenuStripGradientBegin => Color.FromArgb(34, 34, 34);
        public override Color MenuStripGradientEnd => Color.FromArgb(34, 34, 34);
        public override Color ToolStripDropDownBackground => Color.FromArgb(30, 30, 30);
        public override Color ImageMarginGradientBegin => Color.FromArgb(30, 30, 30);
        public override Color ImageMarginGradientMiddle => Color.FromArgb(30, 30, 30);
        public override Color ImageMarginGradientEnd => Color.FromArgb(30, 30, 30);
        public override Color MenuBorder => Color.FromArgb(200, 200, 200);
        public override Color MenuItemBorder => Color.FromArgb(255, 215, 0);
        public override Color MenuItemSelected => Color.FromArgb(20, 62, 108);
        public override Color MenuItemPressedGradientBegin => Color.FromArgb(20, 62, 108);
        public override Color MenuItemPressedGradientEnd => Color.FromArgb(20, 62, 108);
        public override Color SeparatorDark => Color.FromArgb(90, 90, 90);
        public override Color SeparatorLight => Color.FromArgb(90, 90, 90);
        public override Color CheckBackground => Color.FromArgb(245, 118, 10);
        public override Color CheckSelectedBackground => Color.FromArgb(245, 118, 10);
    }
}
