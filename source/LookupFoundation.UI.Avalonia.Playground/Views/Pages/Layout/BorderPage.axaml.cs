using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Layout;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.Layout;

/// <summary>
///     Represents the page with the examples of the border.
/// </summary>
public sealed partial class BorderPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="BorderPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public BorderPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="BorderPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public BorderPage(BorderViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
