using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.BasicInput;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.BasicInput;

/// <summary>
///     Represents the page with the examples of the check box.
/// </summary>
public sealed partial class CheckBoxPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="CheckBoxPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public CheckBoxPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="CheckBoxPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public CheckBoxPage(CheckBoxViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
