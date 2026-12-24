using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.BasicInput;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.BasicInput;

/// <summary>
///     Represents the page with the examples of the radio button.
/// </summary>
public sealed partial class RadioButtonPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="RadioButtonPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public RadioButtonPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="RadioButtonPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public RadioButtonPage(RadioButtonViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
