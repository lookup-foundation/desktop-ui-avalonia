using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Layout;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.Layout;

/// <summary>
///     Represents the page with the examples of the separator.
/// </summary>
public sealed partial class SeparatorPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="SeparatorPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public SeparatorPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="SeparatorPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public SeparatorPage(SeparatorViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
