using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LookupFoundation.UI.Avalonia.Navigation;
using LookupFoundation.UI.Avalonia.Playground.Views.Pages;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels;

/// <summary>
///     Represents the navigation menu of the playground, the navigation path, and the search of the window.
/// </summary>
[UsedImplicitly]
public partial class PlaygroundViewModel : ObservableObject
{
    /// <summary>
    ///     The service that opens the pages and reports the navigation path.
    /// </summary>
    private readonly INavigationService _navigationService;

    /// <summary>
    ///     Initializes a new instance of the <see cref="PlaygroundViewModel" /> class.
    /// </summary>
    /// <param name="navigationService">The service that opens the pages.</param>
    public PlaygroundViewModel(INavigationService navigationService)
    {
        _navigationService = navigationService;
        _navigationService.Navigated += OnNavigationServiceNavigated;
    }

    /// <summary>
    ///     Gets the navigation pane, built on first access from <see cref="BuildMenu" />.
    /// </summary>
    public IReadOnlyList<NavigationItem> MenuItems => field ??= BuildMenu();

    /// <summary>
    ///     Gets every menu entry that opens a page: the entries that the search box matches.
    /// </summary>
    public IReadOnlyList<NavigationItem> SearchableItems => field ??= MenuItems
        .SelectMany(item => item.EnumerateTree())
        .Where(item => item.PageType is not null)
        .ToList();

    /// <summary>
    ///     Gets or sets the menu entry of the visible page.
    /// </summary>
    [ObservableProperty]
    public partial NavigationItem? SelectedMenuItem { get; set; }

    /// <summary>
    ///     Gets or sets the entry that the person picked in the search box.
    /// </summary>
    [ObservableProperty]
    public partial NavigationItem? SearchSelection { get; set; }

    /// <summary>
    ///     Gets the navigation path of the visible page.
    /// </summary>
    [ObservableProperty]
    public partial IReadOnlyList<NavigationBreadcrumb> Breadcrumbs { get; private set; } = [];

    /// <summary>
    ///     Gets a value indicating whether the window shows the page header: the navigation path and the description of the visible page.
    /// </summary>
    /// <remarks>
    ///     The home page names the library in its banner.
    ///     The window shows no header above the home page.
    /// </remarks>
    [ObservableProperty]
    public partial bool IsPageHeaderVisible { get; private set; }

    /// <summary>
    ///     Gets the title of the gallery that the window and the home page show.
    /// </summary>
    public virtual string Title => "LookupFoundation UI";

    /// <summary>
    ///     Gets the page that the window and the first entry of the pane open.
    /// </summary>
    public virtual Type HomePage => typeof(DashboardPage);

    /// <summary>
    ///     Builds the items shown in the navigation pane.
    /// </summary>
    /// <returns>The navigation items, grouped into top-level entries and their children.</returns>
    /// <remarks>
    ///     <para>
    ///         The method returns a separate menu list on first access to <see cref="MenuItems" />.
    ///         An override can modify the base list before returning it.
    ///     </para>
    ///     <para>The list must contain a top-level entry whose <see cref="NavigationItem.PageType" /> is <see cref="HomePage" />.</para>
    /// </remarks>
    protected virtual List<NavigationItem> BuildMenu()
    {
        return PlaygroundMenu.Create(HomePage);
    }

    /// <summary>
    ///     Opens the home page.
    /// </summary>
    /// <returns>A task that represents the asynchronous navigation operation.</returns>
    /// <exception cref="InvalidOperationException">No top-level entry of <see cref="MenuItems" /> opens <see cref="HomePage" />.</exception>
    public Task ShowHomePageAsync()
    {
        return _navigationService.SetRootAsync(MenuItems.First(item => item.PageType == HomePage));
    }

    partial void OnSelectedMenuItemChanged(NavigationItem? value)
    {
        if (value?.PageType is not null && value != _navigationService.CurrentItem)
        {
            OpenMenuItemCommand.Execute(value);
        }
    }

    partial void OnSearchSelectionChanged(NavigationItem? value)
    {
        if (value is null)
        {
            return;
        }

        SelectedMenuItem = value;
        SearchSelection = null;
    }

    private void OnNavigationServiceNavigated(object? sender, EventArgs eventArgs)
    {
        Breadcrumbs = _navigationService.Breadcrumbs;
        IsPageHeaderVisible = Breadcrumbs.Count > 0 && _navigationService.CurrentItem?.PageType != HomePage;
        SelectedMenuItem = _navigationService.CurrentItem;
    }

    /// <summary>
    ///     Opens the page of a menu entry.
    /// </summary>
    /// <remarks>
    ///     If the page fails to open or the navigation page cancels the navigation, the menu selects the entry of the visible page again.
    ///     An exception propagates.
    /// </remarks>
    [RelayCommand]
    private async Task OpenMenuItemAsync(NavigationItem item)
    {
        try
        {
            await _navigationService.SetRootAsync(item);
        }
        finally
        {
            SelectedMenuItem = _navigationService.CurrentItem;
        }
    }

    [RelayCommand]
    private Task GoToBreadcrumbAsync(NavigationBreadcrumb breadcrumb)
    {
        return _navigationService.GoToAsync(breadcrumb);
    }
}
