using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.StatusAndInfo;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.StatusAndInfo;

/// <summary>
///     Represents the page with the examples of the skeleton.
/// </summary>
public sealed partial class SkeletonPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="SkeletonPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public SkeletonPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="SkeletonPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the options of the examples.</param>
    public SkeletonPage(SkeletonViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
