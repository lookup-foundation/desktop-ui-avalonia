using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.StatusAndInfo;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.StatusAndInfo;

/// <summary>
///     Represents the page with the examples of the tooltip.
/// </summary>
public sealed partial class ToolTipPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="ToolTipPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public ToolTipPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="ToolTipPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public ToolTipPage(ToolTipViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
