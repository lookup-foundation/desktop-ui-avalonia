namespace LookupFoundation.UI.Avalonia.Inspection;

/// <summary>
///     Determines the style of a missing value.
/// </summary>
[PublicAPI]
public enum NullValueKind
{
    /// <summary>
    ///     Shows a missing object as a gray chip.
    /// </summary>
    Object,

    /// <summary>
    ///     Shows a missing text or a missing number in the secondary text color.
    /// </summary>
    Text,

    /// <summary>
    ///     Shows a missing color as a swatch without a color.
    /// </summary>
    Color
}
