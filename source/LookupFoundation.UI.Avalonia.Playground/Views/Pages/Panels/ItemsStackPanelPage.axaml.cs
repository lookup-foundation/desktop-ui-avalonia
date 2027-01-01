using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Panels;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.Panels;

/// <summary>
///     Represents the page with the examples of the items stack panel.
/// </summary>
public sealed partial class ItemsStackPanelPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="ItemsStackPanelPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public ItemsStackPanelPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="ItemsStackPanelPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public ItemsStackPanelPage(ItemsStackPanelViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
