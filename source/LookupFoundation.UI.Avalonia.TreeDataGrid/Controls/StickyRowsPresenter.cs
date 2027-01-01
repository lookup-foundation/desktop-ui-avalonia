using Avalonia;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.VisualTree;
using TreeDataGrid.Controls.A.Primitives;

namespace LookupFoundation.UI.Avalonia.Controls;

/// <summary>
///     Represents the presenter of the rows inside a <see cref="StickyRowsPanel" />.
/// </summary>
/// <remarks>
///     Before the first layout ends, <see cref="TreeDataGridRowsPresenter" /> takes the size of its visual parent for the size of the viewport.
///     The parent is the panel, and the panel is as high as all rows together: the tree would create a control for each row.
/// </remarks>
internal sealed class StickyRowsPresenter : TreeDataGridRowsPresenter
{
    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(TreeDataGridRowsPresenter);

    /// <inheritdoc />
    protected override Rect? GetParentPresenterViewPort()
    {
        return this.FindAncestorOfType<ScrollContentPresenter>() is { Bounds.Size: var size } viewport && size != default && viewport.TransformToVisual(this) is { } transform
            ? new Rect(size).TransformToAABB(transform)
            : null;
    }
}
