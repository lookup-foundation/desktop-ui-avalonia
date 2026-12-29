using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Layout;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.Layout;

/// <summary>
///     Represents the page with the examples of the sticky decorator.
/// </summary>
public sealed partial class StickyDecoratorPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="StickyDecoratorPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public StickyDecoratorPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="StickyDecoratorPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public StickyDecoratorPage(StickyDecoratorViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
