using System.ComponentModel;

namespace Dawn.Common.Windows.Desktop.Themes.RiotTrayContextTheme;

public class RiotMenuItem(string text) : ToolStripMenuItem(text)
{
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color? HighlightColor { get; set; }
}