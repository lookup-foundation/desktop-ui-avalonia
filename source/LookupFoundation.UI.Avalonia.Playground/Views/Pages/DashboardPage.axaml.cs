using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages;

/// <summary>
///     Represents the home page: a banner with the facts of the library, and a tile for each category of the menu.
/// </summary>
/// <remarks>
///     A consumer selects a different landing page by overriding <see cref="ViewModels.PlaygroundViewModel.HomePage" />.
/// </remarks>
public sealed partial class DashboardPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="DashboardPage" /> class for the Avalonia previewer.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public DashboardPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="DashboardPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that lists the categories and counts their pages.</param>
    public DashboardPage(DashboardViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
