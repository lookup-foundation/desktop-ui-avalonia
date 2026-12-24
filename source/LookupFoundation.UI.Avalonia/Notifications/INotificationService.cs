using Avalonia.Controls;
using Avalonia.Controls.Notifications;

namespace LookupFoundation.UI.Avalonia.Notifications;

/// <summary>
///     Defines a contract that shows transient notifications in the <see cref="WindowNotificationManager" /> of a window.
/// </summary>
/// <remarks>
///     A view model shows a notification through this contract without a reference to a window.
///     The window passes itself to <see cref="SetHost" /> once.
///     <see cref="Show" /> and <see cref="Close" /> accept a call from any thread and run on the UI thread.
/// </remarks>
[PublicAPI]
public interface INotificationService
{
    /// <summary>
    ///     Sets the window that shows the notifications.
    /// </summary>
    /// <param name="host">The window whose adorner layer shows the notifications.</param>
    /// <exception cref="ArgumentNullException"><paramref name="host" /> is <see langword="null" />.</exception>
    /// <exception cref="InvalidOperationException">A host was set before, or the call comes from a thread other than the UI thread.</exception>
    /// <remarks>Call the method on the UI thread.</remarks>
    void SetHost(TopLevel host);

    /// <summary>
    ///     Shows a notification with the title, the message, and the severity of <paramref name="notification" />.
    /// </summary>
    /// <param name="notification">The notification to show.</param>
    /// <exception cref="ArgumentNullException"><paramref name="notification" /> is <see langword="null" />.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The <see cref="INotification.Expiration" /> of <paramref name="notification" /> is negative or greater than 4,294,967,294 milliseconds (about 49.7 days).</exception>
    /// <exception cref="InvalidOperationException">No host was set.</exception>
    /// <remarks>
    ///     The notification closes after its <see cref="INotification.Expiration" />, when its close button is clicked, or when a click on it runs <see cref="INotification.OnClick" />.
    ///     An expiration of <see cref="TimeSpan.Zero" /> shows the notification until it is closed.
    /// </remarks>
    void Show(INotification notification);

    /// <summary>
    ///     Closes a notification shown through <see cref="Show" />.
    /// </summary>
    /// <param name="notification">The notification to close.</param>
    /// <exception cref="ArgumentNullException"><paramref name="notification" /> is <see langword="null" />.</exception>
    /// <exception cref="InvalidOperationException">No host was set.</exception>
    /// <remarks>The method ignores a notification that is closed already or was never shown.</remarks>
    void Close(INotification notification);
}
