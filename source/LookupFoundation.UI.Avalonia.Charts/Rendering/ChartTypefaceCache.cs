using Avalonia.Media;
using SkiaSharp;

namespace ProCharts.Avalonia;

/// <summary>
///     Creates the Skia typefaces of the Avalonia fonts and stores them.
/// </summary>
/// <remarks>
///     A typeface is a copy of the font data that Avalonia exposes.
///     The cache stores one typeface for each font family until the application exits.
/// </remarks>
internal static class ChartTypefaceCache
{
    private static readonly Dictionary<FontFamily, SKTypeface?> Typefaces = [];

    /// <summary>
    ///     Gets the Skia typeface of the specified font family.
    /// </summary>
    /// <param name="family">The font family to find.</param>
    /// <returns>The typeface, or <see langword="null" /> when the font has no readable data.</returns>
    public static SKTypeface? GetTypeface(FontFamily family)
    {
        if (Typefaces.TryGetValue(family, out var typeface))
        {
            return typeface;
        }

        if (FontManager.Current.TryGetGlyphTypeface(new Typeface(family), out var glyphTypeface) && glyphTypeface.PlatformTypeface.TryGetStream(out var stream))
        {
            using (stream)
            {
                typeface = SKTypeface.FromStream(stream);
            }
        }

        Typefaces[family] = typeface;

        return typeface;
    }
}
