namespace LookupFoundation.UI.Avalonia.Controls;

/// <summary>
///     Provides data for the <see cref="InfoBar.Closed" /> event.
/// </summary>
/// <param name="reason">The cause of the close.</param>
[PublicAPI]
public sealed class InfoBarClosedEventArgs(InfoBarCloseReason reason) : EventArgs
{
    /// <summary>
    ///     Gets the cause of the close.
    /// </summary>
    public InfoBarCloseReason Reason { get; } = reason;
}
