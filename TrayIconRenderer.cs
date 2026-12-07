using System.Globalization;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using Drawing = System.Drawing;

namespace MCHOSE;

/// <summary>Bar colour/state. Full = on power and fully charged.</summary>
public enum BarKind { None, Good, Medium, Low, Charging, Full }

/// <param name="Text">The number (percent), or "?" when there is no reading.</param>
/// <param name="Level">Bar fill 0-100.</param>
/// <param name="Bar">Bar colour/state.</param>
/// <param name="Stale">Stale reading (mouse asleep / out of range) - icon is dimmed.</param>
/// <param name="Alert">Draw the number in a warning colour (low level).</param>
public sealed record TrayIconModel(string Text, int Level, BarKind Bar, bool Stale, bool Alert, string ThemeId = "aurora");

/// <summary>
/// Draws glowing neon tray icons: an obsidian badge with a color-cycling glowing perimeter
/// progress bar, crisp percentage readout, and optional charging bolt.
/// </summary>
public static class TrayIconRenderer
{
    private static readonly Typeface Font = new(
        new FontFamily("Segoe UI Variable Display, Segoe UI"),
        FontStyles.Normal, FontWeights.Bold, FontStretches.Normal);

    private static readonly Color[] AlertPalette =
    [
        Color.FromRgb(0xFF, 0x3B, 0x5C), // Crimson
        Color.FromRgb(0xFF, 0x8A, 0x00), // Amber
        Color.FromRgb(0xEC, 0x48, 0x99), // Magenta
    ];

    public const int CycleFrameCount = 24;

    /// <summary>Native tray icon size in pixels (depends on DPI scaling).</summary>
    public static int IconSize => Math.Max(16, GetSystemMetrics(SM_CXSMICON));

    public static Drawing.Icon Render(TrayIconModel m, double phase = 0)
    {
        int size = IconSize;
        return ToIcon(RenderBitmap(m, size, IsTaskbarLight(), phase), size);
    }

    /// <summary>
    /// Pre-renders a smooth color-cycling (and, when charging, level-filling) animation loop.
    /// Rendered once per state change so the timer only swaps ready-made icon handles.
    /// </summary>
    public static Drawing.Icon[] RenderAnimatedFrames(TrayIconModel m, bool animateChargeFill)
    {
        int size = IconSize;
        bool light = IsTaskbarLight();
        var frames = new Drawing.Icon[CycleFrameCount];
        for (int i = 0; i < CycleFrameCount; i++)
        {
            double phase = (double)i / CycleFrameCount;
            int level = animateChargeFill
                ? (i < CycleFrameCount - 4 ? (int)Math.Round(i * 100.0 / (CycleFrameCount - 5)) : 100)
                : m.Level;
            frames[i] = ToIcon(RenderBitmap(m with { Level = level }, size, light, phase), size);
        }
        return frames;
    }

    /// <summary>Saves sample icons as PNG (preview / documentation): --export-icons &lt;dir&gt;</summary>
    public static void ExportSamples(string dir)
    {
        System.IO.Directory.CreateDirectory(dir);
        var samples = new (string Name, TrayIconModel Model)[]
        {
            ("good", new("87", 87, BarKind.Good, false, false)),
            ("medium", new("42", 42, BarKind.Medium, false, false)),
            ("low", new("15", 15, BarKind.Low, false, true)),
            ("charging", new("63", 63, BarKind.Charging, false, false)),
            ("full", new("100", 100, BarKind.Full, false, false)),
            ("stale", new("58", 58, BarKind.Good, true, false)),
            ("unknown", new("?", 0, BarKind.None, true, false)),
        };
        foreach (var size in new[] { 24, 32 })
        foreach (var (name, model) in samples)
        {
            var enc = new PngBitmapEncoder();
            enc.Frames.Add(BitmapFrame.Create(RenderBitmap(model, size, false, 0.0)));
            using var f = System.IO.File.Create(System.IO.Path.Combine(dir, $"neon-{size}-{name}.png"));
            enc.Save(f);
        }
    }

    private static BitmapSource RenderBitmap(TrayIconModel m, int size, bool light, double phase)
    {
        var palette = m.Alert ? AlertPalette : AppThemes.Get(m.ThemeId).CycleStops;
        Color primary = SamplePalette(palette, phase);
        Color secondary = SamplePalette(palette, (phase + 0.28) % 1.0);

        double pad = Math.Max(1.0, Math.Round(size * 0.06));
        double corner = Math.Max(3.0, Math.Round(size * 0.22));
        var tileRect = new Rect(pad, pad, size - pad * 2, size - pad * 2);

        // Build the glowing outer/border layer with a subtle blur.
        var glowVisual = new DrawingVisual
        {
            Effect = new BlurEffect { Radius = Math.Max(1.8, size * 0.11), KernelType = KernelType.Gaussian }
        };
        using (var gdc = glowVisual.RenderOpen())
        {
            if (m.Stale) gdc.PushOpacity(0.40);
            var glowGrad = new LinearGradientBrush(primary, secondary, 45);
            var glowPen = new Pen(glowGrad, Math.Max(1.6, size * 0.11));
            gdc.DrawRoundedRectangle(null, glowPen, tileRect, corner, corner);
            if (m.Stale) gdc.Pop();
        }

        var mainVisual = new DrawingVisual();
        using (var dc = mainVisual.RenderOpen())
        {
            if (m.Stale)
                dc.PushOpacity(0.50);

            // Obsidian dark tile background so neon colors pop on any taskbar.
            var bgFill = light ? Color.FromArgb(0xEE, 0x0E, 0x14, 0x22) : Color.FromArgb(0xF2, 0x0A, 0x0F, 0x1A);
            dc.DrawRoundedRectangle(new SolidColorBrush(bgFill), null, tileRect, corner, corner);

            // Crisp cycling neon border.
            var borderBrush = new LinearGradientBrush(primary, secondary, new Point(0, 0), new Point(1, 1));
            double borderW = Math.Max(1.0, size * 0.065);
            dc.DrawRoundedRectangle(null, new Pen(borderBrush, borderW), tileRect, corner, corner);

            // Inner layout for text + bottom glowing progress bar.
            double innerPad = pad + borderW + Math.Max(1.0, size * 0.05);
            double barH = Math.Max(2.0, Math.Round(size * 0.13));
            double barY = size - innerPad - barH;
            double availW = size - innerPad * 2;
            double availH = Math.Max(6.0, barY - innerPad - Math.Max(1.0, size * 0.04));

            bool charging = m.Bar is BarKind.Charging or BarKind.Full;
            Geometry? bolt = charging ? Bolt(innerPad + availW, availH * 0.78, innerPad + availH * 0.10) : null;
            double textW = bolt is null ? availW : Math.Max(4.0, availW - bolt.Bounds.Width * 0.78);

            // Crisp percentage text.
            var ft = new FormattedText(m.Text, CultureInfo.InvariantCulture, FlowDirection.LeftToRight,
                Font, 100, Brushes.White, 1.0);
            Geometry geo = ft.BuildGeometry(new Point(0, 0));
            var b = geo.Bounds;
            if (!b.IsEmpty && b.Width > 0 && b.Height > 0)
            {
                double scale = Math.Min(textW / b.Width, availH / b.Height);
                double w = b.Width * scale, h = b.Height * scale;
                var t = new TransformGroup();
                t.Children.Add(new TranslateTransform(-b.X, -b.Y));
                t.Children.Add(new ScaleTransform(scale, scale));
                t.Children.Add(new TranslateTransform(
                    Math.Round(innerPad + (textW - w) / 2),
                    Math.Round(innerPad + (availH - h) / 2)));
                geo.Transform = t;

                if (bolt is not null)
                {
                    var outline = new Pen(Brushes.Black, Math.Max(1.0, size / 16.0)) { LineJoin = PenLineJoin.Round };
                    var cutout = Geometry.Combine(bolt, bolt.GetWidenedPathGeometry(outline), GeometryCombineMode.Union, null);
                    geo = Geometry.Combine(geo, cutout, GeometryCombineMode.Exclude, null);
                }

                Color textCol = m.Alert ? Color.FromRgb(0xFF, 0x6B, 0x81) : Colors.White;
                dc.DrawGeometry(new SolidColorBrush(textCol), null, geo);
            }

            if (bolt is not null)
                dc.DrawGeometry(new SolidColorBrush(primary), null, bolt);

            // Glowing level bar inside the bottom of the badge.
            var trackRect = new Rect(innerPad, barY, availW, barH);
            dc.DrawRoundedRectangle(new SolidColorBrush(Color.FromArgb(0x40, 0x94, 0xA3, 0xB8)), null, trackRect, barH / 2, barH / 2);
            if (m.Bar != BarKind.None && m.Level > 0)
            {
                double fillW = Math.Max(barH, Math.Round(availW * Math.Clamp(m.Level, 0, 100) / 100.0));
                var fillRect = new Rect(innerPad, barY, fillW, barH);
                dc.DrawRoundedRectangle(borderBrush, null, fillRect, barH / 2, barH / 2);
            }

            if (m.Stale)
                dc.Pop();
        }

        var rtb = new RenderTargetBitmap(size, size, 96, 96, PixelFormats.Pbgra32);
        rtb.Render(glowVisual);
        rtb.Render(mainVisual);
        return new FormatConvertedBitmap(rtb, PixelFormats.Bgra32, null, 0);
    }

    private static Color SamplePalette(Color[] palette, double phase)
    {
        double scaled = (phase % 1.0) * palette.Length;
        int idx = (int)Math.Floor(scaled) % palette.Length;
        int next = (idx + 1) % palette.Length;
        double t = scaled - Math.Floor(scaled);
        Color a = palette[idx], b = palette[next];
        return Color.FromRgb(
            (byte)Math.Round(a.R + (b.R - a.R) * t),
            (byte)Math.Round(a.G + (b.G - a.G) * t),
            (byte)Math.Round(a.B + (b.B - a.B) * t));
    }

    /// <summary>Material Design "bolt" icon outline (24×24 design grid, Apache 2.0).</summary>
    private static readonly Geometry BoltShape = Geometry.Parse(
        "M11,21h-1l1,-7H7.5c-0.58,0 -0.57,-0.32 -0.38,-0.66c0.19,-0.34 0.05,-0.08 0.07,-0.12" +
        "C8.48,10.94 10.42,7.54 13,3h1l-1,7h3.5c0.49,0 0.56,0.33 0.47,0.51l-0.07,0.15C12.96,17.55 11,21 11,21z");

    private static Geometry Bolt(double right, double height, double top)
    {
        var shape = BoltShape.Clone();
        var b = shape.Bounds;
        double scale = height / b.Height;
        var t = new TransformGroup();
        t.Children.Add(new TranslateTransform(-b.X, -b.Y));
        t.Children.Add(new ScaleTransform(scale, scale));
        t.Children.Add(new TranslateTransform(right - b.Width * scale, top));
        shape.Transform = t;
        return shape.GetFlattenedPathGeometry();
    }

    private static Drawing.Icon ToIcon(BitmapSource src, int size)
    {
        var pixels = new byte[size * size * 4];
        src.CopyPixels(pixels, size * 4, 0);

        using var bmp = new Drawing.Bitmap(size, size, Drawing.Imaging.PixelFormat.Format32bppArgb);
        var data = bmp.LockBits(new Drawing.Rectangle(0, 0, size, size),
            Drawing.Imaging.ImageLockMode.WriteOnly, Drawing.Imaging.PixelFormat.Format32bppArgb);
        for (int y = 0; y < size; y++)
            Marshal.Copy(pixels, y * size * 4, data.Scan0 + y * data.Stride, size * 4);
        bmp.UnlockBits(data);

        IntPtr hIcon = bmp.GetHicon();
        try
        {
            return (Drawing.Icon)Drawing.Icon.FromHandle(hIcon).Clone();
        }
        finally
        {
            DestroyIcon(hIcon);
        }
    }

    /// <summary>Whether the taskbar uses the light theme (the "Windows mode" setting).</summary>
    public static bool IsTaskbarLight()
    {
        using var key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize");
        return key?.GetValue("SystemUsesLightTheme") is int v && v != 0;
    }

    private const int SM_CXSMICON = 49;

    [DllImport("user32.dll")]
    private static extern int GetSystemMetrics(int nIndex);

    [DllImport("user32.dll")]
    private static extern bool DestroyIcon(IntPtr hIcon);
}
