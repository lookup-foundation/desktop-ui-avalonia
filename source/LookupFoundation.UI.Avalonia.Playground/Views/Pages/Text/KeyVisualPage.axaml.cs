using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Text;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.Text;

/// <summary>
///     Represents the page with the examples and the states of the key visual.
/// </summary>
public sealed partial class KeyVisualPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="KeyVisualPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public KeyVisualPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="KeyVisualPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the options of the examples.</param>
    public KeyVisualPage(KeyVisualViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
