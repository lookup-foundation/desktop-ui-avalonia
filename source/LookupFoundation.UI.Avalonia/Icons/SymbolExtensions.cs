namespace LookupFoundation.UI.Avalonia.Icons;

/// <summary>
///     Contains extension members for <see cref="Symbol" />.
/// </summary>
[PublicAPI]
public static class SymbolExtensions
{
    /// <summary>
    ///     Defines extensions for <see cref="Symbol" />.
    /// </summary>
    /// <param name="symbol">The symbol to draw.</param>
    extension(Symbol symbol)
    {
        /// <summary>
        ///     Gets the glyph that draws the symbol in the specified variant at the specified font size.
        /// </summary>
        /// <param name="variant">The variant whose font contains the glyph.</param>
        /// <param name="fontSize">The font size at which the glyph is drawn, in device-independent pixels.</param>
        /// <returns>The glyph as a string of one Unicode scalar, or <see cref="string.Empty" /> when the icon set does not draw the symbol in <paramref name="variant" />.</returns>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="fontSize" /> is not a positive finite number.</exception>
        /// <remarks>
        ///     <para>
        ///         Fluent System Icons draws each symbol on the pixel grid of several design sizes.
        ///         Each design size has a separate glyph.
        ///         The method selects the design size whose scale to <paramref name="fontSize" /> is closest to 1: the ratio of the larger to the smaller of the two values is the smallest.
        ///         If two design sizes are equally close, the method selects the smaller one.
        ///     </para>
        ///     <para>
        ///         A font size equal to a design size draws the glyph on the grid of that design size.
        ///         A font size between two design sizes draws the nearer one scaled.
        ///         A font size outside the range scales the smallest or the largest design size.
        ///     </para>
        /// </remarks>
        [Pure]
        public string GetGlyph(SymbolVariant variant, double fontSize)
        {
            if (!double.IsFinite(fontSize) || fontSize <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(fontSize), fontSize, "The font size is not a positive finite number. Pass a font size greater than 0.");
            }

            var row = SymbolGlyphTable.Symbols.BinarySearch((uint)symbol);
            if (row < 0)
            {
                return string.Empty;
            }

            var designSizes = SymbolGlyphTable.DesignSizes;
            var rowLength = designSizes.Length * 2;
            var variantOffset = variant == SymbolVariant.Filled ? designSizes.Length : 0;
            var codepoints = SymbolGlyphTable.Codepoints.Slice(row * rowLength + variantOffset, designSizes.Length);

            var selectedCodepoint = 0;
            var selectedScale = double.PositiveInfinity;
            for (var index = 0; index < designSizes.Length; index++)
            {
                if (codepoints[index] == 0)
                {
                    continue;
                }

                var designSize = designSizes[index];
                var scale = fontSize > designSize ? fontSize / designSize : designSize / fontSize;
                if (scale < selectedScale)
                {
                    selectedScale = scale;
                    selectedCodepoint = codepoints[index];
                }
            }

            return selectedCodepoint == 0 ? string.Empty : char.ConvertFromUtf32(selectedCodepoint);
        }
    }
}
