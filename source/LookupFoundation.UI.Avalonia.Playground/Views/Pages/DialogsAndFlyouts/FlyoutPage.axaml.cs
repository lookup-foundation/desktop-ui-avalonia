using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.DialogsAndFlyouts;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.DialogsAndFlyouts;

/// <summary>
///     Represents the page with the examples of the flyout.
/// </summary>
public sealed partial class FlyoutPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="FlyoutPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public FlyoutPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="FlyoutPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public FlyoutPage(FlyoutViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
