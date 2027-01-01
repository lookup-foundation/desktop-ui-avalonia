using Avalonia;
using Avalonia.Media;
using LookupFoundation.UI.Avalonia.Inspection;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Inspection;

[TestExecutor<HeadlessTestExecutor>]
internal sealed class DirectionViewTests
{
    private static readonly PixelSize Size = new(256, 190);

    [Test]
    [Arguments(1, 0, 0)]
    [Arguments(0, 1, 0)]
    [Arguments(0, 0, 1)]
    [Arguments(-1, 0, 0)]
    [Arguments(0.48, 0.6, 0.64)]
    [Arguments(1, -1, 1)]
    [Arguments(-1, 1, -1)]
    [Arguments(1, -1, 0.8)]
    public async Task Render_Vector_HasMorePixelsThanDotOfOrigin(double x, double y, double z)
    {
        // Act
        var count = ReadPixels(new Vector3D(x, y, z)).Count(static pixel => pixel == Colors.Red);

        // Assert
        await Assert.That(count).IsGreaterThan((int)(Math.PI * ArrowExtensions.OriginRadius * ArrowExtensions.OriginRadius));
    }

    [Test]
    public async Task Render_VectorToViewer_DiffersFromVectorAway()
    {
        // Act
        var toViewer = ReadPixels(new Vector3D(1, -1, 1));
        var away = ReadPixels(new Vector3D(-1, 1, -1));

        // Assert
        await Assert.That(toViewer.SequenceEqual(away)).IsFalse();
    }

    [Test]
    [Arguments(0.001)]
    [Arguments(5000)]
    public async Task Render_LengthOfVector_HasNoEffect(double length)
    {
        // Arrange
        var vector = new Vector3D(0.48, 0.6, 0.64);

        // Act
        var pixels = ReadPixels(vector * length);

        // Assert
        await Assert.That(pixels.SequenceEqual(ReadPixels(vector))).IsTrue();
    }

    [Test]
    public async Task Render_ZeroVector_DrawsOnlyAxes()
    {
        // Act
        var pixels = ReadPixels(default);

        // Assert
        await Assert.That(pixels).Contains(Colors.Blue);
        await Assert.That(pixels).DoesNotContain(Colors.Red);
    }

    [Test]
    [MatrixDataSource]
    public async Task Render_NarrowPicture_HasEmptyEdges([Matrix(48, 88, 136, 144)] int width, [Matrix(160, 400)] int height)
    {
        // The antialiasing of a text covers one more pixel
        const int edgeWidth = (int)AxonometricAxes.Padding - 1;

        foreach (var direction in new Vector3D[] { new(1, 0, 0), new(1, 1, 0), new(-1, -1, 0), new(0, 0, 1) })
        {
            // Act
            var pixels = CreateView(direction).ReadPixels(new PixelSize(width, height));

            // Assert
            var columns = pixels.Index().Where(static pixel => pixel.Item.A > 0).Select(pixel => pixel.Index % width).ToArray();
            await Assert.That(columns).IsNotEmpty();
            await Assert.That(columns.Where(column => column < edgeWidth || column >= width - edgeWidth)).IsEmpty().Because($"{direction} fits a width of {width}");
        }
    }

    [Test]
    public async Task Render_WiderPicture_HasEqualPixelsAroundCenter()
    {
        // Arrange
        const int height = 160;
        const int width = 152;
        const int margin = 100;
        var direction = new Vector3D(0.48, 0.6, 0.64);

        // Act
        var pixels = CreateView(direction).ReadPixels(new PixelSize(width, height));
        var widerPixels = CreateView(direction).ReadPixels(new PixelSize(width + 2 * margin, height));

        // Assert
        var center = widerPixels.Chunk(width + 2 * margin).SelectMany(static row => row.Skip(margin).Take(width));
        await Assert.That(pixels.SequenceEqual(center)).IsTrue();
    }

    [Test]
    public async Task CreateProjection_AnyWidth_HasOriginInOnePlace()
    {
        // Arrange
        var view = CreateView(new Vector3D(0.6, 0, 0.8));
        var expectedTop = view.CreateProjection(new Size(600, 160), labelWidth: 8).Origin.Y;

        foreach (var width in new[] { 48, 88, 136, 256 })
        {
            // Act
            var origin = view.CreateProjection(new Size(width, 160), labelWidth: 8).Origin;

            // Assert
            await Assert.That(origin).IsEqualTo(new Point(width / 2d, expectedTop));
        }
    }

    private static Color[] ReadPixels(Vector3D direction)
    {
        return CreateView(direction).ReadPixels(Size);
    }

    private static DirectionView CreateView(Vector3D direction)
    {
        return new DirectionView
        {
            Direction = direction,
            DirectionBrush = Brushes.Red,
            LabelBrush = Brushes.Blue
        };
    }
}
