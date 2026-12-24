namespace LookupFoundation.UI.Avalonia.Controls;

/// <summary>
///     Determines what closed an <see cref="InfoBar" />.
/// </summary>
[PublicAPI]
public enum InfoBarCloseReason
{
    /// <summary>
    ///     The user clicked the close button.
    /// </summary>
    CloseButton,

    /// <summary>
    ///     The code set <see cref="InfoBar.IsOpen" /> to <see langword="false" />.
    /// </summary>
    Programmatic
}
