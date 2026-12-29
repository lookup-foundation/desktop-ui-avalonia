using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Media;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.Media;

/// <summary>
///     Represents the page with the examples of the sheet view.
/// </summary>
public sealed partial class SheetViewPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="SheetViewPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public SheetViewPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="SheetViewPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the options of the examples.</param>
    public SheetViewPage(SheetViewViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
