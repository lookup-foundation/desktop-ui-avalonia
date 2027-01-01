using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Media;
using LookupFoundation.UI.Avalonia.Inspection;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Inspection;

[TestExecutor<HeadlessTestExecutor>]
internal sealed class GeometryViewTests
{
    private const int Width = 256;
    private const int Height = 192;

    /// <summary>
    ///     The largest difference of two neighboring pixels in the middle of a white cylinder.
    /// </summary>
    /// <remarks>The shade of an exact cylinder with a radius of 34 pixels changes there by less than 1.4 levels for each pixel, and the rounding adds up to one level.</remarks>
    private const int ContinuousStep = 2;

    [Test]
    [MethodDataSource(nameof(GetParts))]
    public async Task Render_Part_HasItsColorWhileVisible(Geometry3D geometry, AvaloniaProperty<Color?> property)
    {
        // Act
        var visibleCount = CountRedPixels(CreateView(geometry, property, Colors.Red));
        var hiddenCount = CountRedPixels(CreateView(geometry, property, color: null));

        // Assert
        await Assert.That(visibleCount).IsGreaterThan(0);
        await Assert.That(hiddenCount).IsEqualTo(0);
    }

    [Test]
    public async Task Render_OpacityOfZero_ShowsOnlyLines()
    {
        // Arrange
        var view = CreateView(GeometrySamples.Box, GeometryView.SurfaceColorProperty, Colors.Red);
        view.SurfaceOpacity = 0;

        // Act
        var pixels = view.ReadPixels(new PixelSize(Width, Height));

        // Assert
        await Assert.That(pixels).DoesNotContain(Colors.Red);
        await Assert.That(pixels).Contains(Colors.Black);
    }

    [Test]
    [MethodDataSource(nameof(GetGeometriesWithHiddenEdges))]
    public async Task Render_OpaqueSurface_CoversHiddenEdges(Geometry3D geometry)
    {
        // Arrange
        var opaqueView = CreateView(geometry, GeometryView.EdgeColorProperty, Colors.Red);
        var transparentView = CreateView(geometry, GeometryView.EdgeColorProperty, Colors.Red);
        transparentView.SurfaceOpacity = 0;

        // Act
        var opaqueCount = CountRedPixels(opaqueView);
        var transparentCount = CountRedPixels(transparentView);

        // Assert
        await Assert.That(opaqueCount).IsLessThan(transparentCount);
    }

    [Test]
    public async Task Render_CurvedSurface_HasOutlineOnBothSides()
    {
        // Arrange
        const int row = Height / 2;
        const int outlineThickness = 2;
        var view = CreateView(GeometrySamples.Cylinder, GeometryView.EdgeColorProperty, Colors.Red);

        // Act
        var pixels = view.ReadPixels(new PixelSize(Width, Height))[FindPixel(0, row)..FindPixel(0, row + 1)];

        // Assert
        var firstColumn = Array.FindIndex(pixels, static pixel => pixel.A > 0);
        var lastColumn = Array.FindLastIndex(pixels, static pixel => pixel.A > 0);

        using (Assert.Multiple())
        {
            await Assert.That(pixels[firstColumn..(firstColumn + outlineThickness)]).Contains(Colors.Red);
            await Assert.That(pixels[(lastColumn - outlineThickness + 1)..(lastColumn + 1)]).Contains(Colors.Red);
            await Assert.That(pixels.Count(static pixel => pixel == Colors.Red)).IsLessThanOrEqualTo(2 * outlineThickness);
        }
    }

    [Test]
    public async Task Render_CurvedSurfaceBehindOtherSurface_HasNoOutline()
    {
        // Arrange
        var center = new Vector3D(1, -1, 1) * 5000;
        var (right, up) = (new Vector3D(1, 1, 0) * 2000, new Vector3D(-1, 1, 2) * 2000);
        var count = GeometrySamples.Cylinder.Positions.Count;
        var geometry = new SolidGeometry3D(
            [.. GeometrySamples.Cylinder.Positions, center - right - up, center + right - up, center + right + up, center - right + up],
            [.. GeometrySamples.Cylinder.TriangleIndices, count, count + 1, count + 2, count, count + 2, count + 3],
            []);

        var view = CreateView(geometry, GeometryView.EdgeColorProperty, Colors.Red);
        view.SurfaceOpacity = 0;

        // Act
        var hiddenCount = view.ReadPixels(new PixelSize(Width, Height)).Count(static pixel => pixel.A > 0);
        view.Geometry = geometry with { TriangleIndices = GeometrySamples.Cylinder.TriangleIndices };
        var visibleCount = view.ReadPixels(new PixelSize(Width, Height)).Count(static pixel => pixel.A > 0);

        // Assert
        await Assert.That(hiddenCount).IsEqualTo(0);
        await Assert.That(visibleCount).IsGreaterThan(0);
    }

    [Test]
    [Arguments(12)]
    [Arguments(24)]
    [Arguments(48)]
    public async Task Render_CurvedSurface_ChangesShadeContinuously(int sideCount)
    {
        // Act
        var levels = ReadLevels(GeometrySamples.CreateCylinder(sideCount));

        // Assert
        await Assert.That(GetLargestStep(levels)).IsLessThanOrEqualTo(ContinuousStep);
    }

    [Test]
    public async Task Render_EdgeOnCurvedSurface_SeparatesShades()
    {
        // Arrange
        const int sideCount = 24;
        const int nearestSide = 21;
        var cylinder = GeometrySamples.CreateCylinder(sideCount);
        var cylinderWithEdge = cylinder with { Edges = [.. cylinder.Edges, [cylinder.Positions[nearestSide], cylinder.Positions[nearestSide + sideCount]]] };

        // Act
        var levels = ReadLevels(cylinderWithEdge);

        // Assert
        await Assert.That(GetLargestStep(levels)).IsGreaterThan(ContinuousStep);
    }

    [Test]
    public async Task Render_FlatFaces_HaveOneShadeEach()
    {
        // Act
        var levels = ReadLevels(GeometrySamples.Step with { Edges = [] });

        // Assert
        // The row contains the shades of three directions and two folds with one mixed pixel each
        await Assert.That(levels.Distinct().Count()).IsLessThanOrEqualTo(5);
        await Assert.That(GetLargestStep(levels)).IsGreaterThan(ContinuousStep);
    }

    [Test]
    public async Task Render_CurvedMesh_HasOneShadeForEachTriangle()
    {
        // Arrange
        var cylinder = GeometrySamples.CreateCylinder(sideCount: 12);

        // Act
        var levels = ReadLevels(new MeshGeometry3D(cylinder.Positions, cylinder.TriangleIndices));

        // Assert
        await Assert.That(GetLargestStep(levels)).IsGreaterThan(ContinuousStep);
    }

    [Test]
    public async Task Render_HiddenSurfaceOfMesh_ShowsOnlyItsLines()
    {
        // Arrange
        var view = new GeometryView { Geometry = GeometrySamples.Rectangle, MeshColor = Colors.Red };
        var center = FindPixel(Width / 2, Height * 3 / 8);

        // Act
        var hidden = view.ReadPixels(new PixelSize(Width, Height));
        view.SurfaceColor = Colors.Blue;
        var visible = view.ReadPixels(new PixelSize(Width, Height));

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(hidden).Contains(Colors.Red);
            await Assert.That(hidden[center].A).IsEqualTo((byte)0);
            await Assert.That(visible[center]).IsEqualTo(Colors.Blue);
        }
    }

    [Test]
    public async Task Render_HiddenAxis_HidesItsPlane()
    {
        // Arrange
        var axes = new GeometryView { Geometry = GeometrySamples.Point, XAxisColor = Colors.Red, ArePlanesVisible = false };
        var axesWithPlane = new GeometryView { Geometry = GeometrySamples.Point, XAxisColor = Colors.Red };
        var hidden = new GeometryView { Geometry = GeometrySamples.Point };

        // Act
        var axesCount = CountPixels(axes);
        var axesWithPlaneCount = CountPixels(axesWithPlane);
        var hiddenCount = CountPixels(hidden);

        // Assert
        await Assert.That(axesCount).IsGreaterThan(0);
        await Assert.That(axesWithPlaneCount).IsGreaterThan(axesCount);
        await Assert.That(hiddenCount).IsEqualTo(0);

        static int CountPixels(GeometryView view)
        {
            return view.ReadPixels(new PixelSize(Width, Height)).Count(static pixel => pixel.A > 0);
        }
    }

    [Test]
    public async Task Render_SideOfTriangleInsideMesh_IsPalerThanEdge()
    {
        // Arrange
        var view = CreateView(GeometrySamples.Rectangle, GeometryView.MeshColorProperty, Colors.Red);
        view.NormalColor = null;

        // Act
        var pixels = view.ReadPixels(new PixelSize(Width, Height));
        var center = pixels.Index().Where(static pixel => IsInCenter(pixel.Index % Width, pixel.Index / Width)).Select(static pixel => pixel.Item).ToArray();

        // Assert
        await Assert.That(pixels).Contains(Colors.Red);
        await Assert.That(center).DoesNotContain(Colors.Red);
        await Assert.That(center.Distinct().Count()).IsGreaterThan(1);

        // The diagonal of the rectangle goes through the center of the picture
        static bool IsInCenter(int column, int row)
        {
            return Math.Abs(column - Width / 2) < 10 && Math.Abs(row - Height / 2) < 10;
        }
    }

    [Test]
    [Arguments(1)]
    [Arguments(1.25)]
    [Arguments(1.5)]
    [Arguments(2)]
    public async Task Render_ScaledScreen_DrawsSurfaceBetweenEdges(double renderScaling)
    {
        // Arrange
        var window = new Window
        {
            Width = Width,
            Height = Width,
            Content = new GeometryView
            {
                Geometry = GeometrySamples.Step,
                SurfaceColor = Colors.Red,
                EdgeColor = Colors.Blue
            }
        };

        // Act
        window.Show();
        window.SetRenderScaling(renderScaling);
        using var frame = window.CaptureRenderedFrame()!;
        window.Close();

        // Assert
        var pixels = frame.ReadPixels();
        var surface = FindBounds(static color => color is { R: > 100, G: 0, B: 0 });
        var edges = FindBounds(static color => color == Colors.Blue);

        // The outline has a width of 2 units, and its smooth border covers one more
        var tolerance = (int)Math.Ceiling(3 * renderScaling);

        using (Assert.Multiple())
        {
            await Assert.That(frame.PixelSize.Width).IsEqualTo((int)(Width * renderScaling));
            await Assert.That(surface.Left).IsEqualTo(edges.Left).Within(tolerance);
            await Assert.That(surface.Top).IsEqualTo(edges.Top).Within(tolerance);
            await Assert.That(surface.Right).IsEqualTo(edges.Right).Within(tolerance);
            await Assert.That(surface.Bottom).IsEqualTo(edges.Bottom).Within(tolerance);
        }

        (int Left, int Top, int Right, int Bottom) FindBounds(Func<Color, bool> isMatch)
        {
            var matchingPixels = pixels.Index().Where(pixel => isMatch(pixel.Item)).Select(pixel => (Column: pixel.Index % frame.PixelSize.Width, Row: pixel.Index / frame.PixelSize.Width)).ToArray();

            return (matchingPixels.Min(static pixel => pixel.Column), matchingPixels.Min(static pixel => pixel.Row), matchingPixels.Max(static pixel => pixel.Column), matchingPixels.Max(static pixel => pixel.Row));
        }
    }

    [Test]
    [MethodDataSource(nameof(GetCurves))]
    public async Task Render_TubeWithoutDiameter_HasCompletePixelsOnBothSidesOfCurve(CurveGeometry3D curve)
    {
        // Arrange
        var view = CreateView(curve, GeometryView.SurfaceColorProperty, Colors.Red);
        view.DirectionColor = null;

        // Act
        var pixels = view.ReadPixels(new PixelSize(Width, Height));
        var columns = pixels.Index().GroupBy(static pixel => pixel.Index % Width, static pixel => pixel.Item).Where(static column => column.Any(static pixel => pixel.A > 0)).ToArray();
        var completeColumns = columns.Where(static column => column.Count(static pixel => pixel == Colors.Red) >= 2).ToArray();

        // Assert
        // The ends and the corners of the curve have less than two complete pixels in at most 5 % of the columns
        await Assert.That(completeColumns.Length).IsGreaterThan(columns.Length * 9 / 10);
    }

    [Test]
    [Arguments(1)]
    [Arguments(1000)]
    public async Task Render_TubeWithoutDiameter_HasSameThicknessInEachScale(double factor)
    {
        // Arrange
        var curve = GeometrySamples.Loop with { Diameter = null };
        var scaledCurve = curve with { Lines = curve.Lines.Select(line => line.Select(point => point * factor).ToArray()).ToArray() };
        var view = CreateView(scaledCurve, GeometryView.SurfaceColorProperty, Colors.Red);

        // Act
        var pixels = view.ReadPixels(new PixelSize(Width, Height));

        // Assert
        await Assert.That(pixels.SequenceEqual(CreateView(curve, GeometryView.SurfaceColorProperty, Colors.Red).ReadPixels(new PixelSize(Width, Height)))).IsTrue();
        await Assert.That(pixels).Contains(Colors.Red);
    }

    [Test]
    [MethodDataSource(nameof(GetCurves))]
    public async Task Render_ChainOfCurves_HasTubeOfOneCurve(CurveGeometry3D curve)
    {
        // Arrange
        var thickCurve = curve with { Diameter = 150 };
        var chain = thickCurve with { Lines = [.. curve.Lines.SelectMany(static line => line.Zip(line.Skip(1), static (start, end) => new[] { start, end }))] };
        var view = CreateView(chain, GeometryView.DirectionColorProperty, color: null);
        view.CurveColor = null;

        // Act
        var chainPixels = view.ReadPixels(new PixelSize(Width, Height));
        view.Geometry = thickCurve;
        var curvePixels = view.ReadPixels(new PixelSize(Width, Height));

        // Assert
        await Assert.That(chain.Lines.Count).IsGreaterThan(1);
        await Assert.That(chainPixels).Contains(Colors.White);
        await Assert.That(chainPixels.SequenceEqual(curvePixels)).IsTrue();
    }

    [Test]
    [MethodDataSource(nameof(GetSizes))]
    public async Task Render_ChangedSize_ChangesPictureOnlyInFrame(Geometry3D smallGeometry, Geometry3D largeGeometry)
    {
        // Arrange
        var view = CreateView(smallGeometry, GeometryView.EdgeColorProperty, Colors.Red);
        view.Frame = largeGeometry;
        var size = new PixelSize(Width, Height);

        // Act
        var small = view.ReadPixels(size);
        view.Geometry = largeGeometry;
        var large = view.ReadPixels(size);
        view.Frame = null;
        var largeWithoutFrame = view.ReadPixels(size);

        // Assert
        await Assert.That(small.SequenceEqual(large)).IsFalse();
        await Assert.That(largeWithoutFrame.SequenceEqual(large)).IsTrue();
    }

    [Test]
    [MethodDataSource(nameof(GetSizes))]
    public async Task Render_LargestSize_HasSpaceToBorder(Geometry3D smallGeometry, Geometry3D largeGeometry)
    {
        // Arrange
        const int space = 8;
        var view = CreateView(largeGeometry, GeometryView.EdgeColorProperty, Colors.Red);
        view.Frame = largeGeometry;

        // Act
        var pixels = view.ReadPixels(new PixelSize(Width, Height));

        // Assert
        var borderPixels = pixels.Index().Where(static pixel => pixel.Index % Width is var column && pixel.Index / Width is var row && (column < space || column >= Width - space || row < space || row >= Height - space));

        await Assert.That(borderPixels.Select(static pixel => pixel.Item)).All(static color => color.A == 0);
    }

    [Test]
    [Timeout(10_000)]
    public async Task Render_GeometryFarLargerThanFrame_FinishesDrawing(CancellationToken cancellationToken)
    {
        // Arrange
        var frame = new BoxGeometry3D { Minimum = default, Maximum = new Vector3D(1, 1, 1) };
        var view = CreateView(new BoxGeometry3D { Minimum = new Vector3D(-1e12, -1e12, -1e12), Maximum = new Vector3D(1e12, 1e12, 1e12) }, GeometryView.SurfaceColorProperty, Colors.Red);
        view.Frame = frame;

        // Act
        var pixels = view.ReadPixels(new PixelSize(Width, Height));

        // Assert
        await Assert.That(pixels).Contains(Colors.Red);
    }

    public static IEnumerable<Func<(Geometry3D Geometry, AvaloniaProperty<Color?> Property)>> GetParts()
    {
        yield return static () => (GeometrySamples.Box, GeometryView.SurfaceColorProperty);
        yield return static () => (GeometrySamples.Box, GeometryView.EdgeColorProperty);
        yield return static () => (GeometrySamples.Box, GeometryView.AxisColorProperty);
        yield return static () => (GeometrySamples.Rectangle, GeometryView.SurfaceColorProperty);
        yield return static () => (GeometrySamples.Rectangle, GeometryView.MeshColorProperty);
        yield return static () => (GeometrySamples.Rectangle, GeometryView.NormalColorProperty);
        yield return static () => (GeometrySamples.Step, GeometryView.SurfaceColorProperty);
        yield return static () => (GeometrySamples.Step, GeometryView.EdgeColorProperty);
        yield return static () => (GeometrySamples.Curve, GeometryView.SurfaceColorProperty);
        yield return static () => (GeometrySamples.Curve, GeometryView.CurveColorProperty);
        yield return static () => (GeometrySamples.Curve, GeometryView.DirectionColorProperty);
        yield return static () => (GeometrySamples.Point, GeometryView.XAxisColorProperty);
        yield return static () => (GeometrySamples.Point, GeometryView.YAxisColorProperty);
        yield return static () => (GeometrySamples.Point, GeometryView.ZAxisColorProperty);
    }

    public static IEnumerable<Func<Geometry3D>> GetGeometriesWithHiddenEdges()
    {
        yield return static () => GeometrySamples.Box;
        yield return static () => GeometrySamples.Step;
    }

    public static IEnumerable<Func<CurveGeometry3D>> GetCurves()
    {
        yield return static () => GeometrySamples.Curve with { Diameter = null };
        yield return static () => GeometrySamples.Loop with { Diameter = null };
    }

    public static IEnumerable<Func<(Geometry3D SmallGeometry, Geometry3D LargeGeometry)>> GetSizes()
    {
        yield return static () => (GeometrySamples.Rectangle, GeometrySamples.Rectangle with { Extrusion = 600 });
        yield return static () => (GeometrySamples.Step, GeometrySamples.Step with { Scale = 4 });
        yield return static () => (GeometrySamples.Curve, GeometrySamples.Curve with { Diameter = 150 });
        yield return static () => (GeometrySamples.Point, new PointGeometry3D { AxisLength = 600 });
    }

    private static int FindPixel(int column, int row)
    {
        return row * Width + column;
    }

    /// <summary>
    ///     Draws a white surface without lines and reads the brightness in the middle of the picture.
    /// </summary>
    /// <param name="geometry">The geometry.</param>
    /// <returns>The levels from 0 to 255 for the middle half of the pixels that the surface covers in the row.</returns>
    private static int[] ReadLevels(Geometry3D geometry)
    {
        var pixels = new GeometryView { Geometry = geometry, SurfaceColor = Colors.White }.ReadPixels(new PixelSize(Width, Height))[FindPixel(0, Height / 2)..FindPixel(0, Height / 2 + 1)];
        var levels = pixels.Where(static pixel => pixel.A == byte.MaxValue).Select(static pixel => (int)pixel.R).ToArray();

        return levels[(levels.Length / 4)..(levels.Length * 3 / 4)];
    }

    private static int GetLargestStep(int[] levels)
    {
        return levels.Zip(levels.Skip(1), static (level, nextLevel) => Math.Abs(nextLevel - level)).Max();
    }

    private static int CountRedPixels(GeometryView view)
    {
        return view.ReadPixels(new PixelSize(Width, Height)).Count(static pixel => pixel == Colors.Red);
    }

    private static GeometryView CreateView(Geometry3D geometry, AvaloniaProperty<Color?> property, Color? color)
    {
        var view = new GeometryView
        {
            Geometry = geometry,
            SurfaceColor = Colors.White,
            EdgeColor = Colors.Black,
            MeshColor = Colors.Black,
            NormalColor = Colors.Black,
            AxisColor = Colors.Black,
            CurveColor = Colors.Black,
            DirectionColor = Colors.Black,
            XAxisColor = Colors.Black,
            YAxisColor = Colors.Black,
            ZAxisColor = Colors.Black
        };

        view.SetValue(property, color);

        return view;
    }
}
