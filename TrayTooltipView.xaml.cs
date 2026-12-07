using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;

namespace MCHOSE;

/// <summary>Custom glowing, theme-matched popup shown when hovering over the tray icon.</summary>
public partial class TrayTooltipView : Window
{
    private readonly DispatcherTimer _hideTimer;
    private POINT _anchor;

    public TrayTooltipView()
    {
        InitializeComponent();
        _hideTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(100) };
        _hideTimer.Tick += OnHideTick;
        AppThemes.ApplyPulseGlow(PercentGlow);
        AppThemes.ThemeApplied += OnThemeApplied;
        Closed += (_, _) => AppThemes.ThemeApplied -= OnThemeApplied;
    }

    private void OnThemeApplied() => AppThemes.ApplyPulseGlow(PercentGlow);

    public void Update(MonitorSnapshot s)
    {
        DeviceText.Text = Texts.DeviceName(s);
        if (s.LastValid is not { } st)
        {
            PercentText.Text = "–";
            Bar.Value = 0;
            StatusText.Text = Texts.State(s);
            return;
        }

        bool live = s.State == MonitorState.Ok;
        PercentText.Text = st.BatteryPercent.ToString();
        Bar.Value = st.BatteryPercent;
        StatusText.Text = !live
            ? "Asleep / offline"
            : st.IsFull ? "✓ Fully charged"
            : st.IsCharging ? "⚡ Charging"
            : Texts.Connection(st.Connection);
    }

    public void ShowAtCursor()
    {
        if (!GetCursorPos(out var pt))
            return;

        _anchor = pt;
        if (!IsVisible)
        {
            // Force layout measurement before positioning.
            UpdateLayout();
            var dpi = VisualTreeHelper.GetDpi(this);
            double xDip = pt.X / dpi.DpiScaleX;
            double yDip = pt.Y / dpi.DpiScaleY;

            double w = ActualWidth > 0 ? ActualWidth : 268;
            double h = ActualHeight > 0 ? ActualHeight : 136;
            var work = SystemParameters.WorkArea;

            Left = Math.Clamp(xDip - w / 2, work.Left + 4, work.Right - w - 4);
            Top = yDip > work.Bottom - 20
                ? work.Bottom - h - 6
                : Math.Clamp(yDip - h - 14, work.Top + 4, work.Bottom - h - 4);

            Show();
            SpinGlow.Storyboard?.Resume(this);
        }
        _hideTimer.Start();
    }

    private void OnHideTick(object? sender, EventArgs e)
    {
        if (!GetCursorPos(out var pt))
        {
            HidePopup();
            return;
        }
        int dx = Math.Abs(pt.X - _anchor.X);
        int dy = Math.Abs(pt.Y - _anchor.Y);
        if (dx > 36 || dy > 36)
            HidePopup();
    }

    public void HidePopup()
    {
        _hideTimer.Stop();
        if (IsVisible)
        {
            SpinGlow.Storyboard?.Pause(this);
            Hide();
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct POINT { public int X; public int Y; }

    [DllImport("user32.dll")]
    private static extern bool GetCursorPos(out POINT lpPoint);
}
