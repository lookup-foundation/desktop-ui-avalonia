using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Navigation;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.Navigation;

/// <summary>
///     Represents the page with the examples of the navigation anchor.
/// </summary>
public sealed partial class NavigationAnchorPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="NavigationAnchorPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public NavigationAnchorPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="NavigationAnchorPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public NavigationAnchorPage(NavigationAnchorViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
