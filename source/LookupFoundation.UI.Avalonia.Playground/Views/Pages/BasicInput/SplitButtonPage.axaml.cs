using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.BasicInput;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.BasicInput;

/// <summary>
///     Represents the page with the examples of the split button.
/// </summary>
public sealed partial class SplitButtonPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="SplitButtonPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public SplitButtonPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="SplitButtonPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public SplitButtonPage(SplitButtonViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
