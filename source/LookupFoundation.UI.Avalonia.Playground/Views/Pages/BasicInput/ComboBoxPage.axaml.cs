using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.BasicInput;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.BasicInput;

/// <summary>
///     Represents the page with the examples of the combo box.
/// </summary>
public sealed partial class ComboBoxPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="ComboBoxPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public ComboBoxPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="ComboBoxPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public ComboBoxPage(ComboBoxViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
