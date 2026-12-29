using System.Globalization;
using Avalonia.Controls.Notifications;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Humanizer;
using LookupFoundation.UI.Avalonia.Notifications;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.DialogsAndFlyouts;

/// <summary>
///     Represents the view model of the notification card page: the options of the shown notification, the code of each example, and the reports of the clicks and the open notifications.
/// </summary>
/// <param name="notificationService">The service that shows the notifications in the window.</param>
[UsedImplicitly]
public sealed partial class NotificationCardViewModel(INotificationService notificationService) : ObservableObject
{
    /// <summary>
    ///     The notifications that the page shows: the severity, the title, and the message of each.
    /// </summary>
    private static readonly (NotificationType Severity, string Title, string Message)[] SeverityNotifications =
    [
        (NotificationType.Information, "Update available", "A new version is ready to install. Restart to finish the update."),
        (NotificationType.Success, "Changes saved", "All your changes are saved."),
        (NotificationType.Warning, "Upload is slow", "The upload takes longer than usual. You can close the window when it finishes."),
        (NotificationType.Error, "Save failed", "The file is open in another window. Close it there, and then try again."),
        (NotificationType.Warning, "Session expired", "You were signed out after a period of inactivity. Sign in again to continue."),
        (NotificationType.Success, "Export finished", "The report is in your downloads.")
    ];

    /// <summary>
    ///     The number of seconds that an Avalonia <see cref="Notification" /> stays open by default.
    /// </summary>
    private const int DefaultExpirationSeconds = 5;

    /// <summary>
    ///     The number of notifications of the stack example that are still open.
    /// </summary>
    private int _openStackNotifications;

    /// <summary>
    ///     Gets the severities the examples offer.
    /// </summary>
    public IReadOnlyList<NotificationType> Severities { get; } = Enum.GetValues<NotificationType>();

    /// <summary>
    ///     Gets or sets the severity of the notification of the first example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(NotificationCode))]
    public partial NotificationType Type { get; set; } = NotificationType.Information;

    /// <summary>
    ///     Gets or sets the title of the notification of the first example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(NotificationCode))]
    public partial string Title { get; set; } = SeverityNotifications[0].Title;

    /// <summary>
    ///     Gets or sets the message of the notification of the first example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(NotificationCode))]
    public partial string Message { get; set; } = SeverityNotifications[0].Message;

    /// <summary>
    ///     Gets or sets the position of the expiration slider in seconds.
    /// </summary>
    /// <value>Defaults to 5, the expiration of an Avalonia <see cref="Notification" />.</value>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(RoundedExpirationSeconds), nameof(ExpirationLabel), nameof(NotificationCode))]
    public partial double ExpirationSeconds { get; set; } = DefaultExpirationSeconds;

    /// <summary>
    ///     Gets the number of seconds that the notification of the first example is open, with one decimal.
    /// </summary>
    /// <remarks>0 turns off the expiration.</remarks>
    public double RoundedExpirationSeconds => Math.Round(ExpirationSeconds, digits: 1);

    /// <summary>
    ///     Gets the report of the last click on a notification of the first example.
    /// </summary>
    /// <value>An empty string until the first click.</value>
    [ObservableProperty]
    public partial string ClickOutput { get; private set; } = string.Empty;

    /// <summary>
    ///     Gets the report of the open notifications of the stack example.
    /// </summary>
    /// <value>An empty string until the example shows its notifications.</value>
    [ObservableProperty]
    public partial string StackOutput { get; private set; } = string.Empty;

    /// <summary>
    ///     Gets the label of the expiration option with its current value, such as <c>Expiration: 5 seconds</c>.
    /// </summary>
    public string ExpirationLabel => $"Expiration: {"second".ToQuantity(RoundedExpirationSeconds, "0.#")}";

    /// <summary>
    ///     Gets the C# that shows the notification of the first example with the current options.
    /// </summary>
    public string NotificationCode => $"""
        notificationService.Show(new Notification(
            {ToLiteral(Title)},
            {ToLiteral(Message)},{FormatOptionalArguments()}
            onClick: OnNotificationClick));
        """;

    /// <summary>
    ///     Gets the C# that shows the notifications of the stack example.
    /// </summary>
    public string StackCode { get; } = string.Join(separator: '\n', SeverityNotifications.Select(notification => $"notificationService.Show(new Notification({ToLiteral(notification.Title)}, {ToLiteral(notification.Message)}, NotificationType.{notification.Severity}));"));

    [RelayCommand]
    private void ShowNotification()
    {
        var notification = new Notification(Title, Message, Type, TimeSpan.FromSeconds(RoundedExpirationSeconds));
        notification.OnClick = () => ClickOutput = $"Clicked {notification.Title}";

        notificationService.Show(notification);
    }

    [RelayCommand]
    private void ShowStackNotifications()
    {
        foreach (var (severity, title, message) in SeverityNotifications)
        {
            var notification = new Notification(title, message, severity)
            {
                OnClose = () => ReportOpenStackNotifications(-1)
            };

            notificationService.Show(notification);
            ReportOpenStackNotifications(+1);
        }
    }

    private static string ToLiteral(string text)
    {
        return $"\"{text.Replace(@"\", @"\\", StringComparison.Ordinal).Replace("\"", "\\\"", StringComparison.Ordinal)}\"";
    }

    private string FormatOptionalArguments()
    {
        var type = Type == NotificationType.Information ? string.Empty : $"\n    type: NotificationType.{Type},";
        var expiration = RoundedExpirationSeconds > 0
            ? string.Create(CultureInfo.InvariantCulture, $"\n    expiration: TimeSpan.FromSeconds({RoundedExpirationSeconds}),")
            : "\n    expiration: TimeSpan.Zero,";

        return type + expiration;
    }

    private void ReportOpenStackNotifications(int change)
    {
        _openStackNotifications += change;
        StackOutput = $"Open: {"notification".ToQuantity(_openStackNotifications)}";
    }
}
