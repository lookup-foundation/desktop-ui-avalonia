using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Layout;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.Layout;

/// <summary>
///     Represents the page with the examples of the property sizer.
/// </summary>
public sealed partial class PropertySizerPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="PropertySizerPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public PropertySizerPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="PropertySizerPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public PropertySizerPage(PropertySizerViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
