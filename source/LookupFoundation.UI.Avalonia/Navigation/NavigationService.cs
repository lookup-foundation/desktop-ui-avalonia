using Avalonia;
using Avalonia.Animation;
using Avalonia.Animation.Easings;
using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Hosting;

namespace LookupFoundation.UI.Avalonia.Navigation;

/// <summary>
///     Represents the navigation between the pages of a <see cref="NavigationPage" />.
/// </summary>
/// <param name="pageFactory">The factory that creates the pages.</param>
/// <remarks>
///     <para>
///         Operations run one at a time: an operation that starts during another waits for it to complete.
///         The navigation page ignores a request that arrives during a transition.
///         The service runs the waiting request after the transition.
///     </para>
///     <para>
///         A push runs the <see cref="NavigationPage.PageTransition" /> of the navigation page forward.
///         In the theme of the library, the page drills in.
///         A return to a page under the visible one runs the transition backward.
///         A new root page slides in horizontally for 250 ms with the decelerate easing of the design.
///         The service doesn't run the transition of the navigation page for a new root page.
///         When the menu lists the new root entry before the current one, the new root page slides in from the left.
///         Otherwise, the page slides in from the right.
///         The menu order is known only for two entries under one top-level entry.
///         A page that a caller opens as the root by its type slides in from the side that <see cref="SlideNavigationTransitionEffect" /> names.
///         To show every page without a transition, the root pages included, set <see cref="NavigationPage.PageTransition" /> to <see langword="null" />.
///     </para>
///     <para>
///         The service raises <see cref="Navigated" /> when the navigation page shows the new page, at the start of the transition.
///         The view model of the page receives <see cref="INavigationAware.OnNavigatedTo" /> before the event.
///         At the event, <see cref="CanGoBack" />, <see cref="CurrentItem" />, and <see cref="Breadcrumbs" /> describe the stack after the navigation.
///         The task of the navigation completes after the transition.
///     </para>
/// </remarks>
public sealed class NavigationService(INavigationPageFactory pageFactory) : INavigationService, IDisposable
{
    /// <summary>
    ///     The name of the service in an exception message.
    /// </summary>
    private const string ServiceName = "navigation service";

    /// <summary>
    ///     The slide of a new root page from the right, for 250 ms with the decelerate easing of the design.
    /// </summary>
    private static readonly IPageTransition SlideFromRight = new PageSlide(TimeSpan.FromMilliseconds(250))
    {
        SlideInEasing = new SplineEasing(x1: 0, y1: 0, x2: 0, y2: 1),
        SlideOutEasing = new SplineEasing(x1: 0, y1: 0, x2: 0, y2: 1)
    };

    /// <summary>
    ///     The slide of a new root page from the left.
    /// </summary>
    private static readonly IPageTransition SlideFromLeft = new ReversedPageTransition(SlideFromRight);

    /// <summary>
    ///     The lock that runs the navigation operations one at a time.
    /// </summary>
    private readonly SemaphoreSlim _operationLock = new(initialCount: 1, maxCount: 1);

    /// <summary>
    ///     The navigation page that shows the pages, or <see langword="null" /> until <see cref="SetHost" /> sets one.
    /// </summary>
    private NavigationPage? _host;

    /// <summary>
    ///     The stack after the navigation of the last <see cref="Navigated" /> event: the pages that <see cref="Breadcrumbs" /> lists.
    /// </summary>
    private Page[] _navigatedStack = [];

    /// <summary>
    ///     The value of <see cref="CurrentItem" /> at the last <see cref="Navigated" /> event.
    /// </summary>
    private NavigationItem? _navigatedItem;

    /// <summary>
    ///     The page that a push or a new root opens, the parameter of its navigation, and whether the page replaces the stack, until the navigation page shows the page.
    /// </summary>
    private (Page Page, object? Parameter, bool IsRoot)? _openingNavigation;

    /// <summary>
    ///     The page that received the parameter of its navigation when the navigation page showed it, until the navigation page sends the navigation to the page.
    /// </summary>
    private Page? _shownPage;

    /// <inheritdoc />
    public void Dispose()
    {
        _host?.PropertyChanged -= OnHostPropertyChanged;
        _host?.PageInserted -= OnHostPageInserted;
        _host?.PageRemoved -= OnHostPageRemoved;
        _operationLock.Dispose();
    }

    /// <inheritdoc />
    public bool CanGoBack => _navigatedStack.Length > 1;

    /// <inheritdoc />
    public NavigationItem? CurrentItem { get; private set; }

    /// <inheritdoc />
    public IReadOnlyList<NavigationBreadcrumb> Breadcrumbs { get; private set; } = [];

    /// <inheritdoc />
    public event EventHandler? Navigated;

    /// <inheritdoc />
    public void SetHost(NavigationPage host)
    {
        ArgumentNullException.ThrowIfNull(host);

        if (_host is not null)
        {
            throw HostExceptions.CreateHostAlreadySet(ServiceName);
        }

        _host = host;
        _host.PropertyChanged += OnHostPropertyChanged;
        _host.PageInserted += OnHostPageInserted;
        _host.PageRemoved += OnHostPageRemoved;
    }

    /// <inheritdoc />
    /// <exception cref="ObjectDisposedException">The service is disposed.</exception>
    public Task SetRootAsync(NavigationItem item)
    {
        ArgumentNullException.ThrowIfNull(item);

        if (item.PageType is null)
        {
            throw new ArgumentException($"The menu entry '{item.Header}' opens no page. Set the PageType of the entry, and then try again.", nameof(item));
        }

        return SetRootAsync(item, item.PageType, item.Header, item.Parameter, effect: null);
    }

    /// <inheritdoc />
    /// <exception cref="ObjectDisposedException">The service is disposed.</exception>
    public Task SetRootAsync(Type pageType, string header, object? parameter = null)
    {
        ArgumentNullException.ThrowIfNull(pageType);
        ArgumentException.ThrowIfNullOrWhiteSpace(header);

        return SetRootAsync(item: null, pageType, header, parameter, SlideNavigationTransitionEffect.FromRight);
    }

    /// <inheritdoc />
    /// <exception cref="ObjectDisposedException">The service is disposed.</exception>
    public Task SetRootAsync(Type pageType, string header, object? parameter, SlideNavigationTransitionEffect effect)
    {
        ArgumentNullException.ThrowIfNull(pageType);
        ArgumentException.ThrowIfNullOrWhiteSpace(header);

        if (effect is not (SlideNavigationTransitionEffect.FromRight or SlideNavigationTransitionEffect.FromLeft))
        {
            throw new ArgumentOutOfRangeException(nameof(effect), effect, "The slide effect isn't a value of SlideNavigationTransitionEffect. Pass FromRight or FromLeft, and then try again.");
        }

        return SetRootAsync(item: null, pageType, header, parameter, effect);
    }

    /// <inheritdoc />
    /// <exception cref="ObjectDisposedException">The service is disposed.</exception>
    public async Task PushAsync(Type pageType, string header, object? parameter = null)
    {
        ArgumentNullException.ThrowIfNull(pageType);
        ArgumentException.ThrowIfNullOrWhiteSpace(header);

        await RunAsync(async host =>
        {
            var page = CreatePage(host, pageType, header);
            _openingNavigation = (page, parameter, IsRoot: false);
            try
            {
                await host.PushAsync(page, host.PageTransition, parameter);
            }
            finally
            {
                _openingNavigation = null;
                if (!ReferenceEquals(host.CurrentPage, page))
                {
                    DetachPage(page);
                }
            }
        });
    }

    /// <inheritdoc />
    /// <exception cref="ObjectDisposedException">The service is disposed.</exception>
    public async Task GoBackAsync()
    {
        await RunAsync(async host =>
        {
            if (host.CanGoBack)
            {
                await host.PopAsync();
            }
        });
    }

    /// <inheritdoc />
    /// <exception cref="ObjectDisposedException">The service is disposed.</exception>
    public async Task GoToAsync(NavigationBreadcrumb breadcrumb)
    {
        ArgumentNullException.ThrowIfNull(breadcrumb);

        if (breadcrumb.StackIndex is { } stackIndex)
        {
            await RunAsync(async host =>
            {
                var stack = host.NavigationStack;
                if (stackIndex < stack.Count - 1)
                {
                    await host.PopToPageAsync(stack[stackIndex]);
                }
            });

            return;
        }

        if (breadcrumb.Item is { PageType: not null } item)
        {
            await SetRootAsync(item);
        }
    }

    /// <summary>
    ///     Opens a page as the only page of the stack.
    /// </summary>
    /// <param name="item">The menu entry of the page, or <see langword="null" /> for a page that the caller opens by its type.</param>
    /// <param name="pageType">The type of the page.</param>
    /// <param name="header">The header of the page.</param>
    /// <param name="parameter">The value the page receives.</param>
    /// <param name="effect">The side from which the page slides in, or <see langword="null" /> for the side of <paramref name="item" /> in the menu order.</param>
    private async Task SetRootAsync(NavigationItem? item, Type pageType, string header, object? parameter, SlideNavigationTransitionEffect? effect)
    {
        await RunAsync(async host =>
        {
            var replacedPages = host.NavigationStack.ToList();
            var rootPage = CreatePage(host, pageType, header);
            var previousItem = CurrentItem;
            var transition = GetRootTransition(host.PageTransition, effect ?? GetMenuOrderEffect(previousItem, item));

            // The view model of the page reads the menu entry when the page receives the navigation.
            CurrentItem = item;
            _openingNavigation = (rootPage, parameter, IsRoot: true);
            try
            {
                await host.ReplaceAsync(rootPage, transition, parameter);
            }
            finally
            {
                _openingNavigation = null;
                if (!ReferenceEquals(host.CurrentPage, rootPage))
                {
                    CurrentItem = previousItem;
                    DetachPage(rootPage);
                }
            }

            if (!ReferenceEquals(host.CurrentPage, rootPage))
            {
                return;
            }

            foreach (var page in replacedPages.SkipLast(1))
            {
                host.RemovePage(page);
            }
        });
    }

    /// <summary>
    ///     Gets the side from which the root page of a menu entry slides in when it replaces the root page of the current entry.
    /// </summary>
    /// <param name="currentItem">The menu entry of the current root page.</param>
    /// <param name="item">The menu entry of the new root page.</param>
    /// <returns>
    ///     <see cref="SlideNavigationTransitionEffect.FromLeft" /> when the menu lists <paramref name="item" /> before <paramref name="currentItem" /> under one top-level entry; otherwise, <see cref="SlideNavigationTransitionEffect.FromRight" />.
    /// </returns>
    private static SlideNavigationTransitionEffect GetMenuOrderEffect(NavigationItem? currentItem, NavigationItem? item)
    {
        if (currentItem is null || item is null)
        {
            return SlideNavigationTransitionEffect.FromRight;
        }

        var topLevelItem = GetTopLevelItem(item);
        if (!ReferenceEquals(topLevelItem, GetTopLevelItem(currentItem)))
        {
            return SlideNavigationTransitionEffect.FromRight;
        }

        var menuOrder = topLevelItem.EnumerateTree().ToList();

        return menuOrder.IndexOf(item) < menuOrder.IndexOf(currentItem) ? SlideNavigationTransitionEffect.FromLeft : SlideNavigationTransitionEffect.FromRight;
    }

    /// <summary>
    ///     Gets the slide of a new root page from the side of a slide effect.
    /// </summary>
    /// <param name="hostTransition">The transition of the navigation page, or <see langword="null" /> when the navigation page has none.</param>
    /// <param name="effect">The side from which the page slides in.</param>
    /// <returns>The slide, or <see langword="null" /> when <paramref name="hostTransition" /> is <see langword="null" />.</returns>
    private static IPageTransition? GetRootTransition(IPageTransition? hostTransition, SlideNavigationTransitionEffect effect)
    {
        if (hostTransition is null)
        {
            return null;
        }

        return effect == SlideNavigationTransitionEffect.FromLeft ? SlideFromLeft : SlideFromRight;
    }

    private static NavigationItem GetTopLevelItem(NavigationItem item)
    {
        var topLevelItem = item;
        while (topLevelItem.Parent is not null)
        {
            topLevelItem = topLevelItem.Parent;
        }

        return topLevelItem;
    }

    private async Task RunAsync(Func<NavigationPage, Task> operation)
    {
        var host = _host ?? throw HostExceptions.CreateHostNotSet(ServiceName, "navigation page");

        await _operationLock.WaitAsync();
        try
        {
            await operation(host);
        }
        finally
        {
            _operationLock.Release();
        }

        RaiseNavigatedIfChanged(host.NavigationStack);
    }

    private Page CreatePage(NavigationPage host, Type pageType, string header)
    {
        var content = pageFactory.Create(pageType);
        var existingPage = content as Page ?? content.Parent as ContentPage;
        if (existingPage is not null && host.NavigationStack.Contains(existingPage))
        {
            // A page registered with the lifetime of its window returns the same page or control on each navigation.
            // The visible page shows it again with the handlers that the service attached when the page entered the stack.
            if (ReferenceEquals(existingPage, host.CurrentPage))
            {
                return existingPage;
            }

            throw new InvalidOperationException(
                $"The page '{pageType.FullName}' is already in the navigation stack. Register the page as transient to open it twice in one stack.");
        }

        if (content is not Page && content.Parent is ContentPage previousPage)
        {
            // The control can belong to one page at a time.
            // A page removed from the stack releases it.
            previousPage.Content = null;
        }

        var page = content as Page ?? new ContentPage
        {
            Content = content
        };

        page.Header ??= header;
        NavigationPage.SetHasNavigationBar(page, value: false);
        page.NavigatedTo += OnPageNavigatedTo;
        page.NavigatedFrom += OnPageNavigatedFrom;

        return page;
    }

    /// <remarks>
    ///     The navigation page shows the page of a navigation when it starts the transition and sends the navigation to the page after the transition.
    ///     A pop has no parameter.
    ///     At the event, a new root page is the only page of the stack: the service removes the pages under it after the transition.
    /// </remarks>
    private void OnHostPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs eventArgs)
    {
        if (eventArgs.Property != Page.CurrentPageProperty)
        {
            return;
        }

        var stack = ((NavigationPage)sender!).NavigationStack;
        if (_openingNavigation is { } navigation && ReferenceEquals(eventArgs.NewValue, navigation.Page))
        {
            _openingNavigation = null;
            _shownPage = navigation.Page;
            PassParameter(navigation.Page, navigation.Parameter);
            if (navigation.IsRoot)
            {
                stack = [navigation.Page];
            }
        }
        else if (eventArgs.NewValue is Page page && _navigatedStack.Contains(page))
        {
            _shownPage = page;
            PassParameter(page, parameter: null);
        }

        RaiseNavigatedIfChanged(stack);
    }

    private void OnPageNavigatedTo(object? sender, NavigatedToEventArgs eventArgs)
    {
        var page = (Page)sender!;
        if (ReferenceEquals(page, _shownPage))
        {
            _shownPage = null;
            return;
        }

        PassParameter(page, eventArgs.Parameter);
    }

    private static void PassParameter(Page page, object? parameter)
    {
        var dataContext = page is ContentPage { Content: Control content } ? content.DataContext : page.DataContext;

        if (dataContext is INavigationAware navigationAware)
        {
            navigationAware.OnNavigatedTo(parameter);
        }
    }

    private void OnPageNavigatedFrom(object? sender, NavigatedFromEventArgs eventArgs)
    {
        var page = (Page)sender!;
        if (page.Navigation is null)
        {
            DetachPage(page);
        }
    }

    private void OnHostPageInserted(object? sender, PageInsertedEventArgs eventArgs)
    {
        RaiseNavigatedIfChanged(((NavigationPage)sender!).NavigationStack);
    }

    /// <remarks>
    ///     <para>
    ///         When the navigation page removes a page from under the visible one, <see cref="Page.Navigation" /> of the page is still set at <see cref="Page.NavigatedFrom" />.
    ///     </para>
    ///     <para>
    ///         The service removes the pages under a new root page after the transition.
    ///         The last <see cref="Navigated" /> event lists the stack without them.
    ///     </para>
    /// </remarks>
    private void OnHostPageRemoved(object? sender, PageRemovedEventArgs eventArgs)
    {
        DetachPage(eventArgs.Page);
        if (_navigatedStack.Contains(eventArgs.Page))
        {
            RaiseNavigatedIfChanged(((NavigationPage)sender!).NavigationStack);
        }
    }

    /// <summary>
    ///     Removes the handlers of the service from a page that leaves the stack or that the navigation page didn't show.
    /// </summary>
    private void DetachPage(Page page)
    {
        page.NavigatedTo -= OnPageNavigatedTo;
        page.NavigatedFrom -= OnPageNavigatedFrom;
    }

    /// <summary>
    ///     Updates <see cref="Breadcrumbs" /> and raises <see cref="Navigated" /> if the stack or <see cref="CurrentItem" /> differs from the last event.
    /// </summary>
    /// <param name="stack">The stack of the navigation page after the navigation.</param>
    private void RaiseNavigatedIfChanged(IReadOnlyList<Page> stack)
    {
        if (ReferenceEquals(CurrentItem, _navigatedItem) && stack.SequenceEqual(_navigatedStack))
        {
            return;
        }

        _navigatedStack = [.. stack];
        _navigatedItem = CurrentItem;
        Breadcrumbs = BuildBreadcrumbs(_navigatedStack);
        Navigated?.Invoke(this, EventArgs.Empty);
    }

    private List<NavigationBreadcrumb> BuildBreadcrumbs(IReadOnlyList<Page> stack)
    {
        var breadcrumbs = new List<NavigationBreadcrumb>();

        for (var category = CurrentItem?.Parent; category is not null; category = category.Parent)
        {
            breadcrumbs.Insert(index: 0, new NavigationBreadcrumb(category.Header, Item: category));
        }

        for (var index = 0; index < stack.Count; index++)
        {
            breadcrumbs.Add(new NavigationBreadcrumb(stack[index].Header?.ToString() ?? string.Empty, index));
        }

        return breadcrumbs;
    }

    /// <summary>
    ///     Represents a page transition that runs another transition in the opposite direction.
    /// </summary>
    /// <param name="transition">The transition to reverse.</param>
    private sealed class ReversedPageTransition(IPageTransition transition) : IPageTransition
    {
        /// <inheritdoc />
        public Task Start(Visual? from, Visual? to, bool forward, CancellationToken cancellationToken)
        {
            return transition.Start(from, to, !forward, cancellationToken);
        }
    }
}
