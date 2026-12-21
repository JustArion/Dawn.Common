namespace Dawn.Common.Windows.Desktop.Themes.RiotTrayContextTheme;

public static class RiotContextMenuDefaults
{
    public static Color ContextMenuStripBackgroundColor { get; set; } = Color.FromArgb(0x2B, 0x2B, 0x2B);
    public static Color ContextMenuStripBorderColor { get; set; } = Color.FromArgb(0xA0, 0xA0, 0xA0);
    public static Color ContextMenuStripTextColor { get; set; } = Color.FromArgb(0xf9, 0xf9, 0xf9);
    public static Color ContextMenuStripHoverColor { get; set; } = Color.FromArgb(0x1F, 0x1E, 0x21);

    public static int ToolStripSeparatorHeight { get; set; } = 1;
    public static int ToolStripItemHeight { get; set; } = 34;
    public static int ToolStripItemWidth { get; set; } = 266;
    public static int MenuItemHeight { get; set; } = 25;
}