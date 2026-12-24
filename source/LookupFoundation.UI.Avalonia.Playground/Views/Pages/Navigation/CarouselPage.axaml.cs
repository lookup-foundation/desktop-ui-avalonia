using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Navigation;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.Navigation;

/// <summary>
///     Represents the page with the examples of the carousel.
/// </summary>
public sealed partial class CarouselPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="CarouselPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public CarouselPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="CarouselPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public CarouselPage(CarouselViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
