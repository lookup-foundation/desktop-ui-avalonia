using Avalonia;
using Avalonia.Styling;
using LookupFoundation.UI.Avalonia.Theme;

namespace LookupFoundation.UI.Avalonia.Playground.Appearance;

/// <summary>
///     Represents the appearance of the running Avalonia application: its requested theme variant and the density of its Fluent 2 theme.
/// </summary>
/// <remarks>The service finds the <see cref="Fluent2Theme" /> in the application styles on the first change of the density.</remarks>
[UsedImplicitly]
internal sealed class AppearanceService : IAppearanceService
{
    /// <summary>
    ///     The theme whose density the service changes, found in the application styles on the first change of the density.
    /// </summary>
    private Fluent2Theme? _theme;

    /// <inheritdoc />
    /// <value><see cref="ThemeVariant.Light" /> before the application starts.</value>
    public ThemeVariant ActualThemeVariant => Application.Current?.ActualThemeVariant ?? ThemeVariant.Light;

    /// <inheritdoc />
    /// <exception cref="InvalidOperationException">No Avalonia application is running.</exception>
    public event EventHandler? ActualThemeVariantChanged
    {
        add => GetApplication().ActualThemeVariantChanged += value;
        remove => GetApplication().ActualThemeVariantChanged -= value;
    }

    /// <inheritdoc />
    /// <exception cref="InvalidOperationException">No application is running.</exception>
    public void SetThemeVariant(ThemeVariant themeVariant)
    {
        ArgumentNullException.ThrowIfNull(themeVariant);

        GetApplication().RequestedThemeVariant = themeVariant;
    }

    /// <inheritdoc />
    /// <exception cref="InvalidOperationException">No application is running, or its styles contain no <see cref="Fluent2Theme" />.</exception>
    public void SetDensity(DensityStyle density)
    {
        _theme ??= FindTheme(GetApplication());
        _theme.DensityStyle = density;
    }

    private static Application GetApplication()
    {
        return Application.Current ?? throw new InvalidOperationException("The playground appearance can be changed only while an Avalonia application is running.");
    }

    private static Fluent2Theme FindTheme(Application application)
    {
        return application.Styles.SelectMany(EnumerateStyles).OfType<Fluent2Theme>().FirstOrDefault()
               ?? throw new InvalidOperationException("The application styles contain no Fluent 2 theme. Include avares://LookupFoundation.UI.Avalonia/Styles/Styles.axaml in the application styles.");
    }

    private static IEnumerable<IStyle> EnumerateStyles(IStyle style)
    {
        yield return style;

        foreach (var child in style.Children.SelectMany(EnumerateStyles))
        {
            yield return child;
        }
    }
}
