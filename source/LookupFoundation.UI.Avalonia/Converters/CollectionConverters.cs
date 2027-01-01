using System.Collections;
using Avalonia.Data.Converters;

namespace LookupFoundation.UI.Avalonia.Converters;

/// <summary>
///     Provides value converters that report whether an <see cref="IEnumerable" /> has any items.
/// </summary>
[PublicAPI]
public static class CollectionConverters
{
    /// <summary>
    ///     Converts an <see cref="IEnumerable" /> to <see langword="true" /> when it has no items.
    /// </summary>
    /// <remarks>A <see langword="null" /> collection counts as empty.</remarks>
    public static readonly IValueConverter IsEmpty = new FuncValueConverter<IEnumerable?, bool>(static collection => !HasItems(collection));

    /// <summary>
    ///     Converts an <see cref="IEnumerable" /> to <see langword="true" /> when it has at least one item.
    /// </summary>
    /// <remarks>A <see langword="null" /> collection counts as empty.</remarks>
    public static readonly IValueConverter IsNotEmpty = new FuncValueConverter<IEnumerable?, bool>(HasItems);

    /// <remarks>
    ///     A <see langword="null" /> collection returns <see langword="false" />.
    /// </remarks>
    private static bool HasItems(IEnumerable? collection)
    {
        return collection switch
        {
            null => false,
            ICollection list => list.Count > 0,
            _ => collection.Cast<object>().Any()
        };
    }
}
