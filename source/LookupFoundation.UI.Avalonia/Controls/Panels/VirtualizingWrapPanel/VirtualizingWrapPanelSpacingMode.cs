namespace LookupFoundation.UI.Avalonia.Controls;

/// <summary>
///     Determines how a <see cref="VirtualizingWrapPanel" /> distributes the free space of a line.
/// </summary>
[PublicAPI]
public enum VirtualizingWrapPanelSpacingMode
{
    /// <summary>
    ///     Places the items next to each other at the start of the line.
    /// </summary>
    None,

    /// <summary>
    ///     Splits the free space evenly between the items and at both ends of the line.
    /// </summary>
    Uniform,

    /// <summary>
    ///     Splits the free space evenly between the items, with no space at the ends of the line.
    /// </summary>
    BetweenItemsOnly,

    /// <summary>
    ///     Splits the free space evenly between both ends of the line, with no space between the items.
    /// </summary>
    StartAndEndOnly
}
