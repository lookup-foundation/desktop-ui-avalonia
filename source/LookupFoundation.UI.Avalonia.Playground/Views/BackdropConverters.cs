using Avalonia.Controls;
using Avalonia.Data.Converters;

namespace LookupFoundation.UI.Avalonia.Playground.Views;

/// <summary>
///     Provides the converters that describe a window backdrop in the title bar of the playground.
/// </summary>
internal static class BackdropConverters
{
    /// <summary>
    ///     Converts a transparency level to the name the backdrop switcher shows, such as <c>Acrylic</c> for <see cref="WindowTransparencyLevel.AcrylicBlur" />.
    /// </summary>
    /// <remarks>
    ///     The level <see cref="WindowTransparencyLevel.None" /> shows as <c>Solid</c>, the opaque <c>SolidBackgroundFillColorBase</c> resource.
    ///     The levels Transparent, Blur, and Mica show their Avalonia names.
    /// </remarks>
    public static readonly IValueConverter DisplayName = new FuncValueConverter<WindowTransparencyLevel, string>(static level =>
    {
        return level switch
        {
            _ when level == WindowTransparencyLevel.None => "Solid",
            _ when level == WindowTransparencyLevel.AcrylicBlur => "Acrylic",
            _ => level.ToString()
        };
    });
}
