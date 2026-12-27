using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Layout;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.Layout;

/// <summary>
///     Represents the page with the examples of the settings group.
/// </summary>
public sealed partial class SettingsGroupPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="SettingsGroupPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public SettingsGroupPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="SettingsGroupPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the options of the examples.</param>
    public SettingsGroupPage(SettingsGroupViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
