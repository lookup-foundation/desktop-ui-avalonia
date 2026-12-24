using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Navigation;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.Navigation;

/// <summary>
///     Represents the page with the examples of the tabbed page.
/// </summary>
public sealed partial class TabbedPagePage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="TabbedPagePage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public TabbedPagePage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="TabbedPagePage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public TabbedPagePage(TabbedPageViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
