using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using LookupFoundation.UI.Avalonia.Icons;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Icons;

/// <remarks>
///     <c>square_16_regular</c> outlines the square from 2 to 14 pixels with a 1-pixel stroke.
///     <c>square_20_regular</c> outlines the square from 3 to 17 pixels with a 1-pixel stroke.
///     The filled glyphs fill the same squares.
/// </remarks>
[TestExecutor<HeadlessTestExecutor>]
internal sealed class SymbolIconTests
{
    [Test]
    public async Task FontSize_ParentWithAnotherFontSize_TakesTheDefaultIconSize()
    {
        // Arrange
        var icon = new SymbolIcon
        {
            Symbol = Symbol.Add
        };

        var window = new Window
        {
            FontSize = 32,
            Content = icon
        };

        // Act
        window.Show();
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(icon.FontSize).IsEqualTo(20d).Because("the default size of an icon is 20 pixels");
            await Assert.That(icon.Glyph).IsEqualTo(char.ConvertFromUtf32(0xF109)).Because("the icon draws the glyph of the 20-pixel design size");
            await Assert.That(icon.DesiredSize).IsEqualTo(new Size(width: 20, height: 20)).Because("the icon occupies the em square of the glyph");
        }

        window.Close();
    }

    [Test]
    public async Task Glyph_ParentNarrowerThanTheGlyphThatTrimsText_DrawsTheWholeGlyph()
    {
        // Arrange
        var icon = new SymbolIcon
        {
            Symbol = Symbol.Dismiss
        };

        var parent = new Border
        {
            Width = 12,
            Child = icon
        };

        TextBlock.SetTextTrimming(parent, TextTrimming.CharacterEllipsis);

        // Act
        using var window = ControlWindow.Show(parent);

        // Assert
        var glyph = icon.GetVisualDescendants().OfType<TextBlock>().Single();
        await Assert.That(glyph.TextLayout.Width).IsEqualTo(icon.FontSize).Because("an icon draws its whole glyph in a button that ends a long text in an ellipsis");
    }

    [Test]
    public async Task Glyph_SymbolVariantOrFontSizeChanged_FollowsTheNewValue()
    {
        // Arrange
        var icon = new SymbolIcon
        {
            Symbol = Symbol.Add,
            FontSize = 20
        };

        // Act
        icon.FontSize = 32;
        var glyphAt32 = icon.Glyph;
        icon.Variant = SymbolVariant.Filled;
        var filledGlyph = icon.Glyph;
        icon.Symbol = Symbol.Dismiss;
        var dismissGlyph = icon.Glyph;

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(glyphAt32).IsEqualTo(char.ConvertFromUtf32(0xF58D));
            await Assert.That(filledGlyph).IsEqualTo(char.ConvertFromUtf32(0xF5A2));
            await Assert.That(dismissGlyph).IsEqualTo(char.ConvertFromUtf32(0xF3F2));
        }
    }

    [Test]
    [Arguments(SymbolVariant.Regular, 16d, 2, 13, 255)]
    [Arguments(SymbolVariant.Filled, 16d, 2, 13, 0)]
    [Arguments(SymbolVariant.Regular, 20d, 3, 16, 255)]
    [Arguments(SymbolVariant.Filled, 20d, 3, 16, 0)]
    public async Task Render_SquareAtADesignSize_DrawsTheGlyphOnThePixelGrid(SymbolVariant variant, double fontSize, int firstEdge, int lastEdge, int expectedCenterBrightness)
    {
        // Arrange
        var center = (int)(fontSize / 2);

        // Act
        var rendering = IconRendering.Render(new SymbolIcon
        {
            Symbol = Symbol.Square,
            Variant = variant,
            FontSize = fontSize
        });

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(rendering.GetBrightness(firstEdge - 1, center)).IsEqualTo((byte)255).Because("the column left of the square is empty");
            await Assert.That(rendering.GetBrightness(firstEdge, center)).IsEqualTo((byte)0).Because("the left edge of the square fills its pixel column");
            await Assert.That(rendering.GetBrightness(center, firstEdge)).IsEqualTo((byte)0).Because("the top edge of the square fills its pixel row");
            await Assert.That(rendering.GetBrightness(lastEdge, center)).IsEqualTo((byte)0).Because("the right edge of the square fills its pixel column");
            await Assert.That(rendering.GetBrightness(lastEdge + 1, center)).IsEqualTo((byte)255).Because("the column right of the square is empty");
            await Assert.That(rendering.GetBrightness(center, center)).IsEqualTo((byte)expectedCenterBrightness);
        }
    }

    [Test]
    public async Task Render_InAMenuItem_DrawsTheMenuIconSize()
    {
        // Arrange
        var icon = new SymbolIcon
        {
            Symbol = Symbol.Add
        };

        var menu = new Menu
        {
            Items =
            {
                new MenuItem
                {
                    Header = "Add",
                    Icon = icon
                }
            }
        };

        var window = new Window
        {
            Content = menu
        };

        // Act
        window.Show();
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(icon.FontSize).IsEqualTo(16d).Because("the Fluent 2 menu item draws its icon in a 16-pixel box");
            await Assert.That(icon.Glyph).IsEqualTo(char.ConvertFromUtf32(0xF108));
        }

        window.Close();
    }
}
