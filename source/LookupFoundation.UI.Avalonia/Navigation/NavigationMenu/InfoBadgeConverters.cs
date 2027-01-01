using System.Globalization;
using Avalonia.Data.Converters;

namespace LookupFoundation.UI.Avalonia.Navigation;

/// <summary>
///     Contains the converters of the badge of a <see cref="NavigationItem" />.
/// </summary>
internal static class InfoBadgeConverters
{
    /// <summary>
    ///     Gets a converter that returns the status of an entry from the visibility, the automation name, and the number of its badge.
    /// </summary>
    /// <remarks>An entry without a visible badge has no status.</remarks>
    public static IMultiValueConverter ToItemStatus { get; } = new FuncMultiValueConverter<object, string?>(static values => values switch
    {
        [true, string { Length: > 0 } name, _] => name,
        [true, _, int and >= 0 and var value] => value.ToString(CultureInfo.CurrentCulture),
        _ => null
    });
}
