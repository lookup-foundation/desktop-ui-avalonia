using Avalonia.Styling;

namespace LookupFoundation.UI.Avalonia.Tests.Theme;

/// <summary>
///     Contains extension members for <see cref="ThemeVariant" />.
/// </summary>
internal static class ThemeVariantExtensions
{
    /// <summary>
    ///     Defines static extensions for <see cref="ThemeVariant" />.
    /// </summary>
    extension(ThemeVariant)
    {
        /// <summary>
        ///     Converts the name of a theme variant.
        /// </summary>
        /// <param name="name"><c>Light</c> or <c>Dark</c>.</param>
        /// <returns>The theme variant.</returns>
        public static ThemeVariant Parse(string name)
        {
            return name switch
            {
                "Light" => ThemeVariant.Light,
                "Dark" => ThemeVariant.Dark,
                _ => throw new ArgumentOutOfRangeException(nameof(name), name, message: null)
            };
        }
    }
}
