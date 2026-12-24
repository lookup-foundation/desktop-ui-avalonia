using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.StatusAndInfo;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.StatusAndInfo;

/// <summary>
///     Represents the page with the examples of the info badge.
/// </summary>
public sealed partial class InfoBadgePage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="InfoBadgePage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public InfoBadgePage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="InfoBadgePage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the options of the examples.</param>
    public InfoBadgePage(InfoBadgeViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
