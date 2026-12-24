using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LookupFoundation.UI.Avalonia.Navigation;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages;

/// <summary>
///     Represents the view model of a category page: a tile for each entry of the category.
/// </summary>
/// <param name="navigationService">The service that names the open category and opens the page of a tile.</param>
/// <remarks>The page shows the category of the menu entry that opened it.</remarks>
[UsedImplicitly]
public sealed partial class CategoryViewModel(INavigationService navigationService) : ObservableObject, INavigationAware
{
    /// <summary>
    ///     Gets the tiles of the entries of the category, in the order of the menu.
    /// </summary>
    [ObservableProperty]
    public partial IReadOnlyList<NavigationTile> Tiles { get; private set; } = [];

    /// <inheritdoc />
    public void OnNavigatedTo(object? parameter)
    {
        var category = navigationService.CurrentItem;
        Tiles = category?.Children
            .Where(child => child.PageType is not null)
            .Select(NavigationTile.ForPage)
            .ToList() ?? [];
    }

    [RelayCommand]
    private Task OpenAsync(NavigationTile tile)
    {
        return navigationService.SetRootAsync(tile.Item);
    }
}
