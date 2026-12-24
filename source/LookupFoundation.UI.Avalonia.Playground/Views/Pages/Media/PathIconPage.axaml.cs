using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Media;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.Media;

/// <summary>
///     Represents the page with the examples of the path icon.
/// </summary>
public sealed partial class PathIconPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="PathIconPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public PathIconPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="PathIconPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public PathIconPage(PathIconViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
