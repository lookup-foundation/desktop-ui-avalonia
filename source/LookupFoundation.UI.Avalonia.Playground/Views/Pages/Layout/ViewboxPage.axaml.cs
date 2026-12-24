using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Layout;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.Layout;

/// <summary>
///     Represents the page with the examples of the viewbox.
/// </summary>
public sealed partial class ViewboxPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="ViewboxPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public ViewboxPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="ViewboxPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public ViewboxPage(ViewboxViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
