using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Navigation;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.Navigation;

/// <summary>
///     Represents the page with the examples of the transitioning content control.
/// </summary>
public sealed partial class TransitioningContentControlPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="TransitioningContentControlPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public TransitioningContentControlPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="TransitioningContentControlPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public TransitioningContentControlPage(TransitioningContentControlViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
