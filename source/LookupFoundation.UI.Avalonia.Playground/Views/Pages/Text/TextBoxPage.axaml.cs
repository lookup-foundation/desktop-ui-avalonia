using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Text;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.Text;

/// <summary>
///     Represents the page with the examples of the text box.
/// </summary>
public sealed partial class TextBoxPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="TextBoxPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public TextBoxPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="TextBoxPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public TextBoxPage(TextBoxViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
