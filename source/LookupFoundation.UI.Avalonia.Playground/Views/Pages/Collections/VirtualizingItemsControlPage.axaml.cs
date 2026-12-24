using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Collections;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.Collections;

/// <summary>
///     Represents the page with the examples of the virtualizing items control.
/// </summary>
public sealed partial class VirtualizingItemsControlPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="VirtualizingItemsControlPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public VirtualizingItemsControlPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="VirtualizingItemsControlPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public VirtualizingItemsControlPage(VirtualizingItemsControlViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
