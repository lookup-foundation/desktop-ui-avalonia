using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Text;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.Text;

/// <summary>
///     Represents the page with the examples of the numeric up-down.
/// </summary>
public sealed partial class NumericUpDownPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="NumericUpDownPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public NumericUpDownPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="NumericUpDownPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public NumericUpDownPage(NumericUpDownViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
