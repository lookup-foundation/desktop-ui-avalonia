using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Media;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.Media;

/// <summary>
///     Represents the page with the examples of the image icon.
/// </summary>
public sealed partial class ImageIconPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="ImageIconPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public ImageIconPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="ImageIconPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public ImageIconPage(ImageIconViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
