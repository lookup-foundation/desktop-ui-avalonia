using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Panels;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.Panels;

/// <summary>
///     Represents the page with the examples of the wrap panel.
/// </summary>
public sealed partial class WrapPanelPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="WrapPanelPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public WrapPanelPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="WrapPanelPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public WrapPanelPage(WrapPanelViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
