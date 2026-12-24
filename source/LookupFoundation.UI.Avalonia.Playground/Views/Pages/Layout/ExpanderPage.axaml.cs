using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Layout;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.Layout;

/// <summary>
///     Represents the page with the examples of the expander.
/// </summary>
public sealed partial class ExpanderPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="ExpanderPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public ExpanderPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="ExpanderPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public ExpanderPage(ExpanderViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
