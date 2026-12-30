using Avalonia;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Humanizer;
using LookupFoundation.UI.Avalonia.Navigation;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages;

/// <summary>
///     Represents the view model of the home page: the banner with the facts of the library, and a tile for each category of the menu.
/// </summary>
[UsedImplicitly]
public sealed partial class DashboardViewModel : ObservableObject
{
    /// <summary>
    ///     The service that opens the page of a tile.
    /// </summary>
    private readonly INavigationService _navigationService;

    /// <summary>
    ///     Initializes a new instance of the <see cref="DashboardViewModel" /> class.
    /// </summary>
    /// <param name="playground">The view model of the window, which has the title and the menu with the categories.</param>
    /// <param name="navigationService">The service that opens the page of a tile.</param>
    public DashboardViewModel(PlaygroundViewModel playground, INavigationService navigationService)
    {
        _navigationService = navigationService;

        var categories = playground.MenuItems
            .Where(item => item is { HasChildren: true, PageType: not null })
            .ToList();

        Categories = categories.Select(NavigationTile.ForCategory).ToList();
        ControlCount = categories.Sum(category => category.Children.Count(child => child.PageType is not null));
        Title = playground.Title;
    }

    /// <summary>
    ///     Gets the title of the gallery.
    /// </summary>
    public string Title { get; }

    /// <summary>
    ///     Gets the tiles of the categories of the menu that open a page.
    /// </summary>
    public IReadOnlyList<NavigationTile> Categories { get; }

    /// <summary>
    ///     Gets the number of pages the categories of the menu open.
    /// </summary>
    public int ControlCount { get; }

    /// <summary>
    ///     Gets the number of pages with its noun, such as <c>1 control</c> or <c>98 controls</c>.
    /// </summary>
    public string ControlCountText => "control".ToQuantity(ControlCount);

    /// <summary>
    ///     Gets the name and the version of the Avalonia release the playground runs on, such as <c>Avalonia 12.2</c>.
    /// </summary>
    public string FrameworkVersion { get; } = $"Avalonia {typeof(AvaloniaObject).Assembly.GetName().Version?.ToString(2)}";

    [RelayCommand]
    private Task OpenAsync(NavigationTile tile)
    {
        return _navigationService.SetRootAsync(tile.Item);
    }
}
