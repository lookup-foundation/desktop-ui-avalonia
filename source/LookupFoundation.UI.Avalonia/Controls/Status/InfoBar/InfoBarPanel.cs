using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;

namespace LookupFoundation.UI.Avalonia.Controls;

/// <summary>
///     Represents the panel that lays out the title, the message, and the action button of an <see cref="InfoBar" /> in a row, or in a column when the row doesn't fit.
/// </summary>
/// <remarks>
///     <para>
///         The panel lays out its children in a row when their widths fit the panel and none of them is taller than the minimum height of the parent.
///         Otherwise, and always for a single child, it lays them out in a column.
///         A child without width or height takes no space and no margin.
///     </para>
///     <para>
///         The orientation margin of a child applies between it and its neighbors: the panel ignores the leading margin of the first child and the trailing margin of the last child.
///         The last child of a row, when it has a size, takes the rest of the width.
///     </para>
/// </remarks>
[PublicAPI]
public partial class InfoBarPanel : Panel
{
    /// <summary>
    ///     A value indicating whether the last measure laid out the children in a column.
    /// </summary>
    private bool _isVertical;

    static InfoBarPanel()
    {
        AffectsMeasure<InfoBarPanel>(HorizontalOrientationPaddingProperty, VerticalOrientationPaddingProperty);
        AffectsParentMeasure<InfoBarPanel>(HorizontalOrientationMarginProperty, VerticalOrientationMarginProperty);
    }

    /// <summary>
    ///     Gets or sets the padding of the panel when it lays out its children in a row.
    /// </summary>
    [GeneratedStyledProperty]
    public partial Thickness HorizontalOrientationPadding { get; set; }

    /// <summary>
    ///     Gets or sets the padding of the panel when it lays out its children in a column.
    /// </summary>
    [GeneratedStyledProperty]
    public partial Thickness VerticalOrientationPadding { get; set; }

    /// <summary>
    ///     Gets the margin of a child when the panel lays out its children in a row.
    /// </summary>
    /// <param name="element">The child of the panel.</param>
    /// <returns>The margin of the child in a row.</returns>
    [GeneratedAttachedProperty]
    public static partial Thickness GetHorizontalOrientationMargin(Control element);

    /// <summary>
    ///     Gets the margin of a child when the panel lays out its children in a column.
    /// </summary>
    /// <param name="element">The child of the panel.</param>
    /// <returns>The margin of the child in a column.</returns>
    [GeneratedAttachedProperty]
    public static partial Thickness GetVerticalOrientationMargin(Control element);

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize)
    {
        var minHeight = Parent is Layoutable parent ? parent.MinHeight - (Margin.Top + Margin.Bottom) : 0;
        var totalWidth = 0d;
        var totalHeight = 0d;
        var widthOfWidest = 0d;
        var heightOfTallest = 0d;
        var heightOfTallestInRow = 0d;

        foreach (var child in Children)
        {
            child.Measure(availableSize);
        }

        var visibleChildren = Children.Where(HasSize).ToList();
        for (var index = 0; index < visibleChildren.Count; index++)
        {
            var child = visibleChildren[index];
            var desiredSize = child.DesiredSize;
            var horizontalMargin = GetHorizontalOrientationMargin(child);
            var verticalMargin = GetVerticalOrientationMargin(child);
            var isFirst = index == 0;
            var isLast = index == visibleChildren.Count - 1;

            totalWidth += desiredSize.Width + (isFirst ? 0 : horizontalMargin.Left) + (isLast ? 0 : horizontalMargin.Right);
            totalHeight += desiredSize.Height + (isFirst ? 0 : verticalMargin.Top) + (isLast ? 0 : verticalMargin.Bottom);
            widthOfWidest = Math.Max(widthOfWidest, desiredSize.Width);
            heightOfTallest = Math.Max(heightOfTallest, desiredSize.Height);
            heightOfTallestInRow = Math.Max(heightOfTallestInRow, desiredSize.Height + horizontalMargin.Top + horizontalMargin.Bottom);
        }

        var exceedsMinHeight = minHeight > 0 && heightOfTallestInRow > minHeight;
        _isVertical = visibleChildren.Count == 1 || totalWidth > availableSize.Width || exceedsMinHeight;

        if (_isVertical)
        {
            var verticalPadding = VerticalOrientationPadding;

            return new Size(widthOfWidest + verticalPadding.Left + verticalPadding.Right, totalHeight + verticalPadding.Top + verticalPadding.Bottom);
        }

        var horizontalPadding = HorizontalOrientationPadding;

        return new Size(totalWidth + horizontalPadding.Left + horizontalPadding.Right, heightOfTallest + horizontalPadding.Top + horizontalPadding.Bottom);
    }

    /// <inheritdoc />
    protected override Size ArrangeOverride(Size finalSize)
    {
        if (_isVertical)
        {
            ArrangeColumn();
        }
        else
        {
            ArrangeRow(finalSize);
        }

        return finalSize;
    }

    private void ArrangeColumn()
    {
        var padding = VerticalOrientationPadding;
        var verticalOffset = padding.Top;
        var hasPreviousChild = false;

        foreach (var child in Children)
        {
            if (!HasSize(child))
            {
                child.Arrange(default);
                continue;
            }

            var desiredSize = child.DesiredSize;
            var margin = GetVerticalOrientationMargin(child);

            verticalOffset += hasPreviousChild ? margin.Top : 0;
            child.Arrange(new Rect(padding.Left + margin.Left, verticalOffset, desiredSize.Width, desiredSize.Height));
            verticalOffset += desiredSize.Height + margin.Bottom;
            hasPreviousChild = true;
        }
    }

    private void ArrangeRow(Size finalSize)
    {
        var padding = HorizontalOrientationPadding;
        var horizontalOffset = padding.Left;
        var hasPreviousChild = false;

        for (var index = 0; index < Children.Count; index++)
        {
            var child = Children[index];
            if (!HasSize(child))
            {
                child.Arrange(default);
                continue;
            }

            var desiredSize = child.DesiredSize;
            var margin = GetHorizontalOrientationMargin(child);
            var isLastChild = index == Children.Count - 1;

            horizontalOffset += hasPreviousChild ? margin.Left : 0;
            var width = isLastChild ? Math.Max(desiredSize.Width, finalSize.Width - horizontalOffset) : desiredSize.Width;
            child.Arrange(new Rect(horizontalOffset, padding.Top + margin.Top, width, desiredSize.Height));
            horizontalOffset += desiredSize.Width + margin.Right;
            hasPreviousChild = true;
        }
    }

    private static bool HasSize(Control child)
    {
        return child.DesiredSize.Width != 0 && child.DesiredSize.Height != 0;
    }
}
