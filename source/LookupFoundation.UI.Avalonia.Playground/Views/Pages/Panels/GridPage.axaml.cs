using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Panels;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.Panels;

/// <summary>
///     Represents the page with the examples of the grid.
/// </summary>
public sealed partial class GridPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="GridPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public GridPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="GridPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public GridPage(GridViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
