using System.Globalization;
using Avalonia.Media;

namespace LookupFoundation.UI.Avalonia.Playground.Controls;

/// <summary>
///     Provides extension methods for <see cref="ISolidColorBrush" /> that describe the color of a brush on the colors page.
/// </summary>
internal static class SolidColorBrushExtensions
{
    /// <summary>
    ///     Defines extensions for <see cref="ISolidColorBrush" />.
    /// </summary>
    /// <param name="brush">The brush to describe.</param>
    extension(ISolidColorBrush brush)
    {
        /// <summary>
        ///     Formats the color of the brush as hexadecimal RGB, with its opacity when the color or the brush is translucent.
        /// </summary>
        /// <returns>The color, such as <c>#1A1A1A</c> or <c>#000000, 6%</c>.</returns>
        public string FormatColor()
        {
            ArgumentNullException.ThrowIfNull(brush);

            var color = brush.Color;
            var opacity = color.A / 255d * brush.Opacity;
            var hexadecimalColor = $"#{color.R:X2}{color.G:X2}{color.B:X2}";

            return opacity >= 1 ? hexadecimalColor : $"{hexadecimalColor}, {Math.Round(opacity * 100, digits: 1).ToString(CultureInfo.InvariantCulture)}%";
        }
    }
}
