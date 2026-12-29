using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Media;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.Media;

/// <summary>
///     Represents the page with the examples of the direction view.
/// </summary>
public sealed partial class DirectionViewPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="DirectionViewPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public DirectionViewPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="DirectionViewPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the options of the examples.</param>
    public DirectionViewPage(DirectionViewViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
