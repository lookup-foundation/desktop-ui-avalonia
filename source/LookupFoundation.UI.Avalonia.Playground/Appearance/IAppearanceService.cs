using Avalonia.Styling;
using LookupFoundation.UI.Avalonia.Theme;

namespace LookupFoundation.UI.Avalonia.Playground.Appearance;

/// <summary>
///     Defines a contract that applies the theme variant and the density of the running application.
/// </summary>
/// <remarks>Call every member on the UI thread.</remarks>
[PublicAPI]
public interface IAppearanceService
{
    /// <summary>
    ///     Gets the theme variant the application shows.
    /// </summary>
    ThemeVariant ActualThemeVariant { get; }

    /// <summary>
    ///     An event that is raised when the theme variant that the application shows changes, such as when the operating system switches its theme.
    /// </summary>
    event EventHandler? ActualThemeVariantChanged;

    /// <summary>
    ///     Requests a theme variant for the application.
    /// </summary>
    /// <param name="themeVariant">The theme variant to show, or <see cref="ThemeVariant.Default" /> to follow the operating system.</param>
    void SetThemeVariant(ThemeVariant themeVariant);

    /// <summary>
    ///     Sets the density of every control of the Fluent 2 theme.
    /// </summary>
    /// <param name="density">The density to apply.</param>
    void SetDensity(DensityStyle density);
}
