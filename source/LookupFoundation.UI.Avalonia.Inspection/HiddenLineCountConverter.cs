using System.Globalization;
using Avalonia.Data.Converters;

namespace LookupFoundation.UI.Avalonia.Inspection;

/// <summary>
///     Converts the number of lines after the first line to the text about them, for example <c>+2 lines</c>.
/// </summary>
/// <remarks>
///     The bindings are the number, the format of the application for one line, and the format of the application for several lines.
///     If the application declares no format, the converter uses the format of the package.
/// </remarks>
internal sealed class HiddenLineCountConverter : IMultiValueConverter
{
    /// <summary>
    ///     Gets or sets the format of the package for one line.
    /// </summary>
    public string OneLineFormat { get; set; } = string.Empty;

    /// <summary>
    ///     Gets or sets the format of the package for several lines.
    /// </summary>
    public string LinesFormat { get; set; } = string.Empty;

    /// <inheritdoc />
    public object? Convert(IList<object?> values, Type targetType, object? parameter, CultureInfo culture)
    {
        if (values is not [int count, var oneLineFormat, var linesFormat])
        {
            return null;
        }

        var format = count == 1 ? oneLineFormat as string ?? OneLineFormat : linesFormat as string ?? LinesFormat;

        return string.Format(culture, format, count);
    }
}
