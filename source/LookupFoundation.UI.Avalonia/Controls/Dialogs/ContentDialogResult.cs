namespace LookupFoundation.UI.Avalonia.Controls;

/// <summary>
///     Determines the result that <see cref="ContentDialog.ShowAsync" /> returns when the dialog closes.
/// </summary>
[PublicAPI]
public enum ContentDialogResult
{
    /// <summary>
    ///     Reports that the dialog closed without the primary or the secondary button.
    /// </summary>
    None,

    /// <summary>
    ///     Reports that the primary button closed the dialog.
    /// </summary>
    Primary,

    /// <summary>
    ///     Reports that the secondary button closed the dialog.
    /// </summary>
    Secondary
}
