using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using LookupFoundation.UI.Avalonia.Icons;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Icons;

[TestExecutor<HeadlessTestExecutor>]
internal sealed class ImageIconTests
{
    [Test]
    public async Task Render_ImageLargerThanTheIcon_ScalesTheImageIntoTheDefaultIconSize()
    {
        // Arrange
        var icon = new ImageIcon
        {
            Source = new DrawingImage(new GeometryDrawing
            {
                Brush = Brushes.Black,
                Geometry = new RectangleGeometry(new Rect(x: 0, y: 0, width: 64, height: 64))
            })
        };

        // Act
        var rendering = IconRendering.Render(icon);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(rendering.GetBrightness(column: 19, row: 19)).IsEqualTo((byte)0).Because("the image fills the 20-pixel icon");
            await Assert.That(rendering.GetBrightness(column: 20, row: 20)).IsEqualTo((byte)255).Because("the image does not overflow the icon");
        }
    }

    [Test]
    public async Task Render_BitmapEightTimesTheIcon_AveragesThePixels()
    {
        // Arrange
        using var bitmap = CreateStripes(size: 160, period: 8, darkStart: 3, darkWidth: 2);
        var icon = new ImageIcon { Source = bitmap };

        // Act
        var rendering = IconRendering.Render(icon);

        // Assert
        await Assert.That((double)rendering.GetBrightness(column: 10, row: 10)).IsEqualTo(191d).Within(6d).Because("2 of 8 columns under a pixel of the icon are black");
    }

    /// <summary>
    ///     Creates a white square bitmap with black vertical stripes.
    /// </summary>
    /// <param name="size">The width and the height of the bitmap.</param>
    /// <param name="period">The number of columns from one stripe to the next.</param>
    /// <param name="darkStart">The first black column of a period.</param>
    /// <param name="darkWidth">The number of black columns of a period.</param>
    /// <returns>The bitmap.</returns>
    private static WriteableBitmap CreateStripes(int size, int period, int darkStart, int darkWidth)
    {
        var bitmap = new WriteableBitmap(new PixelSize(size, size), new Vector(x: 96, y: 96), PixelFormat.Bgra8888, AlphaFormat.Opaque);
        using var buffer = bitmap.Lock();

        for (var row = 0; row < size; row++)
        {
            for (var column = 0; column < size; column++)
            {
                var isDark = column % period >= darkStart && column % period < darkStart + darkWidth;
                Marshal.WriteInt32(buffer.Address, row * buffer.RowBytes + column * 4, isDark ? unchecked((int)0xFF000000) : -1);
            }
        }

        return bitmap;
    }
}
