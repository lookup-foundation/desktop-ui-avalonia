using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.MenusAndToolbars;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.MenusAndToolbars;

/// <summary>
///     Represents the page with the examples of the menu flyout.
/// </summary>
public sealed partial class MenuFlyoutPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="MenuFlyoutPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public MenuFlyoutPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="MenuFlyoutPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the options and the output of the examples.</param>
    public MenuFlyoutPage(MenuFlyoutViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
