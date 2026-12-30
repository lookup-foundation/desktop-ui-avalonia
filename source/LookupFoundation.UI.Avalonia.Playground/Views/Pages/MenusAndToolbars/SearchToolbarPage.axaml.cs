using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.MenusAndToolbars;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.MenusAndToolbars;

/// <summary>
///     Represents the page with the examples of the search toolbar.
/// </summary>
public sealed partial class SearchToolbarPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="SearchToolbarPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public SearchToolbarPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="SearchToolbarPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public SearchToolbarPage(SearchToolbarViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
