using Avalonia.Media;

namespace LookupFoundation.UI.Avalonia.Controls;

/// <summary>
///     Provides extension methods for <see cref="Color" />.
/// </summary>
internal static class ColorExtensions
{
    /// <summary>
    ///     Defines extensions for <see cref="Color" />.
    /// </summary>
    /// <param name="color">The color.</param>
    extension(Color color)
    {
        /// <summary>
        ///     Converts the color to its hexadecimal code.
        /// </summary>
        /// <returns>The code of an opaque color, for example <c>#1E90FF</c>, or the code of a translucent color with the opacity first, for example <c>#801E90FF</c>.</returns>
        public string ToHexString()
        {
            return color.A == byte.MaxValue ? $"#{color.R:X2}{color.G:X2}{color.B:X2}" : $"#{color.A:X2}{color.R:X2}{color.G:X2}{color.B:X2}";
        }
    }
}
