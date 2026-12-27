using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.StatusAndInfo;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.StatusAndInfo;

/// <summary>
///     Represents the page with the examples of the empty state.
/// </summary>
public sealed partial class EmptyStatePage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="EmptyStatePage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public EmptyStatePage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="EmptyStatePage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the options of the examples.</param>
    public EmptyStatePage(EmptyStateViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
