using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.BasicInput;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.BasicInput;

/// <summary>
///     Represents the page with the examples of the toggle switch.
/// </summary>
public sealed partial class ToggleSwitchPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="ToggleSwitchPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public ToggleSwitchPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="ToggleSwitchPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public ToggleSwitchPage(ToggleSwitchViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
