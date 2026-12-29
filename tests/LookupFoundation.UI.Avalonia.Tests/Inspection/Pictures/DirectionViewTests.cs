using Avalonia;
using Avalonia.Media;
using LookupFoundation.UI.Avalonia.Inspection;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Inspection;

[TestExecutor<HeadlessTestExecutor>]
public sealed class DirectionViewTests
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

    private static Color[] ReadPixels(Vector3D direction)
    {
        var view = new DirectionView
        {
            Direction = direction,
            AccentBrush = Brushes.Red,
            LabelBrush = Brushes.Blue
        };

        return view.ReadPixels(Size);
    }
}
