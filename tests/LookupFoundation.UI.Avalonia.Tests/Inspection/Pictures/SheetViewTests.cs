using Avalonia;
using Avalonia.Media;
using LookupFoundation.UI.Avalonia.Inspection;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Inspection;

[TestExecutor<HeadlessTestExecutor>]
internal sealed class SheetViewTests
{
    private static readonly PixelSize Size = new(276, 208);

    [Test]
    public async Task Render_SeveralViewports_HasPlaceOfEachViewport()
    {
        // Act
        var count = CreateView(new Rect(40, 40, 300, 200), new Rect(440, 40, 300, 200), new Rect(40, 340, 300, 200)).CountRegions(Size);

        // Assert
        await Assert.That(count).IsEqualTo(3);
    }

    [Test]
    public async Task Render_ViewportAtOrigin_IsAtBottomLeft()
    {
        // Act
        var pixels = CreateView(new Rect(0, 0, 300, 200)).ReadPixels(Size);

        // Assert
        var coloredPixels = FindColoredPixels(pixels);

        using (Assert.Multiple())
        {
            await Assert.That(coloredPixels.Max(static pixel => pixel.X)).IsLessThan(Size.Width / 2);
            await Assert.That(coloredPixels.Min(static pixel => pixel.Y)).IsGreaterThan(Size.Height / 2);
        }
    }

    [Test]
    public async Task Render_ViewportOutsideSheet_IsCutAtItsBorder()
    {
        // Act
        var complete = FindColoredPixels(CreateView(new Rect(0, 0, 841, 594)).ReadPixels(Size));
        var larger = FindColoredPixels(CreateView(new Rect(-500, -500, 2000, 2000)).ReadPixels(Size));

        // Assert
        await Assert.That(larger).All(pixel => pixel.X >= complete.Min(static other => other.X) && pixel.X <= complete.Max(static other => other.X));
        await Assert.That(larger).All(pixel => pixel.Y >= complete.Min(static other => other.Y) && pixel.Y <= complete.Max(static other => other.Y));
    }

    private static (int X, int Y)[] FindColoredPixels(Color[] pixels)
    {
        return [.. Enumerable.Range(0, pixels.Length).Where(index => pixels[index].A > 0).Select(static index => (index % Size.Width, index / Size.Width))];
    }

    // Without a brush for the border of the sheet, only the viewports are visible
    private static SheetView CreateView(params Rect[] viewports)
    {
        return new SheetView
        {
            SheetSize = new Size(841, 594),
            Viewports = viewports,
            ViewportBorderBrush = Brushes.Red,
            ViewportBrush = Brushes.Red
        };
    }
}
