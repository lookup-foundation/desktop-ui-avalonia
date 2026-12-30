using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;
using LookupFoundation.UI.Avalonia.Inspection;
using LookupFoundation.UI.Avalonia.Tests.Theme;
using LookupFoundation.UI.Avalonia.Theme;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Inspection;

/// <summary>
///     Tests the default colors of the pictures with the accent colors of Windows.
/// </summary>
[TestExecutor<HeadlessTestExecutor>]
public sealed class PictureColorsTests
{
    /// <summary>
    ///     The smallest contrast between two neighboring parts of a picture.
    /// </summary>
    /// <remarks>WCAG 2.2, 1.4.11: https://www.w3.org/WAI/WCAG22/Understanding/non-text-contrast.html</remarks>
    private const double MinContrast = 3;

    /// <summary>
    ///     The colors of the page Settings > Personalization > Colors in Windows.
    /// </summary>
    private static readonly string[] AccentCodes =
    [
        "#FFB900", "#FF8C00", "#F7630C", "#CA5010", "#DA3B01", "#EF6950", "#D13438", "#FF4343",
        "#E74856", "#E81123", "#EA005E", "#C30052", "#E3008C", "#BF0077", "#C239B3", "#9A0089",
        "#0078D7", "#0063B1", "#8E8CD8", "#6B69D6", "#8764B8", "#744DA9", "#B146C2", "#881798",
        "#0099BC", "#2D7D9A", "#00B7C3", "#038387", "#00B294", "#018574", "#00CC6A", "#10893E",
        "#7A7574", "#5D5A58", "#68768A", "#515C6B", "#567C73", "#486860", "#498205", "#107C10",
        "#767676", "#4C4A48", "#69797E", "#4A5459", "#647C64", "#525E54", "#847545", "#7E735F"
    ];

    [Test]
    [Arguments("Light", new string[0])]
    [Arguments("Dark", new[] { "#FFB900" })]
    public async Task GeometryView_AccentColorsOfWindows_HaveEnoughContrast(string variantName, string[] expectedExceptions)
    {
        // Act
        var smallestContrasts = MeasureContrasts(variantName, static (view, page) =>
        {
            var sides = GetSides(view.SurfaceColor!.Value);
            Color[] lines = [view.EdgeColor!.Value, view.MeshColor!.Value, view.CurveColor!.Value];
            Color[] arrows = [view.NormalColor!.Value, view.AxisColor!.Value, view.DirectionColor!.Value];

            return lines.Concat(arrows).SelectMany(color => sides.Append(page).Select(neighbor => GetContrast(color, neighbor)));
        });

        // Assert
        await Assert.That(smallestContrasts.Where(static accent => accent.Value < MinContrast).Select(static accent => accent.Key)).IsEquivalentTo(expectedExceptions);
        await Assert.That(smallestContrasts.Values).All(static contrast => contrast > 2.6);
    }

    [Test]
    [Arguments("Light", 1.39)]
    [Arguments("Dark", 1.09)]
    public async Task GeometryView_AccentColorsOfWindows_HaveDistinctSides(string variantName, double minContrast)
    {
        // Act
        var smallestContrasts = MeasureContrasts(variantName, static (view, _) =>
        {
            var sides = GetSides(view.SurfaceColor!.Value);

            return sides.Zip(sides.Skip(1), ThemeColors.ContrastRatio);
        });

        // Assert
        await Assert.That(smallestContrasts.Values).All(contrast => contrast > minContrast);
        await Assert.That(smallestContrasts["#0078D7"]).IsGreaterThan(1.24);
    }

    [Test]
    [Arguments("Light")]
    [Arguments("Dark")]
    public async Task GeometryView_AxesOfPoint_HaveDifferentColors(string variantName)
    {
        // Act
        var smallestContrasts = MeasureContrasts(variantName, static (view, page) =>
        {
            Color[] axes = [view.XAxisColor!.Value, view.YAxisColor!.Value, view.ZAxisColor!.Value];

            return axes.Distinct().Count() == axes.Length ? axes.Select(axis => GetContrast(axis, page)) : [0];
        });

        // Assert
        await Assert.That(smallestContrasts["#0078D7"]).IsGreaterThan(MinContrast);
        await Assert.That(smallestContrasts.Values).All(static contrast => contrast > 2.8);
    }

    [Test]
    [MatrixDataSource]
    public async Task OutlineView_AccentColorsOfWindows_HaveEnoughContrast([Matrix("Light", "Dark")] string variantName)
    {
        // Arrange
        PictureExtensions.IncludePictureStyles();
        var size = new PixelSize(256, 208);

        foreach (var accentCode in AccentCodes)
        {
            using var colors = OpenTheme(variantName, accentCode);
            var view = new OutlineView { Width = size.Width, Height = size.Height, Loops = [new OutlineLoop([[new(0, 0, 0), new(4, 0, 0)], [new(4, 0, 0), new(4, 4, 0)], [new(4, 4, 0), new(0, 4, 0)], [new(0, 4, 0), new(0, 0, 0)]])] };
            colors.Show(view);

            // Act
            var area = view.ReadPixels(size)[size.Height / 2 * size.Width + size.Width / 2];
            var areaColor = Paint(Color.FromRgb(Divide(area.R, area.A), Divide(area.G, area.A), Divide(area.B, area.A)), area.A / 255d, colors.Page);
            var line = ((ISolidColorBrush)view.AccentBrush!).Color;
            var arrow = ((ISolidColorBrush)view.DirectionBrush!).Color;

            // Assert
            using (Assert.Multiple())
            {
                await Assert.That(ThemeColors.ContrastRatio(line, colors.Page)).IsGreaterThan(MinContrast).Because($"the accent color is {accentCode}");
                await Assert.That(ThemeColors.ContrastRatio(line, areaColor)).IsGreaterThan(MinContrast).Because($"the accent color is {accentCode}");
                await Assert.That(GetContrast(arrow, areaColor)).IsGreaterThan(MinContrast).Because($"the accent color is {accentCode}");
            }
        }

        // The pixels of a transparent picture are premultiplied
        static byte Divide(byte channel, byte alpha) => (byte)Math.Min(channel * 255 / alpha, 255);
    }

    [Test]
    public async Task GeometryView_AccentColorOrThemeChanges_ShowsNewColors()
    {
        // Arrange
        PictureExtensions.IncludePictureStyles();
        using var colors = OpenTheme("Light", "#0078D7");
        var view = new GeometryView();
        colors.Show(view);
        var lightColor = view.SurfaceColor;

        // Act
        Application.Current!.Resources["SystemAccentColorLight3"] = Colors.Lime;
        Dispatcher.UIThread.RunJobs();
        var newLightColor = view.SurfaceColor;
        TopLevel.GetTopLevel(view)!.RequestedThemeVariant = ThemeVariant.Dark;
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(lightColor).IsEqualTo(Color.Parse("#A6D8FF"));
            await Assert.That(newLightColor).IsEqualTo(Colors.Lime);
            await Assert.That(view.SurfaceColor).IsEqualTo(Color.Parse("#005A9E"));
            await Assert.That(view.EdgeColor).IsEqualTo(Colors.Lime);
        }
    }

    [Test]
    public async Task GeometryView_VariantThatInheritsDarkTheme_HasDarkColors()
    {
        // Arrange
        PictureExtensions.IncludePictureStyles();
        var view = new GeometryView();
        using var window = ControlWindow.Show(view);

        // Act
        window.Window.RequestedThemeVariant = new ThemeVariant("Night", ThemeVariant.Dark);
        Dispatcher.UIThread.RunJobs();

        // Assert
        await Assert.That(view.SurfaceColor).IsEqualTo(Color.Parse("#005A9E"));
    }

    private static Dictionary<string, double> MeasureContrasts(string variantName, Func<GeometryView, Color, IEnumerable<double>> measure)
    {
        PictureExtensions.IncludePictureStyles();
        var contrasts = new Dictionary<string, double>();

        foreach (var accentCode in AccentCodes)
        {
            using var colors = OpenTheme(variantName, accentCode);
            var view = new GeometryView();
            colors.Show(view);
            contrasts.Add(accentCode, measure(view, colors.Page).Min());
        }

        return contrasts;
    }

    private static ThemeColors OpenTheme(string variantName, string accentCode)
    {
        var variant = variantName == "Dark" ? ThemeVariant.Dark : ThemeVariant.Light;

        // The theme has fixed shades for its default accent color
        if (accentCode == "#0078D7")
        {
            ThemeLookup.FindTheme(Application.Current!).Palettes.Remove(variant);
        }
        else
        {
            ThemeLookup.FindTheme(Application.Current!).Palettes[variant] = new ColorPaletteResources { Accent = Color.Parse(accentCode) };
        }

        return ThemeColors.Open(variant);
    }

    // The top, the left side, and the right side of a box
    private static Color[] GetSides(Color surface)
    {
        return [surface, SurfaceLight.Shade(surface, (1 + SurfaceLight.DarkestTone) / 2), SurfaceLight.Shade(surface, SurfaceLight.DarkestTone)];
    }

    private static double GetContrast(Color color, Color background)
    {
        return ThemeColors.ContrastRatio(Paint(color, color.A / 255d, background), background);
    }

    private static Color Paint(Color color, double opacity, Color background)
    {
        return ThemeColors.Paint(new SolidColorBrush(Color.FromRgb(color.R, color.G, color.B), opacity), background);
    }
}
