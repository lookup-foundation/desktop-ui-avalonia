using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Media;
using Avalonia.VisualTree;
using LookupFoundation.UI.Avalonia.Icons;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Icons;

[TestExecutor<HeadlessTestExecutor>]
internal sealed class FontIconTests
{
    [Test]
    public async Task Glyph_ParentNarrowerThanTheGlyphThatTrimsText_DrawsTheWholeGlyph()
    {
        // Arrange
        var fontIcon = new FontIcon
        {
            Glyph = char.ConvertFromUtf32(0xEB74)
        };

        var parent = new Border
        {
            Width = 12,
            Child = fontIcon
        };

        TextBlock.SetTextTrimming(parent, TextTrimming.CharacterEllipsis);

        // Act
        using var window = ControlWindow.Show(parent);

        // Assert
        var glyph = fontIcon.GetVisualDescendants().OfType<TextBlock>().Single();
        await Assert.That(glyph.TextLayout.Width).IsEqualTo(fontIcon.FontSize).Because("an icon draws its whole glyph in a button that ends a long text in an ellipsis");
    }

    [Test]
    public async Task Render_GlyphInABoldLargeParent_DrawsTheRegularFontAtTheDefaultIconSize()
    {
        // Arrange
        var fontIcon = new FontIcon
        {
            Glyph = Symbol.Square.GetGlyph(SymbolVariant.Regular, 20)
        };

        var parent = new Border
        {
            Child = fontIcon
        };

        TextElement.SetFontSize(parent, value: 32);
        TextElement.SetFontWeight(parent, FontWeight.Bold);

        var expected = IconRendering.Render(new SymbolIcon
        {
            Symbol = Symbol.Square
        });

        // Act
        var actual = IconRendering.Render(parent);

        // Assert
        await Assert.That(actual.HasSamePixels(expected)).IsTrue()
            .Because("the icon draws the glyph square_20_regular of the regular font without the font size or the weight of its parent");
    }
}
