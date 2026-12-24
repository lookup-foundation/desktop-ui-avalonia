using Avalonia.Controls;
using Avalonia.Interactivity;
using LookupFoundation.UI.Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.DialogsAndFlyouts;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.DialogsAndFlyouts;

/// <summary>
///     Represents the page with the examples of the content dialog.
/// </summary>
/// <remarks>A dialog is a control: the page shows the dialogs and reports each close to its view model.</remarks>
public sealed partial class ContentDialogPage : UserControl
{
    /// <summary>
    ///     The service that shows a dialog over the window, or <see langword="null" /> in the Avalonia previewer.
    /// </summary>
    private readonly IContentDialogService? _contentDialogService;

    /// <summary>
    ///     Initializes a new instance of the <see cref="ContentDialogPage" /> class for the Avalonia previewer.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public ContentDialogPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="ContentDialogPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the dialog text and the reports.</param>
    /// <param name="contentDialogService">The service that shows a dialog over the window.</param>
    public ContentDialogPage(ContentDialogViewModel viewModel, IContentDialogService contentDialogService) : this()
    {
        _contentDialogService = contentDialogService;
        DataContext = viewModel;
    }

    // The playground logs an exception that the handler doesn't catch.
    // ReSharper disable once AsyncVoidEventHandlerMethod
    private async void OnShowCommentDialogClick(object? sender, RoutedEventArgs eventArgs)
    {
        if (_contentDialogService is null || DataContext is not ContentDialogViewModel viewModel)
        {
            return;
        }

        var dialog = new CommentDialog { DataContext = viewModel };
        using var autoClose = viewModel.IsAutoCloseEnabled ? new CancellationTokenSource(ContentDialogViewModel.AutoCloseDelay) : null;

        try
        {
            var result = await _contentDialogService.ShowAsync(dialog, autoClose?.Token ?? CancellationToken.None);
            viewModel.ReportCommentDialogClosed(result);
        }
        catch (OperationCanceledException)
        {
            viewModel.ReportCommentDialogTimedOut();
        }
    }

    // The playground logs an exception that the handler doesn't catch.
    // ReSharper disable once AsyncVoidEventHandlerMethod
    private async void OnShowUpdateDialogClick(object? sender, RoutedEventArgs eventArgs)
    {
        if (_contentDialogService is null || DataContext is not ContentDialogViewModel viewModel)
        {
            return;
        }

        var dialog = new ContentDialog
        {
            Title = ContentDialogViewModel.UpdateTitle,
            Content = ContentDialogViewModel.UpdateMessage,
            CloseButtonText = ContentDialogViewModel.CloseButtonLabel
        };

        var result = await _contentDialogService.ShowAsync(dialog);
        viewModel.ReportUpdateDialogClosed(result);
    }

    // The playground logs an exception that the handler doesn't catch.
    // ReSharper disable once AsyncVoidEventHandlerMethod
    private async void OnShowAreaDialogClick(object? sender, RoutedEventArgs eventArgs)
    {
        if (DataContext is not ContentDialogViewModel viewModel)
        {
            return;
        }

        var dialog = new ContentDialog(AreaDialogHost)
        {
            Title = viewModel.Files[0].Name,
            Content = viewModel.Files[0].Details,
            CloseButtonText = ContentDialogViewModel.CloseButtonLabel
        };

        // A second dialog in the same host fails at once.
        // The open dialog stays open.
        try
        {
            var result = await dialog.ShowAsync();
            viewModel.ReportAreaDialogClosed(result);
        }
        catch (InvalidOperationException)
        {
            viewModel.ReportAreaDialogRefused();
        }
    }
}
