using System.Globalization;
using Avalonia;
using Avalonia.Data.Converters;

namespace LookupFoundation.UI.Avalonia.Converters;

/// <summary>
///     Provides multi-value converters that operate on <see cref="Thickness" /> values.
/// </summary>
[PublicAPI]
public static class ThicknessConverters
{
    /// <summary>
    ///     Converts the padding of a text box to a padding without the horizontal padding of each side that shows an icon or a button.
    /// </summary>
    /// <remarks>
    ///     The bindings are, in order: the padding, and four <see cref="bool" /> values that state whether the left icon, the right icon, the clear button, and the reveal button are visible.
    /// </remarks>
    public static readonly IMultiValueConverter ToTextBoxIconPadding = new TextBoxIconPaddingConverter();

    /// <summary>
    ///     Converts a nesting depth to a left margin.
    /// </summary>
    /// <remarks>
    ///     The converter parameter is the indentation of one level, in device-independent pixels.
    /// </remarks>
    public static readonly IValueConverter ToLeftIndentation = new FuncValueConverter<int, double, Thickness>((depth, indentation) => new Thickness(depth * indentation, top: 0, right: 0, bottom: 0));

    private sealed class TextBoxIconPaddingConverter : IMultiValueConverter
    {
        /// <inheritdoc />
        public object Convert(IList<object?> values, Type targetType, object? parameter, CultureInfo culture)
        {
            if (values is not [Thickness padding, var hasLeftIcon, var hasRightIcon, var hasClearButton, var hasRevealButton])
            {
                return AvaloniaProperty.UnsetValue;
            }

            var left = hasLeftIcon is true ? 0 : padding.Left;
            var right = hasRightIcon is true || hasClearButton is true || hasRevealButton is true ? 0 : padding.Right;

            return new Thickness(left, padding.Top, right, padding.Bottom);
        }
    }
}
