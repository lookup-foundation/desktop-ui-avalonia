using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using TreeDataGrid.Controls.A.Primitives;

namespace LookupFoundation.UI.Avalonia.Controls;

using TreeDataGrid = global::TreeDataGrid.Controls.A.TreeDataGrid;

/// <summary>
///     Shows the parents of the first visible row at the top of a <see cref="TreeDataGrid" /> while the tree scrolls.
/// </summary>
/// <remarks>
///     <para>
///         The parents are below each other, from the root down.
///         A parent that is visible in its own place isn't repeated.
///         When the last child of a parent scrolls away, the next row pushes the parent out of view.
///     </para>
///     <para>
///         The sticky rows take at most 40 % of the height of the tree.
///         If the parents require more space, the parents nearest to the root are visible.
///         <see cref="GetMaxRows" /> also limits their number.
///     </para>
///     <para>
///         A click on a sticky row selects the row and scrolls to it.
///         A row that the keyboard or <see cref="TreeDataGridPresenterBase{TItem}.BringIntoView" /> scrolls into view is below its sticky parents.
///     </para>
///     <para>
///         A sticky row is a <see cref="TreeDataGridRow" /> in addition to the row in its own place.
///         The tree raises <see cref="TreeDataGrid.RowPrepared" />, <see cref="TreeDataGrid.RowClearing" />, and the events of the cells for both of them.
///     </para>
///     <para>
///         The property requires the theme of this package.
///         A tree without parents has no sticky rows.
///     </para>
/// </remarks>
/// <example>
///     <code lang="xml">
///         &lt;TreeDataGrid Model="{Binding Folders}" ui:StickyRows.IsEnabled="True" /&gt;
///     </code>
/// </example>
[PublicAPI]
public static partial class StickyRows
{
    /// <summary>
    ///     Gets a value indicating whether a tree shows the parents of its first visible row while it scrolls.
    /// </summary>
    /// <param name="control">The tree, or a control above it.</param>
    /// <returns><see langword="true" /> if the trees in the control have sticky rows; otherwise, <see langword="false" />.</returns>
    /// <remarks>
    ///     A tree inherits the value, for example from its window.
    /// </remarks>
    [GeneratedAttachedProperty(Inherits = true)]
    public static partial bool GetIsEnabled(Control control);

    /// <summary>
    ///     Gets the maximum number of sticky rows of a tree.
    /// </summary>
    /// <param name="control">The tree, or a control above it.</param>
    /// <returns>The maximum number, or 0 if only the height of the tree limits the number.</returns>
    /// <remarks>
    ///     A tree inherits the value, for example from its window.
    ///     The limit of 40 % of the height applies together with the number. The smaller limit decides.
    /// </remarks>
    [GeneratedAttachedProperty(Inherits = true, ValidateMethodName = nameof(IsValidMaxRows))]
    public static partial int GetMaxRows(Control control);

    private static bool IsValidMaxRows(int value)
    {
        return value >= 0;
    }
}
