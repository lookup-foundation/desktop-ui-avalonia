using Avalonia.Controls;
using Avalonia.Styling;

namespace LookupFoundation.UI.Avalonia.Inspection;

/// <summary>
///     Represents the default colors of a <see cref="GeometryView" />, which are shades of the accent color.
/// </summary>
/// <remarks>
///     <para>
///         The surface and its edges are opposite shades: the surface is light with dark edges in the light theme, and dark with light edges in the dark theme.
///         With the 48 accent colors of Windows, the contrast is at least 3:1 between an edge and each side of a box, and between an edge and the background.
///         The only exception is the color <c>#FFB900</c> in the dark theme with 2.66:1 between an edge and the top of a box.
///         WCAG 2.2, 1.4.11: https://www.w3.org/WAI/WCAG22/Understanding/non-text-contrast.html
///     </para>
///     <para>
///         A theme dictionary reads a <see cref="global::Avalonia.Media.Color" /> only once, and the accent color changes while an application runs.
///         This provider reads the shade at each lookup.
///     </para>
/// </remarks>
internal sealed class GeometryViewColors : ResourceProvider
{
    /// <inheritdoc />
    public override bool HasResources => true;

    /// <inheritdoc />
    public override bool TryGetResource(object key, ThemeVariant? theme, out object? value)
    {
        value = null;

        return FindShade(key, IsDark(theme)) is { } shade && Owner is { } owner && owner.TryFindResource(shade, theme, out value);
    }

    private static string? FindShade(object key, bool isDark)
    {
        return key switch
        {
            "GeometryViewSurfaceColor" => isDark ? "SystemAccentColorDark1" : "SystemAccentColorLight3",
            "GeometryViewLineColor" => isDark ? "SystemAccentColorLight3" : "SystemAccentColorDark3",
            "GeometryViewXAxisColor" => isDark ? "SystemAccentColorLight3" : "SystemAccentColorDark1",
            "GeometryViewYAxisColor" => isDark ? "SystemAccentColorLight2" : "SystemAccentColorDark2",
            "GeometryViewZAxisColor" => isDark ? "SystemAccentColorLight1" : "SystemAccentColorDark3",
            _ => null
        };
    }

    // An application can declare a variant that inherits the dark theme
    private static bool IsDark(ThemeVariant? theme)
    {
        for (var variant = theme; variant is not null; variant = variant.InheritVariant)
        {
            if (variant == ThemeVariant.Dark)
            {
                return true;
            }
        }

        return false;
    }
}
