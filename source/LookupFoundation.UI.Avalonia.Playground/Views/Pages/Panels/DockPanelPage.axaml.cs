using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Panels;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.Panels;

/// <summary>
///     Represents the page with the examples of the dock panel.
/// </summary>
public sealed partial class DockPanelPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="DockPanelPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public DockPanelPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="DockPanelPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public DockPanelPage(DockPanelViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
