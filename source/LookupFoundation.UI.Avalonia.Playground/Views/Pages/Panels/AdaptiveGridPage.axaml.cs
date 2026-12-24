using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Panels;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.Panels;

/// <summary>
///     Represents the page with the examples of the adaptive grid.
/// </summary>
public sealed partial class AdaptiveGridPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="AdaptiveGridPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public AdaptiveGridPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="AdaptiveGridPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public AdaptiveGridPage(AdaptiveGridViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
