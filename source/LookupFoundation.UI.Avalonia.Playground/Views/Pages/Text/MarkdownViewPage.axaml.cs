using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Text;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.Text;

/// <summary>
///     Represents the page with the examples of the Markdown view.
/// </summary>
public sealed partial class MarkdownViewPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="MarkdownViewPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public MarkdownViewPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="MarkdownViewPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public MarkdownViewPage(MarkdownViewViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
