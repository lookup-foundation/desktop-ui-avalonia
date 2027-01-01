using Avalonia.Controls;
using Avalonia.Interactivity;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Layout;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.Layout;

/// <summary>
///     Represents the page with the example of a window.
/// </summary>
public sealed partial class WindowPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="WindowPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public WindowPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="WindowPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public WindowPage(WindowViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }

    private void OnShowBackdropWindowClick(object? sender, RoutedEventArgs eventArgs)
    {
        if (TopLevel.GetTopLevel(this) is not Window owner)
        {
            return;
        }

        var window = new BackdropWindow { DataContext = DataContext };
        window.Show(owner);
    }
}
