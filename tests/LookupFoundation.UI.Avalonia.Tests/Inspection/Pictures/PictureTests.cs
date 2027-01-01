using Avalonia;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Avalonia.Styling;
using Avalonia.Threading;
using LookupFoundation.UI.Avalonia.Inspection;
using LookupFoundation.UI.Avalonia.Tests.Theme;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Inspection;

/// <summary>
///     Tests the behavior that every picture has.
/// </summary>
[TestExecutor<HeadlessTestExecutor>]
internal sealed class PictureTests
{
    private static readonly PixelSize Size = new(256, 160);

    [Test]
    [MethodDataSource(nameof(GetEmptyPictures))]
    public async Task Render_NoData_DrawsNothing(Func<Control> createPicture)
    {
        // Act
        var pixels = createPicture().ReadPixels(Size);

        // Assert
        await Assert.That(pixels).All(static pixel => pixel.A == 0);
    }

    [Test]
    [MethodDataSource(nameof(GetPictures))]
    public async Task Render_SmallestSizes_ThrowsNothing(Func<Control> createPicture)
    {
        int[] lengths = [0, 1, 10, 40];

        foreach (var (width, height) in lengths.SelectMany(width => lengths.Select(height => (width, height))))
        {
            // Arrange
            var picture = createPicture();
            picture.Width = width;
            picture.Height = height;

            // Act
            using var window = ControlWindow.Show(picture);
            var frame = window.Capture();

            // Assert
            await Assert.That(frame.Pixels).IsNotEmpty();
        }
    }

    [Test]
    [MethodDataSource(nameof(GetExtremePictures))]
    [Timeout(10_000)]
    public async Task Render_ExtremeNumbers_ThrowsNothing(Func<Control> createPicture, CancellationToken cancellationToken)
    {
        // Act
        var pixels = createPicture().ReadPixels(Size);

        // Assert
        await Assert.That(pixels).Count().IsEqualTo(Size.Width * Size.Height);
    }

    [Test]
    [Arguments("Light")]
    [Arguments("Dark")]
    public async Task Show_IncludedStyles_HasBrushesOfTheme(string variantName)
    {
        // Arrange
        PictureExtensions.IncludePictureStyles();
        var variant = ThemeVariant.Parse(variantName);
        var direction = new DirectionView();
        var sheet = new SheetView();
        var layers = new MaterialLayersView();
        using var window = ControlWindow.Show(new StackPanel { Children = { direction, sheet, layers } });

        // Act
        window.Window.RequestedThemeVariant = variant;
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(ThemeColors.GetColor(direction.DirectionBrush)).IsEqualTo(FindColor("DirectionViewDirectionBrush"));
            await Assert.That(ThemeColors.GetColor(direction.LabelBrush)).IsEqualTo(FindColor("TextFillColorSecondaryBrush"));
            await Assert.That(ThemeColors.GetColor(sheet.LineBrush)).IsEqualTo(FindColor("TextFillColorPrimaryBrush"));
            await Assert.That(ThemeColors.GetColor(layers.LineBrush)).IsEqualTo(FindColor("TextFillColorPrimaryBrush"));
        }

        Color FindColor(string key)
        {
            return ThemeColors.GetColor(window.Window.FindResource(variant, key) as IBrush);
        }
    }

    [Test]
    public async Task Show_StyleOfApplication_ReplacesColorsOfTheme()
    {
        // Arrange
        PictureExtensions.IncludePictureStyles();
        var brush = new ImmutableSolidColorBrush(Colors.Green);
        Application.Current!.Styles.Add(new Style(static selector => selector.OfType<DirectionView>()) { Setters = { new Setter(DirectionView.DirectionBrushProperty, brush) } });
        Application.Current.Styles.Add(new Style(static selector => selector.OfType<GeometryView>()) { Setters = { new Setter(GeometryView.EdgeColorProperty, Colors.Green) } });
        var direction = new DirectionView();
        var geometry = new GeometryView();

        // Act
        using var window = ControlWindow.Show(new StackPanel { Children = { direction, geometry } });

        // Assert
        await Assert.That(direction.DirectionBrush).IsEqualTo(brush);
        await Assert.That(geometry.EdgeColor).IsEqualTo(Colors.Green);
        await Assert.That(geometry.SurfaceColor).IsNotNull();
    }

    [Test]
    [MethodDataSource(nameof(GetNamedPictures))]
    public async Task AutomationPeer_Value_NamesThePictureAfterIt(Func<Control> createPicture, string expectedName)
    {
        // Act
        var peer = ControlAutomationPeer.CreatePeerForElement(createPicture());

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(peer.GetName()).IsEqualTo(expectedName);
            await Assert.That(peer.GetAutomationControlType()).IsEqualTo(AutomationControlType.Image);
        }
    }

    [Test]
    [MethodDataSource(nameof(GetPictures))]
    public async Task AutomationPeer_AutomationName_TakesPrecedenceOverTheValue(Func<Control> createPicture)
    {
        // Arrange
        var picture = createPicture();
        AutomationProperties.SetName(picture, "Base point");

        // Act
        var peer = ControlAutomationPeer.CreatePeerForElement(picture);

        // Assert
        await Assert.That(peer.GetName()).IsEqualTo("Base point");
        await Assert.That(peer.GetClassName()).IsEqualTo(picture.GetType().Name);
        await Assert.That(peer.GetAutomationControlType()).IsEqualTo(AutomationControlType.Image);
    }

    [Test]
    public async Task AutomationPeer_ValueChanges_ReportsTheOldAndTheNewName()
    {
        // Arrange
        var picture = new DirectionView { Direction = new Vector3D(0, 0, 1) };
        var peer = ControlAutomationPeer.CreatePeerForElement(picture);
        var changes = new List<string>();
        peer.PropertyChanged += (_, change) => changes.Add($"{change.OldValue} -> {change.NewValue}");

        // Act
        picture.Direction = new Vector3D(1, 0, 0);

        // Assert
        await Assert.That(changes).IsEquivalentTo(["X 0, Y 0, Z 1 -> X 1, Y 0, Z 0"]);
    }

    public static IEnumerable<Func<Func<Control>>> GetEmptyPictures()
    {
        yield return static () => static () => new DirectionView { DirectionBrush = Brushes.Red, LabelBrush = Brushes.Red };
        yield return static () => static () => new PointView { PointBrush = Brushes.Red, LabelBrush = Brushes.Red, XText = "1" };
        yield return static () => static () => new OutlineView { LineBrush = Brushes.Red, SurfaceBrush = Brushes.Red, DirectionBrush = Brushes.Red };
        yield return static () => static () => new OutlineView { LineBrush = Brushes.Red, SurfaceBrush = Brushes.Red, DirectionBrush = Brushes.Red, Loops = [] };
        yield return static () => static () => new OutlineView { LineBrush = Brushes.Red, SurfaceBrush = Brushes.Red, DirectionBrush = Brushes.Red, Loops = [new OutlineLoop([]), new OutlineLoop([[], [new Vector3D(0, 0, 0)]])] };
        yield return static () => static () => new SheetView { ViewportBorderBrush = Brushes.Red, ViewportBrush = Brushes.Red, LineBrush = Brushes.Red, Viewports = [new Rect(0, 0, 100, 100)] };
        yield return static () => static () => new MaterialLayersView { LabelBrush = Brushes.Red, LineBrush = Brushes.Red, TotalText = "1" };
        yield return static () => static () => new MaterialLayersView { LabelBrush = Brushes.Red, LineBrush = Brushes.Red, Layers = [] };
        yield return static () => static () => CreateGeometryView(geometry: null);
        yield return static () => static () => CreateGeometryView(new MeshGeometry3D([], []));
        yield return static () => static () => CreateGeometryView(new CurveGeometry3D([]));
    }

    public static IEnumerable<Func<Func<Control>>> GetPictures()
    {
        yield return static () => static () => new DirectionView { Direction = new Vector3D(0.6, 0, 0.8) };
        yield return static () => static () => new PointView { Point = new Vector3D(1, -2, 3) };
        yield return static () => static () => new OutlineView { Loops = [new OutlineLoop([[new Vector3D(0, 0, 0), new Vector3D(4, 0, 0)], [new Vector3D(4, 0, 0), new Vector3D(4, 3, 0)], [new Vector3D(4, 3, 0), new Vector3D(0, 0, 0)]])] };
        yield return static () => static () => new SheetView { SheetSize = new Size(841, 594), Viewports = [new Rect(0, 0, 100, 100)] };
        yield return static () => static () => new MaterialLayersView { Layers = [new MaterialLayer(Thickness: 13, Colors.Gainsboro), new MaterialLayer(Thickness: 90, Colors.Tan)] };
        yield return static () => static () => CreateGeometryView(GeometrySamples.Box);
        yield return static () => static () => CreateGeometryView(GeometrySamples.Rectangle);
        yield return static () => static () => CreateGeometryView(GeometrySamples.Step);
        yield return static () => static () => CreateGeometryView(GeometrySamples.Curve);
        yield return static () => static () => CreateGeometryView(GeometrySamples.Point);
    }

    public static IEnumerable<Func<Func<Control>>> GetExtremePictures()
    {
        foreach (var number in new[] { double.NaN, double.PositiveInfinity, double.NegativeInfinity, double.MaxValue, double.Epsilon, 0 })
        {
            yield return () => () => new DirectionView { Direction = new Vector3D(number, 1, 0), DirectionBrush = Brushes.Red, LabelBrush = Brushes.Blue };
            yield return () => () => new PointView { Point = new Vector3D(number, 1, 0), PointBrush = Brushes.Red, LabelBrush = Brushes.Blue };
            yield return () => () => new OutlineView { Loops = [new OutlineLoop([[new Vector3D(0, 0, 0), new Vector3D(number, 0, 0)], [new Vector3D(number, 0, 0), new Vector3D(1, 1, 0)], [new Vector3D(1, 1, 0), new Vector3D(0, 0, 0)]])], LineBrush = Brushes.Red, SurfaceBrush = Brushes.Red, DirectionBrush = Brushes.Blue };
            yield return () => () => new SheetView { SheetSize = new Size(100, 100), Viewports = [new Rect(number, 0, 10, 10)], ViewportBorderBrush = Brushes.Red, ViewportBrush = Brushes.Red, LineBrush = Brushes.Blue };
            yield return () => () => new MaterialLayersView { Layers = [new MaterialLayer(number, Colors.Red), new MaterialLayer(Thickness: 1, Colors.Blue)], LabelBrush = Brushes.Red, LineBrush = Brushes.Blue };
            yield return () => () => CreateGeometryView(new BoxGeometry3D { Minimum = default, Maximum = new Vector3D(number, 1, 1) });
            yield return () => () => CreateGeometryView(GeometrySamples.Rectangle with { Extrusion = number });
            yield return () => () => CreateGeometryView(GeometrySamples.Step with { Scale = number });
            yield return () => () => CreateGeometryView(GeometrySamples.Curve with { Diameter = number });
            yield return () => () => CreateGeometryView(new PointGeometry3D { AxisLength = number });
            yield return () => () => CreateGeometryView(GeometrySamples.Box, surfaceOpacity: number);
        }
    }

    public static IEnumerable<Func<(Func<Control> CreatePicture, string ExpectedName)>> GetNamedPictures()
    {
        yield return static () => (static () => new DirectionView { Direction = new Vector3D(0.6, 0, 0.8) }, "X 0.6, Y 0, Z 0.8");
        yield return static () => (static () => new DirectionView(), string.Empty);
        yield return static () => (static () => new PointView { Point = new Vector3D(12450, 7200, 3600), XText = "12450 mm", YText = "7200 mm" }, "X 12450 mm, Y 7200 mm, Z 3600");
        yield return static () => (static () => new MaterialLayersView { Layers = [new MaterialLayer(Thickness: 13, Colors.Gainsboro), new MaterialLayer(Thickness: 90, Colors.Tan)], StartText = "Exterior", EndText = "Interior", TotalText = "103 mm" }, "Exterior, 103 mm, Interior");
        yield return static () => (static () => new MaterialLayersView { Layers = [new MaterialLayer(Thickness: 13, Colors.Gainsboro), new MaterialLayer(Thickness: 90, Colors.Tan)] }, "103");
    }

    private static GeometryView CreateGeometryView(Geometry3D? geometry, double surfaceOpacity = 0.8)
    {
        return new GeometryView
        {
            Geometry = geometry,
            SurfaceOpacity = surfaceOpacity,
            SurfaceColor = Colors.Red,
            EdgeColor = Colors.Blue,
            MeshColor = Colors.Blue,
            NormalColor = Colors.Blue,
            AxisColor = Colors.Blue,
            CurveColor = Colors.Blue,
            DirectionColor = Colors.Blue,
            XAxisColor = Colors.Blue,
            YAxisColor = Colors.Blue,
            ZAxisColor = Colors.Blue,
            LineBrush = Brushes.Blue
        };
    }
}
