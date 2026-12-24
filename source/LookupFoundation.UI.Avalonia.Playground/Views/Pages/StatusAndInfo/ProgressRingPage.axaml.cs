using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.StatusAndInfo;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.StatusAndInfo;

/// <summary>
///     Represents the page with the examples of the progress ring.
/// </summary>
public sealed partial class ProgressRingPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="ProgressRingPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public ProgressRingPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="ProgressRingPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the options of the examples.</param>
    public ProgressRingPage(ProgressRingViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
