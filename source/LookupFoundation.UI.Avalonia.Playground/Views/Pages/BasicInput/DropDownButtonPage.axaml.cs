using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.BasicInput;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.BasicInput;

/// <summary>
///     Represents the page with the examples of the drop-down button.
/// </summary>
public sealed partial class DropDownButtonPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="DropDownButtonPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public DropDownButtonPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="DropDownButtonPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public DropDownButtonPage(DropDownButtonViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
