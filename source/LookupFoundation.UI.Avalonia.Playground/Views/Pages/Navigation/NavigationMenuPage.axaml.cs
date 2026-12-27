using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Navigation;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.Navigation;

/// <summary>
///     Represents the page with the examples of the navigation menu.
/// </summary>
public sealed partial class NavigationMenuPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="NavigationMenuPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public NavigationMenuPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="NavigationMenuPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public NavigationMenuPage(NavigationMenuViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
