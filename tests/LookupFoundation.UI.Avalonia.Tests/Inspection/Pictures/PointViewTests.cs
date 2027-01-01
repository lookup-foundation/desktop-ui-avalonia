using System.Globalization;
using Avalonia;
using Avalonia.Controls.Documents;
using Avalonia.Media;
using LookupFoundation.UI.Avalonia.Inspection;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Inspection;

[TestExecutor<HeadlessTestExecutor>]
internal sealed class PointViewTests
{
    private const double MillimetersPerFoot = 304.8;
    private const double PointRadius = 4;
    private const double Tolerance = 0.001;

    /// <summary>
    ///     The smallest width of a picture for which the labels have their space.
    /// </summary>
    private const int NarrowWidth = 136;

    private const int DefaultWidth = 256;

    /// <summary>
    ///     A width of a picture for which the longest texts have their space beside the center.
    /// </summary>
    private const int WideWidth = 480;

    private const int Height = 160;

    private static readonly Vector3D PointWithAllDigits = new(-66.6160274779199, 95.1443569553806, -0.820209973753281);
    private static readonly double[] Coordinates = [-100, -9.6875, -0.1, 0, 0.1, 9.6875, 100];

    [Test]
    public async Task CreateLayout_AnyPoint_IsOnSideOfItsCoordinates()
    {
        foreach (var point in CreatePoints())
        {
            // Act
            var layout = CreateLayout(point, FormatMillimeters, DefaultWidth);

            // Assert
            var origin = layout.Axes.Origin;
            var height = layout.Foot.Y - layout.Position.Y;
            using (Assert.Multiple())
            {
                await Assert.That(GetSign(layout.FirstCoordinate.X - origin.X)).IsEqualTo(Math.Sign(point.X)).Because($"{point} has the first axis to the right");
                await Assert.That(GetSign(layout.SecondCoordinate.X - origin.X)).IsEqualTo(Math.Sign(point.Y)).Because($"{point} has the second axis to the right");
                await Assert.That(GetSign(height)).IsEqualTo(Math.Sign(point.Z)).Because($"{point} has the third axis to the top");
                await Assert.That(Point.Distance(layout.Foot - layout.FirstCoordinate, layout.SecondCoordinate - origin)).IsLessThan(Tolerance).Because($"{point} has parallel lines to its coordinates");
                await Assert.That(layout.Position.X).IsEqualTo(layout.Foot.X).Within(Tolerance);
            }
        }

        static int GetSign(double distance)
        {
            return Math.Abs(distance) < Tolerance ? 0 : Math.Sign(distance);
        }
    }

    [Test]
    public async Task CreateLayout_AnyPoint_HasVisibleCoordinatesInTheirOrder()
    {
        foreach (var point in CreatePoints())
        {
            // Act
            var layout = CreateLayout(point, FormatMillimeters, DefaultWidth);

            // Assert
            var origin = layout.Axes.Origin;
            (double Coordinate, double Length)[] coordinates =
            [
                (Math.Abs(point.X), Point.Distance(origin, layout.FirstCoordinate)),
                (Math.Abs(point.Y), Point.Distance(origin, layout.SecondCoordinate)),
                (Math.Abs(point.Z), Point.Distance(layout.Foot, layout.Position))
            ];
            using (Assert.Multiple())
            {
                await Assert.That(coordinates.Where(static coordinate => coordinate.Coordinate > 0)).All(static coordinate => coordinate.Length > 2 * PointRadius).Because($"each coordinate of {point} is visible beside the point");
                await Assert.That(coordinates.OrderBy(static coordinate => coordinate.Coordinate).Select(static coordinate => Math.Round(coordinate.Length, 3))).IsInOrder().Because($"{point} has one scale");
            }
        }
    }

    [Test]
    [Arguments(NarrowWidth)]
    [Arguments(DefaultWidth)]
    [Arguments(708)]
    public async Task CreateLayout_AnyPoint_HasLabelsBesideThePointAndEachOther(int width)
    {
        foreach (var (format, point) in new[] { FormatMillimeters, FormatFeet }.SelectMany(static format => CreatePoints().Select(point => (format, point))))
        {
            // Act
            var layout = CreateLayout(point, format, width);

            // Assert
            var labels = layout.Labels.Select(static label => label.Bounds).ToArray();
            var frame = new Rect(0, 0, width, Height);
            var place = new Rect(layout.Position - new Point(PointRadius, PointRadius), new Size(2 * PointRadius, 2 * PointRadius));
            using (Assert.Multiple())
            {
                await Assert.That(labels).Count().IsEqualTo(6);
                await Assert.That(labels).All(label => frame.Contains(label.TopLeft) && frame.Contains(label.BottomRight)).Because($"{point} has its labels inside {width}");
                await Assert.That(labels).All(label => !label.Intersects(place)).Because($"{point} is beside its labels at {width}");
                await Assert.That(labels.Index().All(label => labels.Skip(label.Index + 1).All(next => !next.Intersects(label.Item)))).IsTrue().Because($"{point} has separate labels at {width}");
                await Assert.That(frame.Contains(place.TopLeft) && frame.Contains(place.BottomRight)).IsTrue();
            }
        }
    }

    [Test]
    public async Task CreateLayout_WidePicture_HasOriginInCenter()
    {
        foreach (var (format, point) in new[] { FormatMillimeters, FormatFeet, FormatAllDigits }.SelectMany(static format => CreatePoints().Select(point => (format, point))))
        {
            // Act
            var axes = CreateLayout(point, format, WideWidth).Axes;

            // Assert
            await Assert.That(axes.Origin.X).IsEqualTo(WideWidth / 2d).Because($"{point} has no effect on the origin");
        }
    }

    [Test]
    [Arguments(NarrowWidth)]
    [Arguments(DefaultWidth)]
    public async Task CreateLayout_TextsBesideCenterDoNotFit_MovesOriginBySmallestDistance(int width)
    {
        foreach (var (format, point) in new[] { FormatMillimeters, FormatFeet }.SelectMany(static format => CreatePoints().Select(point => (format, point))))
        {
            // Act
            var layout = CreateLayout(point, format, width);

            // Assert
            var left = point.X < 0 || point.Y < 0 ? layout.Axes.Project(new Vector3D(-1, 0, 0)).X : layout.Axes.Origin.X;
            var right = layout.Labels.Max(static label => label.Bounds.Right);
            var distance = layout.Axes.Origin.X - width / 2d;
            using (Assert.Multiple())
            {
                await Assert.That(distance >= -Tolerance || right > width - AxonometricAxes.Padding - Tolerance).IsTrue().Because($"the texts of {point} require a move of {distance}");
                await Assert.That(distance <= Tolerance || left < AxonometricAxes.Padding + Tolerance).IsTrue().Because($"the negative side of {point} requires a move of {distance}");
            }
        }
    }

    [Test]
    [Arguments(12500, 7000, 3500)]
    [Arguments(-30000, -30000, -30000)]
    public async Task CreateLayout_NarrowerPicture_ShortensAxesBeforeOriginMoves(int x, int y, int z)
    {
        // Arrange
        var point = new Vector3D(x, y, z);
        var completeAxes = CreateLayout(point, FormatCoordinate, WideWidth).Axes;

        // Act
        var layouts = Enumerable.Range(NarrowWidth, WideWidth - NarrowWidth).Reverse().Select(width => (Width: width, CreateLayout(point, FormatCoordinate, width).Axes)).ToArray();

        // Assert
        var reducedLayouts = layouts.SkipWhile(layout => layout.Axes.Scale.Equals(completeAxes.Scale)).ToArray();
        using (Assert.Multiple())
        {
            await Assert.That(reducedLayouts).IsNotEmpty();
            await Assert.That(layouts.SkipLast(reducedLayouts.Length)).All(static layout => layout.Axes.Origin.X.Equals(layout.Width / 2d)).Because("complete axes have their origin in the center");
            await Assert.That(reducedLayouts.Zip(reducedLayouts.Skip(1))).All(static pair => pair.First.Axes.Scale > pair.Second.Axes.Scale).Because("each reduction of the width makes the picture smaller");
            await Assert.That(layouts.Zip(layouts.Skip(1))).All(static pair => pair.First.Axes.Scale - pair.Second.Axes.Scale < 1 && Math.Abs(pair.First.Axes.Origin.X - pair.Second.Axes.Origin.X) < 1).Because("the picture changes without a jump");
        }

        static string FormatCoordinate(double millimeters)
        {
            return string.Create(CultureInfo.InvariantCulture, $"{millimeters} mm");
        }
    }

    [Test]
    public async Task CreateLayout_NarrowPicture_HasCompleteValues()
    {
        // Arrange
        var point = new Vector3D(-100, -9.6875, 100);

        foreach (var format in new[] { FormatMillimeters, FormatFeet })
        {
            // Act
            var narrowWidths = CreateLayout(point, format, NarrowWidth).Labels.Select(static label => label.Text.Width);
            var completeWidths = CreateLayout(point, format, DefaultWidth).Labels.Select(static label => label.Text.Width);

            // Assert
            await Assert.That(narrowWidths).IsEquivalentTo(completeWidths);
        }
    }

    [Test]
    public async Task CreateLayout_AllDigits_HasCompleteValuesInDefaultPicture()
    {
        // Arrange
        var view = CreateView(PointWithAllDigits, FormatAllDigits);

        // Act
        var layout = view.CreateLayout(PointWithAllDigits, new Size(DefaultWidth, Height));
        var wideLayout = view.CreateLayout(PointWithAllDigits, new Size(2 * DefaultWidth, Height));

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(layout.Labels.Select(static label => label.Text.Width)).IsEquivalentTo(wideLayout.Labels.Select(static label => label.Text.Width));
            await Assert.That(layout.Labels).All(static label => label.Bounds.X >= 0 && label.Bounds.Right <= DefaultWidth);
        }
    }

    [Test]
    public async Task CreateLayout_AllDigitsInNarrowPicture_HasVisibleCoordinates()
    {
        // Act
        var layout = CreateLayout(PointWithAllDigits, FormatAllDigits, NarrowWidth);

        // Assert
        var origin = layout.Axes.Origin;
        using (Assert.Multiple())
        {
            await Assert.That(new[] { Point.Distance(origin, layout.FirstCoordinate), Point.Distance(origin, layout.SecondCoordinate), Point.Distance(layout.Foot, layout.Position) }).All(static length => length > PointRadius);
            await Assert.That(layout.Labels).All(static label => label.Bounds.X >= 0 && label.Bounds.Right <= NarrowWidth);
        }
    }

    [Test]
    [Arguments(0, 0)]
    [Arguments(1, 1)]
    [Arguments(40, 160)]
    public async Task CreateLayout_SmallPicture_HasFinitePlaces(int width, int height)
    {
        // Arrange
        var point = new Vector3D(10, -2, 0.1);

        // Act
        var layout = CreateView(point, FormatMillimeters).CreateLayout(point, new Size(width, height));

        // Assert
        await Assert.That(double.IsFinite(layout.Position.X) && double.IsFinite(layout.Position.Y)).IsTrue();
    }

    [Test]
    public async Task Render_ZeroPoint_DrawsPointAtOrigin()
    {
        // Act
        var layout = CreateLayout(default, FormatMillimeters, DefaultWidth);
        var pixels = ReadPixels(default);

        // Assert
        var points = pixels.Index().Where(static pixel => pixel.Item == Colors.Red).Select(static pixel => new Point(pixel.Index % DefaultWidth + 0.5, pixel.Index / DefaultWidth + 0.5)).ToArray();
        using (Assert.Multiple())
        {
            await Assert.That(layout.Position).IsEqualTo(layout.Axes.Origin);
            await Assert.That(points).IsNotEmpty();
            await Assert.That(points).All(point => Point.Distance(point, layout.Axes.Origin) <= PointRadius);
        }
    }

    [Test]
    public async Task Render_NoText_ShowsNumber()
    {
        // Arrange
        var point = new Vector3D(12450, -7200, 0);
        var view = new PointView { Point = point, LabelBrush = Brushes.Blue };
        var expectedView = new PointView
        {
            Point = point,
            XText = "12450",
            YText = "-7200",
            ZText = "0",
            LabelBrush = Brushes.Blue
        };

        // Act
        var pixels = view.ReadPixels(new PixelSize(DefaultWidth, Height));

        // Assert
        await Assert.That(pixels.SequenceEqual(expectedView.ReadPixels(new PixelSize(DefaultWidth, Height)))).IsTrue();
    }

    [Test]
    public async Task Render_NegativeCoordinate_AddsSideOfItsAxis()
    {
        // Arrange
        var directions = new[] { new Vector3D(1, 0, 0), new Vector3D(0, 1, 0), new Vector3D(0, 0, 1) };

        foreach (var direction in directions)
        {
            // Act
            var layout = CreateLayout(-direction * 10, FormatMillimeters, DefaultWidth);
            var place = layout.Axes.Project(-direction * 0.95).ToPoint();
            var negativePixel = ReadPixels(-direction * 10)[(int)place.Y * DefaultWidth + (int)place.X];
            var positivePixel = ReadPixels(direction * 10)[(int)place.Y * DefaultWidth + (int)place.X];

            // Assert
            await Assert.That((negativePixel.A > 0, positivePixel.A > 0)).IsEqualTo((true, false)).Because($"only {-direction} requires the other side");
        }
    }

    private static IEnumerable<Vector3D> CreatePoints()
    {
        return Coordinates.SelectMany(static x => Coordinates.SelectMany(y => Coordinates.Select(z => new Vector3D(x, y, z))));
    }

    private static PointLayout CreateLayout(Vector3D point, Func<double, string> format, int width)
    {
        return CreateView(point, format).CreateLayout(point, new Size(width, Height));
    }

    private static Color[] ReadPixels(Vector3D point)
    {
        return CreateView(point, FormatMillimeters).ReadPixels(new PixelSize(DefaultWidth, Height));
    }

    private static string FormatMillimeters(double feet)
    {
        return string.Create(CultureInfo.InvariantCulture, $"{feet * MillimetersPerFoot:0.##} mm");
    }

    private static string FormatAllDigits(double feet)
    {
        return string.Create(CultureInfo.InvariantCulture, $"{feet * MillimetersPerFoot} mm");
    }

    private static string FormatFeet(double feet)
    {
        var inches = Math.Abs(feet) % 1 * 12;

        return string.Create(CultureInfo.InvariantCulture, $"{(feet < 0 ? "-" : string.Empty)}{Math.Truncate(Math.Abs(feet))}' - {Math.Truncate(inches)} {Math.Truncate(inches % 1 * 32)}/32\"");
    }

    private static PointView CreateView(Vector3D point, Func<double, string> format)
    {
        return new PointView
        {
            Point = point,
            XText = format(point.X),
            YText = format(point.Y),
            ZText = format(point.Z),
            PointBrush = Brushes.Red,
            LabelBrush = Brushes.Blue,
            [TextElement.FontFamilyProperty] = new FontFamily(HeadlessApplication.TestFontFamilyName)
        };
    }
}
