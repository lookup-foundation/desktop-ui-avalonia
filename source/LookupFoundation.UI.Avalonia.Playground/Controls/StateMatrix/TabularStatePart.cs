namespace LookupFoundation.UI.Avalonia.Playground.Controls;

/// <summary>
///     Determines the part of a data grid, a table view, a tree data grid, a tree view, or a navigation menu that shows the interaction state a <see cref="StateMatrix" /> forces on the control.
/// </summary>
public enum TabularStatePart
{
    /// <summary>
    ///     Forces the state on the control itself.
    /// </summary>
    None,

    /// <summary>
    ///     Shows the state on the row of the first item, or on the first item of a tree view or a navigation menu.
    /// </summary>
    Row,

    /// <summary>
    ///     Selects the first item and shows the state on its row or on the item.
    /// </summary>
    SelectedRow,

    /// <summary>
    ///     Shows the state on the header of the first column.
    /// </summary>
    ColumnHeader
}
