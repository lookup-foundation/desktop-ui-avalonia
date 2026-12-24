using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Navigation;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.Navigation;

/// <summary>
///     Represents the page with the examples of the carousel page.
/// </summary>
public sealed partial class CarouselPagePage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="CarouselPagePage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public CarouselPagePage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="CarouselPagePage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public CarouselPagePage(CarouselPageViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
