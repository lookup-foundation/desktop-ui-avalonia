using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Media;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.Media;

/// <summary>
///     Represents the page with the examples of the point view.
/// </summary>
public sealed partial class PointViewPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="PointViewPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public PointViewPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="PointViewPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the options of the examples.</param>
    public PointViewPage(PointViewViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
