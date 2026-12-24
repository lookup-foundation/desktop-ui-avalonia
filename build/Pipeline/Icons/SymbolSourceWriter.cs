using System.Globalization;
using System.Text;

namespace Build.Pipeline.Icons;

/// <summary>
///     Provides the C# sources of the <c>Symbol</c> enumeration and the glyph table of <c>LookupFoundation.UI.Avalonia.Icons</c>.
/// </summary>
public static class SymbolSourceWriter
{
    private const string Namespace = "LookupFoundation.UI.Avalonia.Icons";

    /// <summary>
    ///     Writes the source of the <c>Symbol</c> enumeration, one member per symbol in ordinal order of the member names.
    /// </summary>
    /// <param name="catalog">The symbols of the release.</param>
    /// <param name="version">The release tag of the icon set.</param>
    /// <returns>The C# source text with LF line endings.</returns>
    public static string WriteSymbolEnum(SymbolCatalog catalog, string version)
    {
        var builder = new StringBuilder();
        AppendHeader(builder, version);

        builder.Append($$"""
                         namespace {{Namespace}};

                         /// <summary>
                         ///     Determines the Fluent System Icons symbol that a <see cref="SymbolIcon" /> draws.
                         /// </summary>
                         /// <remarks>
                         ///     The value of a member is the XxHash32 hash of the Fluent System Icons name of the symbol and stays the same across releases of the icon set.
                         ///     The default value of the enumeration names no symbol.
                         /// </remarks>
                         [PublicAPI]
                         public enum Symbol : uint
                         {

                         """);

        var symbols = catalog.Symbols.OrderBy(symbol => symbol.MemberName, StringComparer.Ordinal).ToArray();
        for (var index = 0; index < symbols.Length; index++)
        {
            var symbol = symbols[index];
            builder.Append($"""
                                /// <summary>
                                ///     Draws the <c>{symbol.Name}</c> icon, designed {DescribeDesignSizes(catalog.DesignSizes, symbol)}.
                                /// </summary>
                                {symbol.MemberName} = 0x{symbol.Value:X8}{(index < symbols.Length - 1 ? "," : string.Empty)}

                            """);

            if (index < symbols.Length - 1)
            {
                builder.Append('\n');
            }
        }

        builder.Append("}\n");
        return builder.ToString();
    }

    /// <summary>
    ///     Writes the source of the internal <c>SymbolGlyphTable</c> class that maps a symbol, a variant, and a design size to a code point.
    /// </summary>
    /// <param name="catalog">The symbols of the release.</param>
    /// <param name="version">The release tag of the icon set.</param>
    /// <returns>The C# source text with LF line endings.</returns>
    public static string WriteGlyphTable(SymbolCatalog catalog, string version)
    {
        var builder = new StringBuilder();
        AppendHeader(builder, version);

        var designSizes = string.Join(", ", catalog.DesignSizes);
        builder.Append($$"""
                         namespace {{Namespace}};

                         /// <summary>
                         ///     Provides the code points of the glyphs of every <see cref="Symbol" /> in the Fluent System Icons fonts.
                         /// </summary>
                         internal static class SymbolGlyphTable
                         {
                             /// <summary>
                             ///     Gets the design sizes of the icon set in ascending order.
                             /// </summary>
                             public static ReadOnlySpan<int> DesignSizes => [{{designSizes}}];

                             /// <summary>
                             ///     Gets the symbols in ascending order of value.
                             /// </summary>
                             /// <remarks>The index of a symbol is the index of its row in <see cref="Codepoints" />.</remarks>
                             public static ReadOnlySpan<uint> Symbols =>
                             [

                         """);

        foreach (var symbol in catalog.Symbols)
        {
            builder.Append(CultureInfo.InvariantCulture, $"        0x{symbol.Value:X8}, // {symbol.MemberName}\n");
        }

        builder.Append($"""
                            ];

                            /// <summary>
                            ///     Gets the code points of the glyphs, one row of {catalog.DesignSizes.Count * 2} values per symbol.
                            /// </summary>
                            /// <remarks>
                            ///     A row lists the regular glyphs and then the filled glyphs, each in the order of <see cref="DesignSizes" />.
                            ///     Zero marks a design size that the icon set does not draw for the variant.
                            /// </remarks>
                            public static ReadOnlySpan<int> Codepoints =>
                            [

                        """);

        foreach (var symbol in catalog.Symbols)
        {
            var codepoints = symbol.RegularCodepoints.Concat(symbol.FilledCodepoints).Select(codepoint => $"0x{codepoint:X5}");
            builder.Append(CultureInfo.InvariantCulture, $"        {string.Join(", ", codepoints)}, // {symbol.MemberName}\n");
        }

        builder.Append("""
                           ];
                       }

                       """);

        return builder.ToString();
    }

    private static void AppendHeader(StringBuilder builder, string version)
    {
        builder.Append($"""
                        // <auto-generated>
                        //     The icons module of the build pipeline generates this file from Fluent System Icons {version}.
                        //     Run `dotnet run -c Release -- icons` in the build folder to regenerate it.
                        // </auto-generated>


                        """);
    }

    private static string DescribeDesignSizes(IReadOnlyList<int> designSizes, SymbolEntry symbol)
    {
        var regularSizes = SelectDrawnSizes(designSizes, symbol.RegularCodepoints);
        var filledSizes = SelectDrawnSizes(designSizes, symbol.FilledCodepoints);

        if (regularSizes.SequenceEqual(filledSizes))
        {
            return $"in the sizes {JoinSizes(regularSizes)}";
        }

        if (filledSizes.Length == 0)
        {
            return $"only in the regular variant in the sizes {JoinSizes(regularSizes)}";
        }

        if (regularSizes.Length == 0)
        {
            return $"only in the filled variant in the sizes {JoinSizes(filledSizes)}";
        }

        return $"in the sizes {JoinSizes(regularSizes)} of the regular variant and {JoinSizes(filledSizes)} of the filled variant";
    }

    private static int[] SelectDrawnSizes(IReadOnlyList<int> designSizes, IReadOnlyList<int> codepoints)
    {
        return designSizes.Where((_, index) => codepoints[index] != 0).ToArray();
    }

    private static string JoinSizes(int[] sizes)
    {
        return sizes.Length switch
        {
            1 => sizes[0].ToString(CultureInfo.InvariantCulture),
            2 => $"{sizes[0]} and {sizes[1]}",
            _ => $"{string.Join(", ", sizes[..^1])}, and {sizes[^1]}"
        };
    }
}
