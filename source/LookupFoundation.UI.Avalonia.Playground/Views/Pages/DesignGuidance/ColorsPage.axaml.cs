using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.DesignGuidance;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.DesignGuidance;

/// <summary>
///     Represents the design-guidance page that lists the brush resources of the theme in groups by purpose.
/// </summary>
public sealed partial class ColorsPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="ColorsPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public ColorsPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="ColorsPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the groups of brushes and the filter.</param>
    public ColorsPage(ColorsViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
