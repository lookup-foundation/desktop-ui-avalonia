using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Media;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.Media;

/// <summary>
///     Represents the page with the examples of the image.
/// </summary>
public sealed partial class ImagePage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="ImagePage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public ImagePage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="ImagePage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public ImagePage(ImageViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
