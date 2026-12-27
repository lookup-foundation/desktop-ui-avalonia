using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.BasicInput;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.BasicInput;

/// <summary>
///     Represents the page with the examples of the color picker.
/// </summary>
public sealed partial class ColorPickerPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="ColorPickerPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public ColorPickerPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="ColorPickerPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public ColorPickerPage(ColorPickerViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
