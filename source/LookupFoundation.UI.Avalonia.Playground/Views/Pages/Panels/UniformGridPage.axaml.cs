using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Panels;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.Panels;

/// <summary>
///     Represents the page with the examples of the uniform grid.
/// </summary>
public sealed partial class UniformGridPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="UniformGridPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public UniformGridPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="UniformGridPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public UniformGridPage(UniformGridViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
