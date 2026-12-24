using Avalonia.Controls;
using Avalonia.Controls.Notifications;
using LookupFoundation.UI.Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Navigation;
using LookupFoundation.UI.Avalonia.Notifications;

namespace LookupFoundation.UI.Avalonia.NativeAot.Views;

/// <summary>
///     Represents the window that shows the controls of the library and the themed stock controls, with one view for each category of the gallery.
/// </summary>
public sealed partial class ControlsWindow : Window
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="ControlsWindow" /> class.
    /// </summary>
    public ControlsWindow()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Opens the popups of the views.
    /// </summary>
    public void OpenPopups()
    {
        BasicInputSection.OpenPopups();
        DateAndTimeSection.OpenPopups();
        DialogsAndFlyoutsSection.OpenPopups();
        MenusAndToolbarsSection.OpenPopups();
        StatusAndInfoSection.OpenPopups();
        TextSection.OpenPopups();
    }

    /// <summary>
    ///     Shows a content dialog and a notification and opens a page through the services of the library.
    /// </summary>
    /// <param name="navigationService">The service that opens a page in the window.</param>
    /// <param name="notificationService">The service that shows a notification in the window.</param>
    /// <param name="contentDialogService">The service that shows the content dialog of the window.</param>
    /// <returns>A task that completes when the page is open.</returns>
    public async Task RunServicesAsync(
        INavigationService navigationService,
        INotificationService notificationService,
        IContentDialogService contentDialogService)
    {
        navigationService.SetHost(NavigationSection.Pages);
        notificationService.SetHost(this);
        contentDialogService.SetHost(DialogsAndFlyoutsSection.DialogHost);

        ShowDialog(contentDialogService);
        notificationService.Show(new Notification("Saved", "The changes are saved.", NotificationType.Success));
        await navigationService.SetRootAsync(typeof(DocumentsPage), "Documents");
    }

    // The task of the dialog completes when a person or the window closes the dialog.
    // An unhandled exception of the dialog stops the application with a non-zero exit code.
    // ReSharper disable once AsyncVoidMethod
    private async void ShowDialog(IContentDialogService contentDialogService)
    {
        var dialog = new ContentDialog
        {
            Title = "Content dialog",
            Content = new TextBlock { Text = "A content dialog covers its host until you close it." },
            PrimaryButtonText = "OK",
            CloseButtonText = "Cancel",
            DefaultButton = ContentDialogButton.Primary
        };

        var result = await contentDialogService.ShowAsync(dialog);
        Title = $"Closed the dialog with {result}";
    }
}
