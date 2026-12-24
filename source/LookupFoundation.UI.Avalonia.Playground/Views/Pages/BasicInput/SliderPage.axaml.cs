using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.BasicInput;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.BasicInput;

/// <summary>
///     Represents the page with the examples of the slider.
/// </summary>
public sealed partial class SliderPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="SliderPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public SliderPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="SliderPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public SliderPage(SliderViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
