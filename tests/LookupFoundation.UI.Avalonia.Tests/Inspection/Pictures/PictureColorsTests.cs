using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;
using LookupFoundation.UI.Avalonia.Inspection;
using LookupFoundation.UI.Avalonia.Tests.Theme;
using LookupFoundation.UI.Avalonia.Theme;
using TUnit.Assertions.Enums;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Inspection;

/// <summary>
///     Tests the default colors of the pictures in both themes.
/// </summary>
[TestExecutor<HeadlessTestExecutor>]
public sealed class PictureColorsTests
{
    /// <summary>
    ///     The smallest contrast between two neighboring parts of a picture.
    /// </summary>
    /// <remarks>WCAG 2.2, 1.4.11: https://www.w3.org/WAI/WCAG22/Understanding/non-text-contrast.html</remarks>
    private const double MinContrast = 3;

    private static readonly PixelSize Size = new(256, 208);

    [Test]
    [Arguments("Light")]
    [Arguments("Dark")]
    public async Task GeometryView_DefaultColors_HaveEnoughContrast(string variantName)
    {
        // Arrange
        var view = new GeometryView();

        // Act
        using var colors = Show(view, variantName);

        // Assert
        var sides = GetSides(view.SurfaceColor!.Value);
        Color[] lines = [view.EdgeColor!.Value, view.MeshColor!.Value, view.CurveColor!.Value];
        var contrasts = lines.SelectMany(color => sides.Append(colors.Page).Select(neighbor => GetContrast(color, neighbor)));
        await Assert.That(contrasts).All(static contrast => contrast > MinContrast);
    }

    /// <summary>
    ///     An arrow lies on a line and extends beside it: it has enough contrast to the line or to the background.
    /// </summary>
    /// <remarks>
    ///     The orange has this contrast to the line in the light theme and to the background in the dark theme.
    ///     The contrast to the surface is lower: 2.07:1 in the light theme and 2.27:1 in the dark theme.
    /// </remarks>
    [Test]
    [Arguments("Light")]
    [Arguments("Dark")]
    public async Task Arrow_DefaultColors_HasEnoughContrastToLineOrBackground(string variantName)
    {
        // Arrange
        var geometry = new GeometryView();
        var outline = new OutlineView();

        // Act
        using var colors = Show(new Panel { Children = { geometry, outline } }, variantName);

        // Assert
        (Color Arrow, Color Line)[] pairs =
        [
            (geometry.AxisColor!.Value, geometry.EdgeColor!.Value),
            (geometry.NormalColor!.Value, geometry.MeshColor!.Value),
            (geometry.DirectionColor!.Value, geometry.CurveColor!.Value),
            (GetColor(outline.DirectionBrush), GetColor(outline.LineBrush))
        ];
        await Assert.That(pairs.Select(pair => Math.Max(GetContrast(pair.Arrow, pair.Line), GetContrast(pair.Arrow, colors.Page)))).All(static contrast => contrast > MinContrast);
    }

    [Test]
    [Arguments("Light")]
    [Arguments("Dark")]
    public async Task GeometryView_DefaultColors_HaveDistinctSides(string variantName)
    {
        // Arrange
        var view = new GeometryView();

        // Act
        using var colors = Show(view, variantName);

        // Assert
        var sides = GetSides(view.SurfaceColor!.Value);
        await Assert.That(sides.Zip(sides.Skip(1), ThemeColors.ContrastRatio)).All(static contrast => contrast > 1.24);
    }

    [Test]
    [Arguments("Light")]
    [Arguments("Dark")]
    public async Task GeometryView_AxesOfPoint_AreRedGreenAndBlue(string variantName)
    {
        // Arrange
        var view = new GeometryView();

        // Act
        using var colors = Show(view, variantName);

        // Assert
        Color[] axes = [view.XAxisColor!.Value, view.YAxisColor!.Value, view.ZAxisColor!.Value];
        using (Assert.Multiple())
        {
            await Assert.That(axes.Select(GetStrongestChannel)).IsEquivalentTo(["Red", "Green", "Blue"], CollectionOrdering.Matching);
            await Assert.That(axes.Select(axis => GetContrast(axis, colors.Page))).All(static contrast => contrast > MinContrast);
        }
    }

    [Test]
    [Arguments("Light")]
    [Arguments("Dark")]
    public async Task PointViewAndDirectionView_DefaultColors_HaveEnoughContrast(string variantName)
    {
        // Arrange
        var point = new PointView();
        var direction = new DirectionView();

        // Act
        using var colors = Show(new Panel { Children = { point, direction } }, variantName);

        // Assert
        await Assert.That(new[] { point.PointBrush, direction.DirectionBrush }.Select(brush => GetContrast(GetColor(brush), colors.Page))).All(static contrast => contrast > MinContrast);
    }

    [Test]
    [Arguments("Light")]
    [Arguments("Dark")]
    public async Task OutlineView_DefaultColors_HaveEnoughContrast(string variantName)
    {
        // Arrange
        var view = new OutlineView();

        // Act
        using var colors = Show(view, variantName);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(GetContrast(GetColor(view.LineBrush), colors.Page)).IsGreaterThan(MinContrast);
            await Assert.That(GetContrast(GetColor(view.LineBrush), GetColor(view.SurfaceBrush))).IsGreaterThan(MinContrast);
        }
    }

    [Test]
    [Arguments("Light")]
    [Arguments("Dark")]
    public async Task SheetView_DefaultColors_HaveEnoughContrast(string variantName)
    {
        // Arrange
        var view = new SheetView();

        // Act
        using var colors = Show(view, variantName);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(GetContrast(GetColor(view.ViewportBorderBrush), colors.Page)).IsGreaterThan(MinContrast);
            await Assert.That(GetContrast(GetColor(view.ViewportBorderBrush), GetColor(view.ViewportBrush))).IsGreaterThan(MinContrast);
        }
    }

    [Test]
    [MatrixDataSource]
    public async Task Render_AnotherAccentColor_DrawsTheSamePicture([Matrix("Light", "Dark")] string variantName, [MatrixMethod<PictureColorsTests>(nameof(GetPictureNames))] string pictureName)
    {
        // Arrange
        var (accent, pixels) = Draw();

        // Act
        ThemeLookup.FindTheme(Application.Current!).Palettes[FindVariant(variantName)] = new ColorPaletteResources { Accent = Color.Parse("#E81123") };
        var (redAccent, pixelsWithRedAccent) = Draw();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(redAccent).IsNotEqualTo(accent);
            await Assert.That(pixels.Distinct().Count()).IsGreaterThan(1).Because("the picture isn't empty");
            await Assert.That(pixelsWithRedAccent.SequenceEqual(pixels)).IsTrue();
        }

        (Color Accent, Color[] Pixels) Draw()
        {
            var picture = CreatePicture(pictureName);
            using var colors = Show(picture, variantName);

            return (colors.Resolve("AccentFillColorDefaultBrush").Color, picture.ReadPixels(Size));
        }
    }

    [Test]
    public async Task GeometryView_ThemeChanges_ShowsNewColors()
    {
        // Arrange
        var view = new GeometryView();
        using var colors = Show(view, "Light");
        var lightColor = view.SurfaceColor;

        // Act
        TopLevel.GetTopLevel(view)!.RequestedThemeVariant = ThemeVariant.Dark;
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(lightColor).IsEqualTo(Color.Parse("#A6D8FF"));
            await Assert.That(view.SurfaceColor).IsEqualTo(Color.Parse("#005A9E"));
        }
    }

    [Test]
    public async Task Show_ResourcesOfApplication_ReplaceTheDefaultColors()
    {
        // Arrange
        var resources = Application.Current!.Resources;
        foreach (var key in new[] { "GeometryViewSurfaceColor", "GeometryViewLineColor", "GeometryViewArrowColor", "GeometryViewXAxisColor", "GeometryViewYAxisColor", "GeometryViewZAxisColor" })
        {
            resources[key] = Colors.Green;
        }

        foreach (var key in new[] { "PointViewPointBrush", "DirectionViewDirectionBrush" })
        {
            resources[key] = Brushes.Green;
        }

        var geometry = new GeometryView();
        var point = new PointView();
        var direction = new DirectionView();
        var outline = new OutlineView();
        var sheet = new SheetView();

        // Act
        using var colors = Show(new Panel { Children = { geometry, point, direction, outline, sheet } }, "Light");

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(new[] { geometry.SurfaceColor, geometry.EdgeColor, geometry.MeshColor, geometry.CurveColor, geometry.NormalColor, geometry.AxisColor, geometry.DirectionColor, geometry.XAxisColor, geometry.YAxisColor, geometry.ZAxisColor }).All(static color => color == Colors.Green);
            await Assert.That(new[] { point.PointBrush, direction.DirectionBrush, outline.LineBrush, outline.SurfaceBrush, outline.DirectionBrush, sheet.ViewportBorderBrush, sheet.ViewportBrush }.Select(GetColor)).All(static color => color == Colors.Green);
        }
    }

    public static IEnumerable<string> GetPictureNames()
    {
        return ["Box", "Curve", "Point", nameof(PointView), nameof(DirectionView), nameof(OutlineView), nameof(SheetView)];
    }

    private static string GetStrongestChannel(Color color)
    {
        return new[] { ("Red", color.R), ("Green", color.G), ("Blue", color.B) }.MaxBy(static channel => channel.Item2).Item1;
    }

    private static Control CreatePicture(string name)
    {
        return name switch
        {
            "Box" => new GeometryView { Geometry = new BoxGeometry3D(new Vector3D(0, 0, 0), new Vector3D(4000, 3000, 2000)) },
            "Curve" => new GeometryView { Geometry = new CurveGeometry3D([[new Vector3D(0, 0, 0), new Vector3D(4000, 0, 0), new Vector3D(4000, 3000, 0)]]) },
            "Point" => new GeometryView { Geometry = new PointGeometry3D() },
            nameof(PointView) => new PointView { Point = new Vector3D(12450, 7200, 3600), XText = "12450 mm", YText = "7200 mm", ZText = "3600 mm" },
            nameof(DirectionView) => new DirectionView { Direction = new Vector3D(0.6, 0, 0.8) },
            nameof(OutlineView) => new OutlineView { Loops = [new OutlineLoop([[new(0, 0, 0), new(4, 0, 0)], [new(4, 0, 0), new(4, 4, 0)], [new(4, 4, 0), new(0, 4, 0)], [new(0, 4, 0), new(0, 0, 0)]])] },
            nameof(SheetView) => new SheetView { SheetSize = new Size(800, 600), Viewports = [new Rect(200, 150, 400, 300)] },
            _ => throw new ArgumentOutOfRangeException(nameof(name), name, message: null)
        };
    }

    private static ThemeColors Show(Control picture, string variantName)
    {
        PictureExtensions.IncludePictureStyles();
        var colors = ThemeColors.Open(FindVariant(variantName));
        colors.Show(picture);

        return colors;
    }

    private static ThemeVariant FindVariant(string name)
    {
        return name == "Dark" ? ThemeVariant.Dark : ThemeVariant.Light;
    }

    // The top, the left side, and the right side of a box
    private static Color[] GetSides(Color surface)
    {
        return [surface, SurfaceLight.Shade(surface, (1 + SurfaceLight.DarkestTone) / 2), SurfaceLight.Shade(surface, SurfaceLight.DarkestTone)];
    }

    private static Color GetColor(IBrush? brush)
    {
        return ((ISolidColorBrush)brush!).Color;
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
