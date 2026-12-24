using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Text;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.Text;

/// <summary>
///     Represents the page with the examples of the auto-complete box.
/// </summary>
public sealed partial class AutoCompleteBoxPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="AutoCompleteBoxPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public AutoCompleteBoxPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="AutoCompleteBoxPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public AutoCompleteBoxPage(AutoCompleteBoxViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
