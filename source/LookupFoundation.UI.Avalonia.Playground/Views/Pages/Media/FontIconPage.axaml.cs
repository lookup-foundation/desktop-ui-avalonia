using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Media;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.Media;

/// <summary>
///     Represents the page with the examples of the font icon.
/// </summary>
public sealed partial class FontIconPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="FontIconPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public FontIconPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="FontIconPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public FontIconPage(FontIconViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
