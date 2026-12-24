using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Layout;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.Layout;

/// <summary>
///     Represents the page with the examples of the split view.
/// </summary>
public sealed partial class SplitViewPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="SplitViewPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public SplitViewPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="SplitViewPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public SplitViewPage(SplitViewViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
