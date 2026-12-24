using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Collections;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.Collections;

/// <summary>
///     Represents the page with the examples of the tree view.
/// </summary>
public sealed partial class TreeViewPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="TreeViewPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public TreeViewPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="TreeViewPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public TreeViewPage(TreeViewViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
