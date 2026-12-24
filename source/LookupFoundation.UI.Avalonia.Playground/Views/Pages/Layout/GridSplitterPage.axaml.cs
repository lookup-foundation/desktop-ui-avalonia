using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Layout;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.Layout;

/// <summary>
///     Represents the page with the examples of the grid splitter.
/// </summary>
public sealed partial class GridSplitterPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="GridSplitterPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public GridSplitterPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="GridSplitterPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public GridSplitterPage(GridSplitterViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
