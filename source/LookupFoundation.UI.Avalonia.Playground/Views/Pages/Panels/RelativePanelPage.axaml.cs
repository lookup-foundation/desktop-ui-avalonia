using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Panels;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.Panels;

/// <summary>
///     Represents the page with the examples of the relative panel.
/// </summary>
public sealed partial class RelativePanelPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="RelativePanelPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public RelativePanelPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="RelativePanelPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public RelativePanelPage(RelativePanelViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
