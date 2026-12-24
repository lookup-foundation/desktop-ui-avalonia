using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Navigation;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.Navigation;

/// <summary>
///     Represents the page with the examples of the drawer page.
/// </summary>
public sealed partial class DrawerPagePage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="DrawerPagePage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public DrawerPagePage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="DrawerPagePage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public DrawerPagePage(DrawerPageViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
