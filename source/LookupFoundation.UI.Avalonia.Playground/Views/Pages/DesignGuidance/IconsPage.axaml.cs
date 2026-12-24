using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.DesignGuidance;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.DesignGuidance;

/// <summary>
///     Represents the page that lists every Fluent System Icons symbol in the regular or the filled variant.
/// </summary>
public sealed partial class IconsPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="IconsPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public IconsPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="IconsPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the symbols and the search.</param>
    public IconsPage(IconsViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
