using Avalonia;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Primitives.Converters;
using Avalonia.Headless;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Avalonia.Styling;
using Avalonia.Threading;
using LookupFoundation.UI.Avalonia.Tests.Theme;
using LookupFoundation.UI.Avalonia.Theme;
using TUnit.Assertions.Enums;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.ColorPicker;

[TestExecutor<HeadlessTestExecutor>]
internal sealed class ColorPreviewerThemeTests
{
    private const double StripWidth = 200;
    private const double ShadeWidth = 24;

    // The side of a cell in the checkerboard of Avalonia
    private const double CellSize = 4;

    private static readonly HsvColor Blue = new(alpha: 1, hue: 210, saturation: 0.9, value: 0.5);

    [Test]
    [Arguments("Light")]
    [Arguments("Dark")]
    public async Task Shades_EachTheme_GoFromTheLightestToTheDarkest(string variantName)
    {
        // Arrange
        var previewer = new ColorPreviewer { HsvColor = Blue, Width = StripWidth };

        // Act
        using var window = Show(previewer, variantName, Colors.White, scaling: 1);
        var frame = window.Capture();

        // Assert
        var colors = Enumerable.Range(start: -2, count: 5).Select(position => frame.GetPixel(FindSection(previewer, position)));
        await Assert.That(colors).IsEquivalentTo(new[] { 2, 1, 0, -1, -2 }.Select(step => AccentColorConverter.GetAccent(Blue, step).ToRgb()), CollectionOrdering.Matching);
    }

    [Test]
    [Arguments(-2, 0.7)]
    [Arguments(-1, 0.6)]
    [Arguments(0, 0.5)]
    [Arguments(1, 0.4)]
    [Arguments(2, 0.3)]
    public async Task Shade_Clicked_BecomesTheColor(int position, double expectedValue)
    {
        // Arrange
        var previewer = new ColorPreviewer { HsvColor = Blue, Width = StripWidth };
        using var window = Show(previewer, "Light", Colors.White, scaling: 1);

        // Act
        window.Click(FindSection(previewer, position));

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(previewer.HsvColor).IsEqualTo(new HsvColor(Blue.A, Blue.H, Blue.S, expectedValue));
            await Assert.That(window.Capture().GetPixel(FindSection(previewer, position: 0))).IsEqualTo(previewer.HsvColor.ToRgb());
        }
    }

    [Test]
    public async Task IsAccentColorsVisible_False_ShowsTheColorInTheWholeStrip()
    {
        // Arrange
        var previewer = new ColorPreviewer { HsvColor = Blue, Width = StripWidth, IsAccentColorsVisible = false };
        using var window = Show(previewer, "Light", Colors.White, scaling: 1);

        // Act
        window.Click(FindSection(previewer, position: -2));
        var frame = window.Capture();

        // Assert
        var colors = Enumerable.Range(start: -2, count: 5).Select(position => frame.GetPixel(FindSection(previewer, position)));
        using (Assert.Multiple())
        {
            await Assert.That(colors.Distinct()).IsEquivalentTo([Blue.ToRgb()]);
            await Assert.That(previewer.HsvColor).IsEqualTo(Blue);
        }
    }

    [Test]
    [MatrixDataSource]
    public async Task HsvColor_OpaqueAndTranslucent_ShowsACheckerboardOnlyUnderATranslucentColor([Matrix("Light", "Dark")] string variantName, [Matrix(0d, 0.5d, 1d)] double opacity)
    {
        // Arrange
        var previewer = new ColorPreviewer { HsvColor = new HsvColor(opacity, Blue.H, Blue.S, Blue.V), Width = StripWidth };

        // Act
        using var window = Show(previewer, variantName, Colors.White, scaling: 1);
        var frame = window.Capture();

        // Assert
        var cellCenter = previewer.Bounds.TopLeft + new Point(CellSize * 20.5, CellSize * 3.5);
        await Assert.That(frame.GetPixel(cellCenter) != frame.GetPixel(cellCenter + new Point(CellSize, y: 0))).IsEqualTo(opacity < 1);
    }

    [Test]
    [MatrixDataSource]
    public async Task Border_ColorOfThePage_IsVisible([Matrix("Light", "Dark")] string variantName, [Matrix(1d, 1.5d, 2d)] double scaling)
    {
        // Arrange
        var pageColor = variantName == "Dark" ? Colors.Black : Colors.White;
        var previewer = new ColorPreviewer { HsvColor = pageColor.ToHsv(), Width = StripWidth };

        // Act
        using var window = Show(previewer, variantName, pageColor, scaling);
        var frame = window.Capture();

        // Assert
        var edge = new Point(previewer.Bounds.Center.X, previewer.Bounds.Top + 0.5 / scaling);
        using (Assert.Multiple())
        {
            await Assert.That(frame.GetPixel(edge)).IsNotEqualTo(pageColor);
            await Assert.That(frame.GetPixel(previewer.Bounds.Center)).IsEqualTo(pageColor);
        }
    }

    [Test]
    [MatrixDataSource]
    public async Task Size_EveryDensityAndScaling_HasTheHeightOfTheDensityAndSpaceForTheColor([Matrix(DensityStyle.Normal, DensityStyle.Compact)] DensityStyle density, [Matrix(1d, 1.5d, 2d)] double scaling)
    {
        // Arrange
        ThemeLookup.FindTheme(Application.Current!).DensityStyle = density;
        var previewer = new ColorPreviewer { HsvColor = Blue, HorizontalAlignment = HorizontalAlignment.Left };

        // Act
        using var window = Show(previewer, "Light", Colors.White, scaling);

        // Assert
        await Assert.That(previewer.Bounds.Size).IsEqualTo(new Size(ShadeWidth * 6, density == DensityStyle.Compact ? 28 : 32));
    }

    private static ControlWindow Show(ColorPreviewer previewer, string variantName, Color pageColor, double scaling)
    {
        previewer.Margin = new Thickness(20);
        previewer.VerticalAlignment = VerticalAlignment.Top;

        var window = ColorPickerWindow.Show(previewer, ThemeVariant.Parse(variantName));
        window.Window.Background = new ImmutableSolidColorBrush(pageColor);
        window.Window.SetRenderScaling(scaling);
        Dispatcher.UIThread.RunJobs();

        return window;
    }

    /// <summary>
    ///     Finds the center of a section of the strip.
    /// </summary>
    /// <param name="previewer">The previewer with the strip.</param>
    /// <param name="position">The position of the section: 0 for the color, a negative number for a section on its left, or a positive number for a section on its right.</param>
    /// <returns>The center of the section in the coordinates of the window.</returns>
    private static Point FindSection(ColorPreviewer previewer, int position)
    {
        var strip = previewer.Bounds;

        return position switch
        {
            < 0 => new Point(strip.Left + ShadeWidth * (position + 2.5), strip.Center.Y),
            > 0 => new Point(strip.Right + ShadeWidth * (position - 2.5), strip.Center.Y),
            _ => strip.Center
        };
    }
}
