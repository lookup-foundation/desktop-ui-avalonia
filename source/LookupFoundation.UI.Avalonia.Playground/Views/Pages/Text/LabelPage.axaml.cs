using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Text;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.Text;

/// <summary>
///     Represents the page with the examples of the label.
/// </summary>
public sealed partial class LabelPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="LabelPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public LabelPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="LabelPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public LabelPage(LabelViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
