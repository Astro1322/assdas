using System.Drawing.Drawing2D;

namespace GAI.Ui;

public static class Theme
{
    public static readonly Color Navy = Color.FromArgb(22, 50, 79);
    public static readonly Color NavyDark = Color.FromArgb(14, 34, 55);
    public static readonly Color NavyLight = Color.FromArgb(31, 68, 104);
    public static readonly Color Accent = Color.FromArgb(45, 125, 210);
    public static readonly Color AccentDark = Color.FromArgb(32, 101, 176);
    public static readonly Color Background = Color.FromArgb(242, 245, 249);
    public static readonly Color Card = Color.White;
    public static readonly Color Border = Color.FromArgb(219, 226, 235);
    public static readonly Color Text = Color.FromArgb(27, 39, 51);
    public static readonly Color Muted = Color.FromArgb(107, 122, 140);
    public static readonly Color Success = Color.FromArgb(30, 132, 73);
    public static readonly Color Warning = Color.FromArgb(191, 129, 20);
    public static readonly Color Danger = Color.FromArgb(192, 57, 43);
    public static readonly Color DangerBorder = Color.FromArgb(231, 185, 180);

    public static readonly Color SidebarText = Color.FromArgb(209, 224, 238);
    public static readonly Color SidebarMuted = Color.FromArgb(173, 197, 222);
    public static readonly Color SoftBg = Color.FromArgb(248, 250, 253);
    public static readonly Color RowAlt = Color.FromArgb(249, 251, 253);
    public static readonly Color HeaderBg = Color.FromArgb(238, 243, 249);
    public static readonly Color Selection = Color.FromArgb(219, 234, 252);
    public static readonly Color HoverBg = Color.FromArgb(240, 244, 249);

    public static readonly Font Base = new("Segoe UI", 9.5f);
    public static readonly Font BaseBold = new("Segoe UI", 9.5f, FontStyle.Bold);
    public static readonly Font Small = new("Segoe UI", 8.5f);
    public static readonly Font Caption = new("Segoe UI", 8f, FontStyle.Bold);
    public static readonly Font Metric = new("Segoe UI Semibold", 26f);
    public static readonly Font H1 = new("Segoe UI Semibold", 20f);
    public static readonly Font H2 = new("Segoe UI Semibold", 14f);
    public static readonly Font H3 = new("Segoe UI Semibold", 11f);

    public static GraphicsPath RoundedRect(Rectangle bounds, int radius)
    {
        var path = new GraphicsPath();
        var d = radius * 2;
        path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
        path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
        path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }
}
