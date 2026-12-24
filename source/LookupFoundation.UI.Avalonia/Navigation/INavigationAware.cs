namespace LookupFoundation.UI.Avalonia.Navigation;

/// <summary>
///     Defines a contract for the view model of a page that receives the parameter of its navigation.
/// </summary>
/// <remarks>
///     The navigation calls <see cref="OnNavigatedTo" /> each time the page becomes visible.
///     It passes the parameter of the navigation that opened the page, and <see langword="null" /> when the page above it closes.
///     The page receives the call when the navigation page shows it, at the start of the transition of the navigation page.
///     The call precedes the <see cref="INavigationService.Navigated" /> event of the navigation.
/// </remarks>
[PublicAPI]
public interface INavigationAware
{
    /// <summary>
    ///     Receives the parameter of the navigation that showed the page.
    /// </summary>
    /// <param name="parameter">The value passed to the navigation, or <see langword="null" />.</param>
    void OnNavigatedTo(object? parameter);
}
