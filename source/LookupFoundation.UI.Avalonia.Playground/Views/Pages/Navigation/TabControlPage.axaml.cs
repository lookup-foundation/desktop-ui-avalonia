using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Navigation;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.Navigation;

/// <summary>
///     Represents the page with the examples of the tab control.
/// </summary>
public sealed partial class TabControlPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="TabControlPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public TabControlPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="TabControlPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the options and the output of the examples.</param>
    public TabControlPage(TabControlViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
