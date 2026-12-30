namespace LookupFoundation.UI.Avalonia.Playground.Controls;

/// <summary>
///     Represents a pseudo-class that a <see cref="StateMatrixRow" /> forces on its control or on a template part of the control.
/// </summary>
/// <remarks>
///     A theme can draw a state through a pseudo-class other than the one of the state, such as <c>:selected</c> for the pointer-over style of a menu item.
///     A pseudo-class without a state, such as <c>:last</c> of a breadcrumb bar item, describes the variant of the row and applies in every column.
/// </remarks>
[PublicAPI]
public sealed class StateMatrixPseudoClass
{
    /// <summary>
    ///     Gets or sets the pseudo-class, with its leading colon.
    /// </summary>
    /// <example><c>:selected</c>.</example>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    ///     Gets or sets the state of the column that shows the pseudo-class.
    /// </summary>
    /// <value><see langword="null" /> shows the pseudo-class in every column.</value>
    public ControlState? State { get; set; }

    /// <summary>
    ///     Gets or sets the name of the template part that takes the pseudo-class.
    /// </summary>
    /// <value><see langword="null" /> sets the pseudo-class on the control of the cell.</value>
    public string? PartName { get; set; }
}
