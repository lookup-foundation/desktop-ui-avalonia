using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Scrolling;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.Scrolling;

/// <summary>
///     Represents the page with the examples of the pips pager.
/// </summary>
public sealed partial class PipsPagerPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="PipsPagerPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public PipsPagerPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="PipsPagerPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public PipsPagerPage(PipsPagerViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
