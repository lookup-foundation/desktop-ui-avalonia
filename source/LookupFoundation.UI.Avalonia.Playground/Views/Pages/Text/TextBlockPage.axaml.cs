using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Text;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.Text;

/// <summary>
///     Represents the page with the examples of the text block.
/// </summary>
public sealed partial class TextBlockPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="TextBlockPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public TextBlockPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="TextBlockPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public TextBlockPage(TextBlockViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
