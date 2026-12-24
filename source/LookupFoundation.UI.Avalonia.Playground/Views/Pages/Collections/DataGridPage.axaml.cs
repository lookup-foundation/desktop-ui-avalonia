using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Collections;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.Collections;

/// <summary>
///     Represents the page with the examples of the data grid.
/// </summary>
public sealed partial class DataGridPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="DataGridPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public DataGridPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="DataGridPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public DataGridPage(DataGridViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
