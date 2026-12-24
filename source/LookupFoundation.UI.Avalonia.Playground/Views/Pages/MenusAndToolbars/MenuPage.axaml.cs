using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.MenusAndToolbars;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.MenusAndToolbars;

/// <summary>
///     Represents the page with the examples of the menu.
/// </summary>
public sealed partial class MenuPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="MenuPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public MenuPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="MenuPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the options and the output of the examples.</param>
    public MenuPage(MenuViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
