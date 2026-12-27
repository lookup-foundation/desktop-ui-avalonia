using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.BasicInput;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.BasicInput;

/// <summary>
///     Represents the page with the examples of the segmented control.
/// </summary>
public sealed partial class SegmentedPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="SegmentedPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public SegmentedPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="SegmentedPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public SegmentedPage(SegmentedViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
