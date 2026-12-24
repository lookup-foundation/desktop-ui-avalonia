using System.Globalization;
using LookupFoundation.UI.Avalonia.Playground.Markup;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Panels;

/// <summary>
///     Provides methods that write the numbered tiles of a panel example as XAML.
/// </summary>
/// <remarks>
///     A tile is a text block with the number.
///     The snippet contains the attributes that change the layout, such as a size or an attached property of the panel, and omits the fill of the example.
/// </remarks>
internal static class TileSnippet
{
    /// <summary>
    ///     Writes one tile with the attributes that have a value.
    /// </summary>
    /// <param name="number">The number in the tile.</param>
    /// <param name="attributes">The layout attributes of the tile in their order, written before the text.</param>
    /// <returns>The XAML of the tile.</returns>
    /// <remarks>The method omits an attribute with a <see langword="null" /> value.</remarks>
    /// <example><c>WriteTile(2, [("Grid.Column", "1")])</c> returns <c>&lt;TextBlock Grid.Column="1" Text="2" /&gt;</c>.</example>
    public static string WriteTile(int number, IEnumerable<(string Name, string? Value)> attributes)
    {
        return XamlSnippet.WriteElement("TextBlock", [.. attributes, ("Text", number.ToString(CultureInfo.InvariantCulture))]);
    }

    /// <summary>
    ///     Writes the tiles numbered from 1 to the specified count, one per line.
    /// </summary>
    /// <param name="count">The number of tiles.</param>
    /// <param name="attributesOf">The attributes of the tile with the specified number.</param>
    /// <returns>The XAML of the tiles.</returns>
    public static string WriteTiles(int count, Func<int, IEnumerable<(string Name, string? Value)>> attributesOf)
    {
        return string.Join(separator: '\n', Enumerable.Range(start: 1, count).Select(number => WriteTile(number, attributesOf(number))));
    }

    /// <summary>
    ///     Writes a number in the invariant culture, the form XAML reads.
    /// </summary>
    /// <param name="value">The number to write.</param>
    /// <returns>The number without a group separator and with a period before the fraction.</returns>
    public static string FormatNumber(double value)
    {
        return value.ToString(CultureInfo.InvariantCulture);
    }
}
