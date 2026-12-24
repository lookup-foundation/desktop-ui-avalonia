using System.ComponentModel;

namespace LookupFoundation.UI.Avalonia.Controls;

/// <summary>
///     Provides data for the <see cref="InfoBar.Closing" /> event.
/// </summary>
/// <param name="reason">The cause of the close.</param>
/// <remarks>
///     A handler that sets <see cref="CancelEventArgs.Cancel" /> to <see langword="true" /> cancels the close.
///     <see cref="InfoBar.IsOpen" /> then returns to <see langword="true" />.
/// </remarks>
[PublicAPI]
public sealed class InfoBarClosingEventArgs(InfoBarCloseReason reason) : CancelEventArgs
{
    /// <summary>
    ///     Gets the cause of the close.
    /// </summary>
    public InfoBarCloseReason Reason { get; } = reason;
}
