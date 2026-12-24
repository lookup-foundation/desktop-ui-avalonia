using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages;

/// <summary>
///     Represents the page of a menu category: a tile for each of its pages.
/// </summary>
/// <remarks>
///     A category of the menu opens the page when its <see cref="LookupFoundation.UI.Avalonia.Navigation.NavigationItem.PageType" /> is <see cref="CategoryPage" />.
/// </remarks>
public sealed partial class CategoryPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="CategoryPage" /> class for the Avalonia previewer.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public CategoryPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="CategoryPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that lists the pages of the category.</param>
    public CategoryPage(CategoryViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
