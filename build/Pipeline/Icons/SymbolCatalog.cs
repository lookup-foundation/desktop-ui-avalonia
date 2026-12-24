using System.IO.Hashing;
using System.Text;
using System.Text.RegularExpressions;

namespace Build.Pipeline.Icons;

/// <summary>
///     Represents the symbols of a Fluent System Icons release with the code points of their glyphs.
/// </summary>
/// <param name="DesignSizes">The design sizes of the release in ascending order.</param>
/// <param name="Symbols">The symbols in ascending order of <see cref="SymbolEntry.Value" />.</param>
/// <param name="ExcludedGlyphCount">The number of glyphs that belong to a localized variant of a symbol and are absent from the catalog.</param>
public sealed partial record SymbolCatalog(IReadOnlyList<int> DesignSizes, IReadOnlyList<SymbolEntry> Symbols, int ExcludedGlyphCount)
{
    /// <summary>
    ///     Creates a <see cref="SymbolCatalog" /> from the glyph maps that a Fluent System Icons release publishes next to its fonts.
    /// </summary>
    /// <param name="regularGlyphs">The code points of the regular font, keyed by glyph name.</param>
    /// <param name="filledGlyphs">The code points of the filled font, keyed by glyph name.</param>
    /// <returns>The catalog of the release.</returns>
    /// <exception cref="InvalidOperationException">Two symbols receive the same member name or the same value.</exception>
    /// <remarks>
    ///     A glyph name reads <c>ic_fluent_{name}_{size}_{variant}</c>.
    ///     A name with a language suffix, such as <c>ic_fluent_text_bold_16_regular_ko</c>, belongs to a localized variant and is excluded.
    /// </remarks>
    public static SymbolCatalog Create(IReadOnlyDictionary<string, int> regularGlyphs, IReadOnlyDictionary<string, int> filledGlyphs)
    {
        var codepoints = new SortedDictionary<string, SortedDictionary<(bool IsFilled, int Size), int>>(StringComparer.Ordinal);
        var excludedGlyphCount = 0;

        foreach (var (glyphName, codepoint) in regularGlyphs.Concat(filledGlyphs))
        {
            var match = GlyphNamePattern().Match(glyphName);
            if (!match.Success)
            {
                excludedGlyphCount++;
                continue;
            }

            var symbolName = match.Groups["name"].Value;
            var size = int.Parse(match.Groups["size"].ValueSpan);
            var isFilled = match.Groups["variant"].ValueSpan is "filled";

            if (!codepoints.TryGetValue(symbolName, out var symbolCodepoints))
            {
                symbolCodepoints = [];
                codepoints.Add(symbolName, symbolCodepoints);
            }

            symbolCodepoints[(isFilled, size)] = codepoint;
        }

        var designSizes = codepoints.Values
            .SelectMany(symbolCodepoints => symbolCodepoints.Keys)
            .Select(key => key.Size)
            .Distinct()
            .Order()
            .ToArray();

        var symbols = codepoints
            .Select(pair => CreateEntry(pair.Key, pair.Value, designSizes))
            .OrderBy(symbol => symbol.Value)
            .ToArray();

        EnsureUnique(symbols, symbol => symbol.MemberName, "member name");
        EnsureUnique(symbols, symbol => symbol.Value, "value");

        return new SymbolCatalog(designSizes, symbols, excludedGlyphCount);
    }

    private static SymbolEntry CreateEntry(string name, SortedDictionary<(bool IsFilled, int Size), int> codepoints, int[] designSizes)
    {
        var regularCodepoints = designSizes.Select(size => codepoints.GetValueOrDefault((false, size))).ToArray();
        var filledCodepoints = designSizes.Select(size => codepoints.GetValueOrDefault((true, size))).ToArray();

        return new SymbolEntry
        {
            Name = name,
            MemberName = string.Concat(name.Split('_').Select(word => char.ToUpperInvariant(word[0]) + word[1..])),
            Value = XxHash32.HashToUInt32(Encoding.UTF8.GetBytes(name)),
            RegularCodepoints = regularCodepoints,
            FilledCodepoints = filledCodepoints
        };
    }

    private static void EnsureUnique<TKey>(IEnumerable<SymbolEntry> symbols, Func<SymbolEntry, TKey> keySelector, string keyName)
    {
        var duplicate = symbols.GroupBy(keySelector).FirstOrDefault(group => group.Count() > 1);
        if (duplicate is not null)
        {
            var names = string.Join(", ", duplicate.Select(symbol => symbol.Name));
            throw new InvalidOperationException($"The symbols {names} have the same {keyName} {duplicate.Key}. Rename one of the symbols in the generator.");
        }
    }

    [GeneratedRegex("^ic_fluent_(?<name>[a-z0-9_]+?)_(?<size>[0-9]+)_(?<variant>regular|filled)$")]
    private static partial Regex GlyphNamePattern();
}
