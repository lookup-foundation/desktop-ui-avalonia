using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Panels;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.Panels;

/// <summary>
///     Represents the page with the examples of the stack panel.
/// </summary>
public sealed partial class StackPanelPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="StackPanelPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public StackPanelPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="StackPanelPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public StackPanelPage(StackPanelViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
