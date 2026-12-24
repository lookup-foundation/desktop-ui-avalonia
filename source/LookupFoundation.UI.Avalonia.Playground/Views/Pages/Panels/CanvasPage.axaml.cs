using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Panels;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.Panels;

/// <summary>
///     Represents the page with the examples of the canvas.
/// </summary>
public sealed partial class CanvasPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="CanvasPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public CanvasPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="CanvasPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public CanvasPage(CanvasViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
