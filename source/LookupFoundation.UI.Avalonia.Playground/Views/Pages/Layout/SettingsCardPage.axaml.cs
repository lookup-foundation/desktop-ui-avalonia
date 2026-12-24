using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Layout;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.Layout;

/// <summary>
///     Represents the page with the examples of the settings card.
/// </summary>
public sealed partial class SettingsCardPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="SettingsCardPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public SettingsCardPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="SettingsCardPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public SettingsCardPage(SettingsCardViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
