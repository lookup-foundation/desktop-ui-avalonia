namespace LookupFoundation.UI.Avalonia.Controls;

/// <summary>
///     Determines which button of a <see cref="ContentDialog" /> is the default button.
/// </summary>
/// <remarks>
///     The default button has the accent style.
///     Enter presses the default button.
/// </remarks>
[PublicAPI]
public enum ContentDialogButton
{
    /// <summary>
    ///     Makes no button the default button.
    /// </summary>
    None,

    /// <summary>
    ///     Makes the primary button the default button.
    /// </summary>
    Primary,

    /// <summary>
    ///     Makes the secondary button the default button.
    /// </summary>
    Secondary,

    /// <summary>
    ///     Makes the close button the default button.
    /// </summary>
    Close
}
