using LookupFoundation.UI.Avalonia.Icons;

namespace LookupFoundation.UI.Avalonia.Tests.Icons;

/// <remarks>
///     The expected code points come from the glyph maps of Fluent System Icons 1.1.347, such as <c>ic_fluent_add_20_regular</c> = <c>0xF109</c>.
/// </remarks>
internal sealed class SymbolExtensionsTests
{
    [Test]
    [Arguments(12d, 0xF107)]
    [Arguments(16d, 0xF108)]
    [Arguments(20d, 0xF109)]
    [Arguments(24d, 0xF10A)]
    [Arguments(28d, 0xF10B)]
    [Arguments(32d, 0xF58D)]
    [Arguments(48d, 0xF598)]
    public async Task GetGlyph_FontSizeOfADesignSize_ReturnsTheGlyphOfThatDesignSize(double fontSize, int expectedCodepoint)
    {
        // Act
        var glyph = Symbol.Add.GetGlyph(SymbolVariant.Regular, fontSize);

        // Assert
        await Assert.That(glyph).IsEqualTo(char.ConvertFromUtf32(expectedCodepoint));
    }

    [Test]
    [Arguments(17.88d, 0xF108)]
    [Arguments(17.89d, 0xF109)]
    [Arguments(21.9d, 0xF109)]
    [Arguments(21.92d, 0xF10A)]
    [Arguments(39.19d, 0xF58D)]
    [Arguments(39.2d, 0xF598)]
    public async Task GetGlyph_FontSizeBetweenDesignSizes_ReturnsTheDesignSizeWithTheSmallerScale(double fontSize, int expectedCodepoint)
    {
        // Act
        var glyph = Symbol.Add.GetGlyph(SymbolVariant.Regular, fontSize);

        // Assert
        await Assert.That(glyph).IsEqualTo(char.ConvertFromUtf32(expectedCodepoint))
            .Because("the boundary between two design sizes is their geometric mean: 17.889 between 16 and 20, 21.909 between 20 and 24, 39.192 between 32 and 48");
    }

    [Test]
    [Arguments(1d, 0xF107)]
    [Arguments(11.9d, 0xF107)]
    [Arguments(48.1d, 0xF598)]
    [Arguments(1000d, 0xF598)]
    public async Task GetGlyph_FontSizeOutsideTheDesignSizes_ReturnsTheNearestEndOfTheRange(double fontSize, int expectedCodepoint)
    {
        // Act
        var glyph = Symbol.Add.GetGlyph(SymbolVariant.Regular, fontSize);

        // Assert
        await Assert.That(glyph).IsEqualTo(char.ConvertFromUtf32(expectedCodepoint));
    }

    [Test]
    public async Task GetGlyph_DesignSizeMissingForTheSymbol_SkipsToTheNearestDrawnSize()
    {
        // Act
        var glyph = Symbol.AccessTime.GetGlyph(SymbolVariant.Regular, fontSize: 16);

        // Assert
        await Assert.That(glyph).IsEqualTo(char.ConvertFromUtf32(0xE000))
            .Because("the icon set draws access_time only in the sizes 20 and 24");
    }

    [Test]
    [Arguments(SymbolVariant.Regular, 0xF58D)]
    [Arguments(SymbolVariant.Filled, 0xF5A2)]
    public async Task GetGlyph_Variant_ReturnsTheGlyphOfTheVariantFont(SymbolVariant variant, int expectedCodepoint)
    {
        // Act
        var glyph = Symbol.Add.GetGlyph(variant, fontSize: 32);

        // Assert
        await Assert.That(glyph).IsEqualTo(char.ConvertFromUtf32(expectedCodepoint));
    }

    [Test]
    [Arguments(Symbol.PresenceBlocked, SymbolVariant.Filled)]
    [Arguments(Symbol.FlagPride, SymbolVariant.Regular)]
    [Arguments(default(Symbol), SymbolVariant.Regular)]
    public async Task GetGlyph_SymbolNotDrawnInTheVariant_ReturnsEmpty(Symbol symbol, SymbolVariant variant)
    {
        // Act
        var glyph = symbol.GetGlyph(variant, fontSize: 20);

        // Assert
        await Assert.That(glyph).IsEmpty();
    }

    [Test]
    public async Task GetGlyph_SupplementaryCodepoint_ReturnsASurrogatePair()
    {
        // Act
        var glyph = Symbol.ChevronRight.GetGlyph(SymbolVariant.Regular, fontSize: 32);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(glyph).IsEqualTo(char.ConvertFromUtf32(0xF0322));
            await Assert.That(glyph.Length).IsEqualTo(2);
        }
    }

    [Test]
    [Arguments(0d)]
    [Arguments(-1d)]
    [Arguments(double.NaN)]
    [Arguments(double.PositiveInfinity)]
    public async Task GetGlyph_FontSizeNotPositiveFinite_ThrowsArgumentOutOfRange(double fontSize)
    {
        // Act
        var action = () => Symbol.Add.GetGlyph(SymbolVariant.Regular, fontSize);

        // Assert
        await Assert.That(action).Throws<ArgumentOutOfRangeException>().WithParameterName("fontSize");
    }
}
