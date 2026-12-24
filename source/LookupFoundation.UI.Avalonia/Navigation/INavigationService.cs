using Avalonia.Controls;

namespace LookupFoundation.UI.Avalonia.Navigation;

/// <summary>
///     Defines a contract that opens pages in a <see cref="NavigationPage" />, manages their back stack, and reports the navigation path.
/// </summary>
/// <remarks>
///     A view model opens pages through this contract without a reference to a view.
///     The window that owns the <see cref="NavigationPage" /> passes it to <see cref="SetHost" /> once.
///     Every member runs on the UI thread.
///     If a page fails to build, the operation task fails with the exception.
///     The visible page, <see cref="CurrentItem" />, and <see cref="Breadcrumbs" /> then stay unchanged.
///     The navigation page cancels a navigation when the visible page sets <see cref="NavigatingFromEventArgs.Cancel" /> or when another transition of the navigation page runs.
///     A canceled navigation completes its task and changes nothing.
/// </remarks>
[PublicAPI]
public interface INavigationService
{
    /// <summary>
    ///     Gets a value indicating whether the stack contains a page under the visible one.
    /// </summary>
    /// <remarks>The value changes when <see cref="Navigated" /> is raised.</remarks>
    bool CanGoBack { get; }

    /// <summary>
    ///     Gets the menu entry whose page is the root of the stack.
    /// </summary>
    /// <value><see langword="null" /> when the root page was opened without a menu entry, or before the first navigation.</value>
    NavigationItem? CurrentItem { get; }

    /// <summary>
    ///     Gets the navigation path: the categories of <see cref="CurrentItem" />, followed by the pages of the stack.
    /// </summary>
    IReadOnlyList<NavigationBreadcrumb> Breadcrumbs { get; }

    /// <summary>
    ///     An event that is raised after the visible page, the stack, or <see cref="CurrentItem" /> changes.
    /// </summary>
    /// <remarks>
    ///     <para>
    ///         The event is raised once for each change: a navigation of the service, or a change of the stack that the navigation page makes.
    ///         For example, the navigation page pops a page on Alt+Left.
    ///         Code changes the stack through members of the navigation page, such as <see cref="NavigationPage.PushAsync(Page)" />, <see cref="NavigationPage.InsertPage" />, and <see cref="NavigationPage.RemovePage" />.
    ///         A navigation that changes nothing raises no event, for example <see cref="GoBackAsync" /> when <see cref="CanGoBack" /> is <see langword="false" />, <see cref="GoToAsync" /> with the entry of the visible page, or a canceled navigation.
    ///     </para>
    ///     <para>
    ///         The event is raised when the navigation page shows the new page, at the start of the transition.
    ///         At the event, <see cref="CanGoBack" />, <see cref="CurrentItem" />, and <see cref="Breadcrumbs" /> describe the stack after the navigation.
    ///         The task of the navigation completes after the transition.
    ///     </para>
    /// </remarks>
    event EventHandler? Navigated;

    /// <summary>
    ///     Sets the navigation page that shows the pages.
    /// </summary>
    /// <param name="host">The navigation page of the window.</param>
    /// <exception cref="ArgumentNullException"><paramref name="host" /> is <see langword="null" />.</exception>
    /// <exception cref="InvalidOperationException">A host was set before.</exception>
    void SetHost(NavigationPage host);

    /// <summary>
    ///     Opens the page of a menu entry as the only page of the stack.
    /// </summary>
    /// <param name="item">The menu entry to open.</param>
    /// <returns>A task that represents the asynchronous navigation operation.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="item" /> is <see langword="null" />.</exception>
    /// <exception cref="ArgumentException"><paramref name="item" /> has no <see cref="NavigationItem.PageType" />.</exception>
    /// <exception cref="InvalidOperationException">No host was set, or the page is already in the stack under the visible page.</exception>
    /// <remarks>The task completes when the page is visible or when the navigation page cancels the navigation.</remarks>
    Task SetRootAsync(NavigationItem item);

    /// <summary>
    ///     Opens a page as the only page of the stack.
    /// </summary>
    /// <param name="pageType">The type of the page, resolved through <see cref="INavigationPageFactory" />.</param>
    /// <param name="header">The header of the page in the navigation path.</param>
    /// <param name="parameter">The value the page receives, or <see langword="null" />.</param>
    /// <returns>A task that represents the asynchronous navigation operation.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="pageType" /> or <paramref name="header" /> is <see langword="null" />.</exception>
    /// <exception cref="ArgumentException"><paramref name="header" /> is empty or consists only of white-space characters.</exception>
    /// <exception cref="InvalidOperationException">No host was set, or the page is already in the stack under the visible page.</exception>
    /// <remarks>The task completes when the page is visible or when the navigation page cancels the navigation.</remarks>
    Task SetRootAsync(Type pageType, string header, object? parameter = null);

    /// <summary>
    ///     Opens a page as the only page of the stack and slides it in from the specified side.
    /// </summary>
    /// <param name="pageType">The type of the page, resolved through <see cref="INavigationPageFactory" />.</param>
    /// <param name="header">The header of the page in the navigation path.</param>
    /// <param name="parameter">The value the page receives, or <see langword="null" />.</param>
    /// <param name="effect">The side from which the page slides in.</param>
    /// <returns>A task that represents the asynchronous navigation operation.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="pageType" /> or <paramref name="header" /> is <see langword="null" />.</exception>
    /// <exception cref="ArgumentException"><paramref name="header" /> is empty or consists only of white-space characters.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="effect" /> isn't a value of <see cref="SlideNavigationTransitionEffect" />.</exception>
    /// <exception cref="InvalidOperationException">No host was set, or the page is already in the stack under the visible page.</exception>
    /// <remarks>
    ///     The page slides in horizontally for 250 ms with the decelerate easing of the design, whatever the <see cref="NavigationPage.PageTransition" /> of the navigation page is.
    ///     If the navigation page has no transition, the page appears at once.
    ///     The task completes when the page is visible or when the navigation page cancels the navigation.
    ///     A call names <paramref name="parameter" /> even when it is <see langword="null" />.
    ///     With three arguments, the effect binds to the parameter of <see cref="SetRootAsync(Type, string, object?)" />.
    /// </remarks>
    /// <example>
    ///     <code>
    ///         await navigationService.SetRootAsync(typeof(BrowsePage), "Browse", parameter: null, SlideNavigationTransitionEffect.FromLeft);
    ///     </code>
    /// </example>
    Task SetRootAsync(Type pageType, string header, object? parameter, SlideNavigationTransitionEffect effect);

    /// <summary>
    ///     Opens a page on top of the visible one.
    /// </summary>
    /// <param name="pageType">The type of the page, resolved through <see cref="INavigationPageFactory" />.</param>
    /// <param name="header">The header of the page in the navigation path.</param>
    /// <param name="parameter">The value the page receives, or <see langword="null" />.</param>
    /// <returns>A task that represents the asynchronous navigation operation.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="pageType" /> or <paramref name="header" /> is <see langword="null" />.</exception>
    /// <exception cref="ArgumentException"><paramref name="header" /> is empty or consists only of white-space characters.</exception>
    /// <exception cref="InvalidOperationException">No host was set, or the page is already in the stack.</exception>
    /// <remarks>The task completes when the page is visible or when the navigation page cancels the navigation.</remarks>
    Task PushAsync(Type pageType, string header, object? parameter = null);

    /// <summary>
    ///     Closes the visible page and shows the page under it.
    /// </summary>
    /// <returns>A task that represents the asynchronous navigation operation.</returns>
    /// <exception cref="InvalidOperationException">No host was set.</exception>
    /// <remarks>
    ///     The task completes when the page under it is visible or when the navigation page cancels the navigation.
    ///     If the stack contains no page under the visible one, the task completes at once.
    /// </remarks>
    Task GoBackAsync();

    /// <summary>
    ///     Opens the target of an entry of the navigation path.
    /// </summary>
    /// <param name="breadcrumb">An entry of <see cref="Breadcrumbs" />.</param>
    /// <returns>A task that represents the asynchronous navigation operation.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="breadcrumb" /> is <see langword="null" />.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The <see cref="NavigationBreadcrumb.StackIndex" /> of <paramref name="breadcrumb" /> is negative.</exception>
    /// <exception cref="InvalidOperationException">No host was set, or the page of a category entry is already in the stack under the visible page.</exception>
    /// <remarks>
    ///     A page entry closes the pages above it.
    ///     A category entry opens the page of its menu entry as the root.
    ///     The task completes when the page is visible or when the navigation page cancels the navigation.
    ///     If the entry is not navigable or is the visible page, the task completes at once.
    /// </remarks>
    Task GoToAsync(NavigationBreadcrumb breadcrumb);
}
