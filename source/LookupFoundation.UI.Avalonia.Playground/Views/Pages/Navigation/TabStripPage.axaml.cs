using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Navigation;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.Navigation;

/// <summary>
///     Represents the page with the examples of the tab strip.
/// </summary>
public sealed partial class TabStripPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="TabStripPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public TabStripPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="TabStripPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public TabStripPage(TabStripViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
