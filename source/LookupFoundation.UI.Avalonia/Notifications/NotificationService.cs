using Avalonia.Controls;
using Avalonia.Controls.Notifications;
using Avalonia.Controls.Primitives;
using Avalonia.Threading;
using LookupFoundation.UI.Avalonia.Hosting;

namespace LookupFoundation.UI.Avalonia.Notifications;

/// <summary>
///     Represents a service that shows transient notifications in a <see cref="WindowNotificationManager" /> that it installs in the adorner layer of the host window.
/// </summary>
/// <param name="timeProvider">The clock that measures the expiration of a notification.</param>
/// <remarks>
///     The position and the maximum number of visible notifications come from the theme of <see cref="WindowNotificationManager" />.
///     The service posts a call from a background thread to the UI thread.
///     A notification shown before the window opens waits until the manager applies its template.
///     Only the newest <see cref="WindowNotificationManager.MaxItems" /> notifications wait.
/// </remarks>
[PublicAPI]
public sealed class NotificationService(TimeProvider timeProvider) : INotificationService
{
    /// <summary>
    ///     The name of the service in an exception message.
    /// </summary>
    private const string ServiceName = "notification service";

    /// <summary>
    ///     The longest expiration that a timer of <see cref="TimeProvider.System" /> accepts: 4,294,967,294 milliseconds.
    /// </summary>
    private static readonly TimeSpan MaxExpiration = TimeSpan.FromMilliseconds(uint.MaxValue - 1);

    /// <summary>
    ///     The notifications that wait for the manager to apply its template.
    /// </summary>
    private readonly List<INotification> _pendingNotifications = [];

    /// <summary>
    ///     A value indicating whether the manager has applied its template and can show a notification.
    /// </summary>
    private bool _isManagerTemplated;

    /// <summary>
    ///     The manager that shows the notifications in the host window, or <see langword="null" /> until <see cref="SetHost" /> creates it.
    /// </summary>
    private WindowNotificationManager? _manager;

    /// <inheritdoc />
    public void SetHost(TopLevel host)
    {
        ArgumentNullException.ThrowIfNull(host);
        Dispatcher.UIThread.VerifyAccess();

        if (_manager is not null)
        {
            throw HostExceptions.CreateHostAlreadySet(ServiceName);
        }

        var manager = new WindowNotificationManager(host);
        manager.TemplateApplied += OnManagerTemplateApplied;
        Volatile.Write(ref _manager, manager);
    }

    /// <inheritdoc />
    public void Show(INotification notification)
    {
        ArgumentNullException.ThrowIfNull(notification);
        ArgumentOutOfRangeException.ThrowIfLessThan(notification.Expiration, TimeSpan.Zero);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(notification.Expiration, MaxExpiration);

        var manager = GetManager();
        RunOnUIThread(() => ShowOrDefer(manager, notification));
    }

    /// <inheritdoc />
    public void Close(INotification notification)
    {
        ArgumentNullException.ThrowIfNull(notification);

        var manager = GetManager();
        RunOnUIThread(() =>
        {
            if (_pendingNotifications.Remove(notification))
            {
                notification.OnClose?.Invoke();
                return;
            }

            manager.Close(notification);
        });
    }

    private void ShowOrDefer(WindowNotificationManager manager, INotification notification)
    {
        // The manager adds a card to its panel only after its template is applied.
        // The template needs the theme of an attached window.
        manager.ApplyTemplate();

        if (_isManagerTemplated)
        {
            ShowCard(manager, notification);
            return;
        }

        _pendingNotifications.Add(notification);
        if (_pendingNotifications.Count > manager.MaxItems)
        {
            var oldest = _pendingNotifications[0];
            _pendingNotifications.RemoveAt(0);
            oldest.OnClose?.Invoke();
        }
    }

    /// <summary>
    ///     Shows the card without the expiration timer of the manager and closes it from a timer of the injected clock.
    /// </summary>
    private void ShowCard(WindowNotificationManager manager, INotification notification)
    {
        // The timer posts the close to the UI thread.
        // The close runs only after the card is shown.
        var expirationTimer = notification.Expiration == TimeSpan.Zero
            ? null
            : timeProvider.CreateTimer(
                _ => Dispatcher.UIThread.Post(() => manager.Close(notification)),
                state: null,
                notification.Expiration,
                Timeout.InfiniteTimeSpan);

        manager.Show(notification, notification.Type, TimeSpan.Zero, notification.OnClick, () =>
        {
            expirationTimer?.Dispose();
            notification.OnClose?.Invoke();
        });
    }

    private void OnManagerTemplateApplied(object? sender, TemplateAppliedEventArgs eventArgs)
    {
        _isManagerTemplated = true;

        var manager = (WindowNotificationManager)sender!;
        var pendingNotifications = _pendingNotifications.ToArray();
        _pendingNotifications.Clear();

        foreach (var notification in pendingNotifications)
        {
            ShowCard(manager, notification);
        }
    }

    private WindowNotificationManager GetManager()
    {
        return Volatile.Read(ref _manager)
               ?? throw HostExceptions.CreateHostNotSet(ServiceName, "top level");
    }

    private static void RunOnUIThread(Action action)
    {
        if (Dispatcher.UIThread.CheckAccess())
        {
            action();
        }
        else
        {
            Dispatcher.UIThread.Post(action);
        }
    }
}
