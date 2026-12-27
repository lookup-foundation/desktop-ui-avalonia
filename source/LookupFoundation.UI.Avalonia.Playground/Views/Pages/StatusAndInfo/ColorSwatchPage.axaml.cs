using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.StatusAndInfo;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.StatusAndInfo;

/// <summary>
///     Represents the page with the examples of the color swatch.
/// </summary>
public sealed partial class ColorSwatchPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="ColorSwatchPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public ColorSwatchPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="ColorSwatchPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the options of the examples.</param>
    public ColorSwatchPage(ColorSwatchViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
