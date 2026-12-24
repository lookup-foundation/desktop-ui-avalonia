namespace LookupFoundation.UI.Avalonia.Controls;

/// <summary>
///     Determines the color and the icon that an <see cref="InfoBar" /> shows for its message.
/// </summary>
[PublicAPI]
public enum InfoBarSeverity
{
    /// <summary>
    ///     Shows the message in the attention color with the information icon.
    /// </summary>
    Informational = 0,

    /// <summary>
    ///     Shows the message in the success color with the check mark icon.
    /// </summary>
    Success = 1,

    /// <summary>
    ///     Shows the message in the caution color with the exclamation mark icon.
    /// </summary>
    Warning = 2,

    /// <summary>
    ///     Shows the message in the critical color with the cross icon.
    /// </summary>
    Error = 3
}
