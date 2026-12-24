using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.BasicInput;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.BasicInput;

/// <summary>
///     Represents the page with the examples of the hyperlink button.
/// </summary>
public sealed partial class HyperlinkButtonPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="HyperlinkButtonPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public HyperlinkButtonPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="HyperlinkButtonPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public HyperlinkButtonPage(HyperlinkButtonViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
