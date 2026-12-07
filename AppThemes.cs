using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;

namespace MCHOSE;

public sealed record ThemeDefinition(
    string Id,
    string Name,
    Color BgDeep,
    Color BgSidebar,
    Color BgCard,
    Color BgCardHover,
    Color BgControl,
    Color BgControlHover,
    Color BorderSubtle,
    Color BorderMuted,
    Color[] CycleStops);

/// <summary>
/// Built-in dark themes and matching multi-color glow cycles shared by the UI and tray icon.
/// </summary>
public static class AppThemes
{
    public static readonly IReadOnlyList<ThemeDefinition> All =
    [
        new("aurora", "Aurora Cyber",
            C("#090C12"), C("#0D111A"), C("#151C2A"), C("#182132"), C("#1B2436"), C("#222D44"),
            C("#222C40"), C("#2B3750"),
            [C("#00F5D4"), C("#3B82F6"), C("#8B5CF6"), C("#EC4899")]),

        new("crimson", "Crimson Ember",
            C("#0E080A"), C("#140B0E"), C("#1E1115"), C("#25151A"), C("#2A171D"), C("#341D25"),
            C("#361E26"), C("#472732"),
            [C("#FF2A54"), C("#FF6B35"), C("#FFB703"), C("#FF4D8D")]),

        new("emerald", "Emerald Matrix",
            C("#070E0B"), C("#0A140F"), C("#101F18"), C("#14271E"), C("#172C22"), C("#1E382C"),
            C("#1D382B"), C("#274B3A"),
            [C("#00FF9D"), C("#10B981"), C("#06B6D4"), C("#84CC16")]),

        new("solar", "Solar Flare",
            C("#0E0A06"), C("#150F09"), C("#20170E"), C("#271C11"), C("#2D2014"), C("#382819"),
            C("#3B2B1A"), C("#4D3822"),
            [C("#FF9F1C"), C("#FFD166"), C("#FF5400"), C("#FF758F")]),

        new("synthwave", "Royal Synthwave",
            C("#0A0814"), C("#0F0C1D"), C("#17122D"), C("#1D1738"), C("#221B42"), C("#2B2252"),
            C("#2E2454"), C("#3D306E"),
            [C("#FF2E93"), C("#9D4EDD"), C("#6366F1"), C("#00E5FF")]),

        new("arctic", "Arctic Frost",
            C("#080D14"), C("#0C131E"), C("#121C2C"), C("#162336"), C("#1A283E"), C("#21324D"),
            C("#22344F"), C("#2D4569"),
            [C("#E0F2FE"), C("#38BDF8"), C("#3B82F6"), C("#5EEAD4")]),
    ];

    public static ThemeDefinition Get(string? id) =>
        All.FirstOrDefault(t => string.Equals(t.Id, id, StringComparison.OrdinalIgnoreCase)) ?? All[0];

    public static string CurrentThemeId { get; private set; } = "aurora";

    public static void Apply(string? id)
    {
        var t = Get(id);
        CurrentThemeId = t.Id;
        if (Application.Current is not { Resources: var res })
            return;

        res["BgDeepBrush"] = new SolidColorBrush(t.BgDeep);
        res["BgSidebarBrush"] = new SolidColorBrush(t.BgSidebar);
        res["BgCardBrush"] = new SolidColorBrush(t.BgCard);
        res["BgCardHoverBrush"] = new SolidColorBrush(t.BgCardHover);
        res["BgControlBrush"] = new SolidColorBrush(t.BgControl);
        res["BgControlHoverBrush"] = new SolidColorBrush(t.BgControlHover);
        res["BorderSubtleBrush"] = new SolidColorBrush(t.BorderSubtle);
        res["BorderMutedBrush"] = new SolidColorBrush(t.BorderMuted);

        res["AccentCyanColor"] = t.CycleStops[0];
        res["AccentCyanBrush"] = new SolidColorBrush(t.CycleStops[0]);
        res["AccentBlueBrush"] = new SolidColorBrush(t.CycleStops[1]);

        res["GlowStop0"] = t.CycleStops[0];
        res["GlowStop1"] = t.CycleStops[1];
        res["GlowStop2"] = t.CycleStops[2];
        res["GlowStop3"] = t.CycleStops[3];

        res["WindowAmbientBrush"] = new LinearGradientBrush
        {
            StartPoint = new Point(0, 0),
            EndPoint = new Point(1, 1),
            GradientStops =
            [
                new GradientStop(t.BgCard, 0.0),
                new GradientStop(t.BgDeep, 0.55),
                new GradientStop(t.BgSidebar, 1.0),
            ]
        };

        res["AccentGradientBrush"] = new LinearGradientBrush
        {
            StartPoint = new Point(0, 0),
            EndPoint = new Point(1, 0),
            GradientStops =
            [
                new GradientStop(t.CycleStops[0], 0.0),
                new GradientStop(t.CycleStops[1], 0.5),
                new GradientStop(t.CycleStops[2], 1.0),
            ]
        };

        var shineTransform = new TranslateTransform(0, 0);
        shineTransform.BeginAnimation(TranslateTransform.XProperty,
            new DoubleAnimation(0, 1, TimeSpan.FromSeconds(3.2)) { RepeatBehavior = RepeatBehavior.Forever });

        res["ShinyDarkTextBrush"] = new LinearGradientBrush
        {
            StartPoint = new Point(0, 0),
            EndPoint = new Point(1, 0.35),
            SpreadMethod = GradientSpreadMethod.Repeat,
            RelativeTransform = shineTransform,
            GradientStops =
            [
                new GradientStop(C("#1A202C"), 0.00),
                new GradientStop(C("#64748B"), 0.22),
                new GradientStop(C("#F1F5F9"), 0.38),
                new GradientStop(C("#475569"), 0.56),
                new GradientStop(C("#1E2533"), 0.78),
                new GradientStop(C("#1A202C"), 1.00),
            ]
        };

        var textGlow = new DropShadowEffect
        {
            BlurRadius = 10,
            ShadowDepth = 0,
            Opacity = 0.95,
            Color = t.CycleStops[0],
        };
        ApplyTextGlow(textGlow, t.Id);
        res["TextCycleGlow"] = textGlow;

        var pulseGlow = new DropShadowEffect
        {
            BlurRadius = 10,
            ShadowDepth = 0,
            Opacity = 0.75,
            Color = t.CycleStops[0],
        };
        ApplyPulseGlow(pulseGlow, t.Id);
        res["TextPulseGlow"] = pulseGlow;

        ThemeApplied?.Invoke();
    }

    public static event Action? ThemeApplied;

    public static void ApplyTextGlow(DropShadowEffect fx, string? id = null)
    {
        var stops = Get(id ?? CurrentThemeId).CycleStops;
        var anim = new ColorAnimationUsingKeyFrames
        {
            Duration = TimeSpan.FromSeconds(3.2),
            RepeatBehavior = RepeatBehavior.Forever,
        };
        anim.KeyFrames.Add(new LinearColorKeyFrame(stops[0], KeyTime.FromPercent(0.00)));
        anim.KeyFrames.Add(new LinearColorKeyFrame(stops[1], KeyTime.FromPercent(0.25)));
        anim.KeyFrames.Add(new LinearColorKeyFrame(stops[2], KeyTime.FromPercent(0.50)));
        anim.KeyFrames.Add(new LinearColorKeyFrame(stops[3], KeyTime.FromPercent(0.75)));
        anim.KeyFrames.Add(new LinearColorKeyFrame(stops[0], KeyTime.FromPercent(1.00)));
        fx.BeginAnimation(DropShadowEffect.ColorProperty, anim);
    }

    public static void ApplyPulseGlow(DropShadowEffect fx, string? id = null)
    {
        fx.BeginAnimation(DropShadowEffect.ColorProperty, null);
        fx.Color = Get(id ?? CurrentThemeId).CycleStops[0];

        var ease = new SineEase { EasingMode = EasingMode.EaseInOut };
        var dur = TimeSpan.FromSeconds(1.6);

        fx.BeginAnimation(DropShadowEffect.OpacityProperty,
            new DoubleAnimation(0.25, 0.95, dur) { AutoReverse = true, RepeatBehavior = RepeatBehavior.Forever, EasingFunction = ease });
        fx.BeginAnimation(DropShadowEffect.BlurRadiusProperty,
            new DoubleAnimation(8, 20, dur) { AutoReverse = true, RepeatBehavior = RepeatBehavior.Forever, EasingFunction = ease });
    }

    private static Color C(string hex) => (Color)ColorConverter.ConvertFromString(hex);
}
