using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Media;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.Media;

/// <summary>
///     Represents the page with the examples of the outline view.
/// </summary>
public sealed partial class OutlineViewPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="OutlineViewPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public OutlineViewPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="OutlineViewPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the options of the examples.</param>
    public OutlineViewPage(OutlineViewViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
