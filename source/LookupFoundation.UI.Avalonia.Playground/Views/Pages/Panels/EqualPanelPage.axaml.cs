using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Panels;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.Panels;

/// <summary>
///     Represents the page with the examples of the equal panel.
/// </summary>
public sealed partial class EqualPanelPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="EqualPanelPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public EqualPanelPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="EqualPanelPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public EqualPanelPage(EqualPanelViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
