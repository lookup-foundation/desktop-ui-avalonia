using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Media;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.Media;

/// <summary>
///     Represents the page with the examples of the geometry view.
/// </summary>
public sealed partial class GeometryViewPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="GeometryViewPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public GeometryViewPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="GeometryViewPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the options of the examples.</param>
    public GeometryViewPage(GeometryViewViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
