using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Panels;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.Panels;

/// <summary>
///     Represents the page with the examples of the alternating panel.
/// </summary>
public sealed partial class AlternatingPanelPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="AlternatingPanelPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public AlternatingPanelPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="AlternatingPanelPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public AlternatingPanelPage(AlternatingPanelViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
