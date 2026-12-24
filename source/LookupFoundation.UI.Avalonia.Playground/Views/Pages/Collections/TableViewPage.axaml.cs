using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Collections;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.Collections;

/// <summary>
///     Represents the page with the examples of the table view.
/// </summary>
public sealed partial class TableViewPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="TableViewPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public TableViewPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="TableViewPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public TableViewPage(TableViewViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
