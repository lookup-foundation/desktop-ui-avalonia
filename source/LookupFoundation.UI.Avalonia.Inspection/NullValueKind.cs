namespace LookupFoundation.UI.Avalonia.Inspection;

/// <summary>
///     Determines the look of a missing value.
/// </summary>
[PublicAPI]
public enum NullValueKind
{
    /// <summary>
    ///     Shows a missing object as a gray chip.
    /// </summary>
    Object,

    /// <summary>
    ///     Shows a missing text as a quiet text.
    /// </summary>
    Text,

    /// <summary>
    ///     Shows a missing number as a quiet text.
    /// </summary>
    Number,

    /// <summary>
    ///     Shows a missing color as a swatch without a color.
    /// </summary>
    Color
}
