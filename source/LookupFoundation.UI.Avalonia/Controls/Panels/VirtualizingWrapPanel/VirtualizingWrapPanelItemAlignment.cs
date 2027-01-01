namespace LookupFoundation.UI.Avalonia.Controls;

/// <summary>
///     Determines how the items of a line align on the cross axis of a <see cref="VirtualizingWrapPanel" />.
/// </summary>
/// <remarks>
///     The alignment applies only while <see cref="VirtualizingWrapPanel.IsVariableItemSizeEnabled" /> is <see langword="true" />, because items of one size fill the cross axis of the line.
/// </remarks>
[PublicAPI]
public enum VirtualizingWrapPanelItemAlignment
{
    /// <summary>
    ///     Aligns the items to the start of the cross axis.
    /// </summary>
    Start,

    /// <summary>
    ///     Centers the items on the cross axis.
    /// </summary>
    Center,

    /// <summary>
    ///     Aligns the items to the end of the cross axis.
    /// </summary>
    End,

    /// <summary>
    ///     Stretches the items over the cross axis.
    /// </summary>
    Stretch
}
