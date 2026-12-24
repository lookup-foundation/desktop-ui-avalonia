using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.BasicInput;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.BasicInput;

/// <summary>
///     Represents the page with the examples of the toggle button.
/// </summary>
public sealed partial class ToggleButtonPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="ToggleButtonPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public ToggleButtonPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="ToggleButtonPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public ToggleButtonPage(ToggleButtonViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
