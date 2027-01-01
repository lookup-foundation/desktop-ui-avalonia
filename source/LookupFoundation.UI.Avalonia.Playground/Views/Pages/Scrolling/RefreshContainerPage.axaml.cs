using Avalonia.Controls;
using Avalonia.Interactivity;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Scrolling;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.Scrolling;

/// <summary>
///     Represents the page with the examples of the refresh container.
/// </summary>
public sealed partial class RefreshContainerPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="RefreshContainerPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public RefreshContainerPage()
    {
        InitializeComponent();
        FilesRefresh.RefreshRequested += OnFilesRefreshRefreshRequested;
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="RefreshContainerPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public RefreshContainerPage(RefreshContainerViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }

    private void OnRefreshButtonClick(object? sender, RoutedEventArgs eventArgs)
    {
        FilesRefresh.RequestRefresh();
    }

    // ReSharper disable once AsyncVoidEventHandlerMethod
    private async void OnFilesRefreshRefreshRequested(object? sender, RefreshRequestedEventArgs eventArgs)
    {
        var deferral = eventArgs.GetDeferral();
        try
        {
            if (DataContext is RefreshContainerViewModel viewModel)
            {
                await viewModel.RefreshAsync(CancellationToken.None);
            }
        }
        finally
        {
            deferral.Complete();
        }
    }
}
