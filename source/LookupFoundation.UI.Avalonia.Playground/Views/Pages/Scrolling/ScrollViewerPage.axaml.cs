using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Scrolling;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.Scrolling;

/// <summary>
///     Represents the page with the examples of the scroll viewer.
/// </summary>
public sealed partial class ScrollViewerPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="ScrollViewerPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public ScrollViewerPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="ScrollViewerPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public ScrollViewerPage(ScrollViewerViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
