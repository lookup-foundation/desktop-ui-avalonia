using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.StatusAndInfo;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.StatusAndInfo;

/// <summary>
///     Represents the page with the examples of the info bar.
/// </summary>
/// <remarks>The page passes the close reason from the closed event of the first example to the view model.</remarks>
public sealed partial class InfoBarPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="InfoBarPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public InfoBarPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="InfoBarPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the options of the examples.</param>
    public InfoBarPage(InfoBarViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }

    private void OnInfoBarClosed(object? sender, InfoBarClosedEventArgs eventArgs)
    {
        (DataContext as InfoBarViewModel)?.ReportClose(eventArgs.Reason);
    }
}
