using Avalonia.Controls;

namespace LookupFoundation.UI.Avalonia.Navigation;

/// <summary>
///     Determines the side from which a root page that <see cref="INavigationService" /> opens slides in.
/// </summary>
/// <remarks>
///     The page slides in horizontally for 250 ms with the decelerate easing of the design, whatever the <see cref="NavigationPage.PageTransition" /> of the navigation page is.
///     If the navigation page has no transition, the page appears at once.
/// </remarks>
[PublicAPI]
public enum SlideNavigationTransitionEffect
{
    /// <summary>
    ///     Slides the page in from the right.
    /// </summary>
    FromRight,

    /// <summary>
    ///     Slides the page in from the left.
    /// </summary>
    FromLeft
}
