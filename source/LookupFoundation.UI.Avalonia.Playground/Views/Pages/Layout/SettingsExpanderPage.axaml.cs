using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Layout;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.Layout;

/// <summary>
///     Represents the page with the examples of the settings expander.
/// </summary>
public sealed partial class SettingsExpanderPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="SettingsExpanderPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public SettingsExpanderPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="SettingsExpanderPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public SettingsExpanderPage(SettingsExpanderViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
