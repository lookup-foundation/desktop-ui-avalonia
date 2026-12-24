using System.Globalization;
using Avalonia.Data.Converters;
using Humanizer;

namespace LookupFoundation.UI.Avalonia.Converters;

/// <summary>
///     Provides value converters that operate on <see cref="DateTime" /> values.
/// </summary>
public static class DateTimeConverters
{
    /// <summary>
    ///     Converts a local <see cref="DateTime" /> to the English text of the time relative to now, such as <c>3 days ago</c>.
    /// </summary>
    /// <remarks>
    ///     If the application references the Humanizer package of the current UI culture, such as <c>Humanizer.Core.de</c>, the text is in that language.
    /// </remarks>
    public static readonly IValueConverter ToRelativeTime
        = new FuncValueConverter<DateTime, string>(static date => date.Humanize(utcDate: false));

    /// <summary>
    ///     Converts a <see cref="DateTime" /> to the short date and the short time of the current culture, such as <c>4/14/2025 9:30 AM</c> in English (United States).
    /// </summary>
    public static readonly IValueConverter ToDateTimeString
        = new FuncValueConverter<DateTime, string>(static date => date.ToString("g", CultureInfo.CurrentCulture));
}
