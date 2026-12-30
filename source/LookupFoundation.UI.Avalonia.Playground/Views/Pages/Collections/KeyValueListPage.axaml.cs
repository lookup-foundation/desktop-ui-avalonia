using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Collections;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.Collections;

/// <summary>
///     Represents the page with the examples of the key value list.
/// </summary>
public sealed partial class KeyValueListPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="KeyValueListPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public KeyValueListPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="KeyValueListPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the options and the items of the examples.</param>
    public KeyValueListPage(KeyValueListViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
