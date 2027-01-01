using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;

namespace LookupFoundation.UI.Avalonia.Navigation;

/// <summary>
///     Represents the items panel of a <see cref="BreadcrumbBar" />: it lays out the entries in a row and replaces the leading entries that don't fit with an ellipsis item.
/// </summary>
/// <remarks>
///     <para>
///         The panel follows the layout of the WinUI 3 breadcrumb bar: the ellipsis appears when the entries before the last one are wider than the ellipsis and don't fit with the last entry.
///         The last entry is always in the row and takes the width after the ellipsis.
///         The panel arranges a hidden entry with no size.
///         A hidden entry is no tab stop.
///     </para>
///     <para>
///         The ellipsis is the last visual child of the panel and isn't an item of the breadcrumb bar.
///     </para>
/// </remarks>
[PublicAPI]
public sealed class BreadcrumbBarPanel : Panel, INavigableContainer
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="BreadcrumbBarPanel" /> class.
    /// </summary>
    public BreadcrumbBarPanel()
    {
        LogicalChildren.Add(EllipsisItem);
        VisualChildren.Add(EllipsisItem);
    }

    /// <summary>
    ///     Gets the item that opens the flyout of the hidden entries.
    /// </summary>
    internal BreadcrumbBarItem EllipsisItem { get; } = new()
    {
        Kind = BreadcrumbBarItemKind.Ellipsis
    };

    /// <summary>
    ///     Gets a value indicating whether the panel shows the ellipsis.
    /// </summary>
    internal bool IsEllipsisVisible { get; private set; }

    /// <summary>
    ///     Gets the position of the first entry shown after the ellipsis.
    /// </summary>
    /// <value>0 when the panel shows every entry.</value>
    /// <remarks>The panel hides the entries before it.</remarks>
    internal int FirstVisibleIndex { get; private set; }

    /// <inheritdoc />
    public IInputElement? GetControl(NavigationDirection direction, IInputElement? from, bool wrap)
    {
        return direction switch
        {
            NavigationDirection.Right or NavigationDirection.Next => FindNext(from),
            NavigationDirection.Left or NavigationDirection.Previous => FindPrevious(from),
            NavigationDirection.First => IsEllipsisVisible ? EllipsisItem : Children.FirstOrDefault(),
            NavigationDirection.Last => Children.LastOrDefault(),
            _ => null
        };
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == TemplatedParentProperty)
        {
            EllipsisItem.Owner = change.GetNewValue<AvaloniaObject?>() as BreadcrumbBar;
        }
    }

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize)
    {
        UpdateItemKinds();

        var itemCount = Children.Count;
        var naturalSize = new Size(availableSize.Width > 0 ? double.PositiveInfinity : 0, availableSize.Height);

        EllipsisItem.Measure(availableSize);
        var ellipsisWidth = EllipsisItem.DesiredSize.Width;

        var ancestorsWidth = 0d;
        var oversizedAncestor = -1;
        for (var index = 0; index < itemCount - 1; index++)
        {
            var item = Children[index];
            item.Measure(naturalSize);
            ancestorsWidth += Math.Min(item.DesiredSize.Width, availableSize.Width);

            if (item.DesiredSize.Width > availableSize.Width)
            {
                oversizedAncestor = index;
            }
        }

        var lastItem = itemCount > 0 ? Children[itemCount - 1] : null;
        var lastItemWidth = MeasureLastItem(lastItem, availableSize, ancestorsWidth, ellipsisWidth);

        IsEllipsisVisible = ancestorsWidth > ellipsisWidth && ancestorsWidth + lastItemWidth > availableSize.Width;
        FirstVisibleIndex = 0;

        var constrainedAncestor = false;
        if (IsEllipsisVisible)
        {
            FirstVisibleIndex = FindFirstVisibleIndex(availableSize, ref constrainedAncestor);
        }
        else if (oversizedAncestor >= 0)
        {
            Children[oversizedAncestor].Measure(availableSize);
            constrainedAncestor = true;
        }

        if (constrainedAncestor)
        {
            ancestorsWidth = Children.Take(itemCount - 1).Sum(item => Math.Min(item.DesiredSize.Width, availableSize.Width));
            lastItemWidth = MeasureLastItem(lastItem, availableSize, ancestorsWidth, ellipsisWidth);
            IsEllipsisVisible = ancestorsWidth > ellipsisWidth && ancestorsWidth + lastItemWidth > availableSize.Width;

            if (!IsEllipsisVisible)
            {
                FirstVisibleIndex = 0;
            }
        }

        return new Size(ancestorsWidth + lastItemWidth, MeasureRowHeight());
    }

    /// <inheritdoc />
    protected override Size ArrangeOverride(Size finalSize)
    {
        var rowHeight = MeasureRowHeight();
        var offset = 0d;

        if (IsEllipsisVisible)
        {
            ArrangeItem(EllipsisItem, ref offset, rowHeight);
        }
        else
        {
            EllipsisItem.Arrange(default);
        }

        KeyboardNavigation.SetIsTabStop(EllipsisItem, IsEllipsisVisible);

        for (var index = 0; index < Children.Count; index++)
        {
            var item = Children[index];
            var isVisible = index >= FirstVisibleIndex;

            if (isVisible)
            {
                ArrangeItem(item, ref offset, rowHeight);
            }
            else
            {
                item.Arrange(default);
            }

            KeyboardNavigation.SetIsTabStop(item, isVisible);
        }

        return finalSize;
    }

    private void UpdateItemKinds()
    {
        for (var index = 0; index < Children.Count; index++)
        {
            if (Children[index] is BreadcrumbBarItem item)
            {
                item.Kind = index == Children.Count - 1 ? BreadcrumbBarItemKind.Last : BreadcrumbBarItemKind.Inline;
            }
        }
    }

    private static double MeasureLastItem(Control? lastItem, Size availableSize, double ancestorsWidth, double ellipsisWidth)
    {
        if (lastItem is null)
        {
            return 0;
        }

        var width = Math.Max(val1: 0, availableSize.Width - Math.Min(ancestorsWidth, ellipsisWidth));
        lastItem.Measure(new Size(width, availableSize.Height));

        return lastItem.DesiredSize.Width;
    }

    private int FindFirstVisibleIndex(Size availableSize, ref bool constrainedAncestor)
    {
        var itemCount = Children.Count;
        var accumulatedWidth = Children[itemCount - 1].DesiredSize.Width + EllipsisItem.DesiredSize.Width;

        for (var index = itemCount - 2; index >= 0; index--)
        {
            var item = Children[index];
            var itemWidth = item.DesiredSize.Width;

            if (accumulatedWidth == 0 && itemWidth > availableSize.Width)
            {
                item.Measure(availableSize);
                itemWidth = item.DesiredSize.Width;
                constrainedAncestor = true;
            }

            var newAccumulatedWidth = accumulatedWidth + Math.Min(itemWidth, availableSize.Width);
            if (newAccumulatedWidth > availableSize.Width)
            {
                return index + 1;
            }

            accumulatedWidth = newAccumulatedWidth;
        }

        return 0;
    }

    private double MeasureRowHeight()
    {
        var height = IsEllipsisVisible ? EllipsisItem.DesiredSize.Height : 0;

        for (var index = FirstVisibleIndex; index < Children.Count; index++)
        {
            height = Math.Max(height, Children[index].DesiredSize.Height);
        }

        return height;
    }

    private static void ArrangeItem(Control item, ref double offset, double rowHeight)
    {
        item.Arrange(new Rect(offset, y: 0, item.DesiredSize.Width, rowHeight));
        offset += item.DesiredSize.Width;
    }

    private IInputElement? FindNext(IInputElement? from)
    {
        if (ReferenceEquals(from, EllipsisItem))
        {
            return Children.ElementAtOrDefault(FirstVisibleIndex);
        }

        var index = from is Control control ? Children.IndexOf(control) : -1;

        return index >= 0 ? Children.ElementAtOrDefault(index + 1) : null;
    }

    private IInputElement? FindPrevious(IInputElement? from)
    {
        var index = from is Control control ? Children.IndexOf(control) : -1;
        if (index < 0)
        {
            return null;
        }

        if (index == FirstVisibleIndex)
        {
            return IsEllipsisVisible ? EllipsisItem : null;
        }

        return Children[index - 1];
    }
}
