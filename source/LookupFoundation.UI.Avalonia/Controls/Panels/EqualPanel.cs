// Portions of this file derive from the Windows Community Toolkit (https://github.com/CommunityToolkit/Windows), copyright .NET Foundation and Contributors, licensed under the MIT license.
// See THIRD-PARTY-NOTICES.md in the repository root.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;

namespace LookupFoundation.UI.Avalonia.Controls;

/// <summary>
///     Represents a panel that arranges its visible children in one row or one column, each at the size of the largest child.
/// </summary>
/// <remarks>
///     <para>
///         When the panel stretches along <see cref="Orientation" /> and the available length is finite, the children share that length equally.
///         Otherwise each child takes the length of the largest child.
///     </para>
///     <para>
///         The panel moves the focus between its children with the arrow keys in either orientation.
///         Left and Up move the focus to the previous child.
///         Right and Down move it to the next one.
///     </para>
/// </remarks>
public sealed partial class EqualPanel : Panel, INavigableContainer
{
    /// <summary>
    ///     The height of the tallest visible child, or the shared length of each child when a vertical panel stretches.
    /// </summary>
    private double _maxItemHeight;

    /// <summary>
    ///     The width of the widest visible child, or the shared length of each child when a horizontal panel stretches.
    /// </summary>
    private double _maxItemWidth;

    /// <summary>
    ///     The number of visible children in the last measure.
    /// </summary>
    private int _visibleItemsCount;

    static EqualPanel()
    {
        AffectsMeasure<EqualPanel>(SpacingProperty, OrientationProperty, HorizontalAlignmentProperty, VerticalAlignmentProperty);
    }

    /// <summary>
    ///     Gets or sets the space between two children, in device-independent pixels.
    /// </summary>
    /// <value>Defaults to 0.</value>
    [GeneratedStyledProperty]
    public partial double Spacing { get; set; }

    /// <summary>
    ///     Gets or sets the axis along which the panel arranges its children.
    /// </summary>
    /// <value>Defaults to <see cref="global::Avalonia.Layout.Orientation.Horizontal" />.</value>
    [GeneratedStyledProperty]
    public partial Orientation Orientation { get; set; }

    /// <inheritdoc />
    IInputElement? INavigableContainer.GetControl(NavigationDirection direction, IInputElement? from, bool wrap)
    {
        var index = from is Control control ? Children.IndexOf(control) : -1;
        var lastIndex = Children.Count - 1;

        var targetIndex = direction switch
        {
            NavigationDirection.First => 0,
            NavigationDirection.Last => lastIndex,
            NavigationDirection.Previous or NavigationDirection.Left or NavigationDirection.Up when index >= 0 => index - 1,
            NavigationDirection.Next or NavigationDirection.Right or NavigationDirection.Down when index >= 0 => index + 1,
            _ => -1
        };

        if (wrap && index >= 0)
        {
            if (targetIndex < 0)
            {
                targetIndex = lastIndex;
            }
            else if (targetIndex > lastIndex)
            {
                targetIndex = 0;
            }
        }

        return targetIndex >= 0 && targetIndex <= lastIndex ? Children[targetIndex] : null;
    }

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize)
    {
        _maxItemWidth = 0;
        _maxItemHeight = 0;
        _visibleItemsCount = 0;

        foreach (var child in Children)
        {
            if (!child.IsVisible)
            {
                continue;
            }

            _visibleItemsCount++;
            child.Measure(availableSize);
            _maxItemWidth = Math.Max(_maxItemWidth, child.DesiredSize.Width);
            _maxItemHeight = Math.Max(_maxItemHeight, child.DesiredSize.Height);
        }

        if (_visibleItemsCount == 0)
        {
            return default;
        }

        var isHorizontal = Orientation == Orientation.Horizontal;
        var availableLength = isHorizontal ? availableSize.Width : availableSize.Height;
        var isStretched = isHorizontal ? HorizontalAlignment == HorizontalAlignment.Stretch : VerticalAlignment == VerticalAlignment.Stretch;
        var totalSpacing = Spacing * (_visibleItemsCount - 1);

        // The panel stretches only into a finite length, because an infinite length has no equal share
        double desiredLength;
        if (isStretched && !double.IsInfinity(availableLength))
        {
            desiredLength = availableLength;
            SetItemLength(isHorizontal, Math.Max(availableLength - totalSpacing, val2: 0) / _visibleItemsCount);
        }
        else
        {
            desiredLength = GetItemLength(isHorizontal) * _visibleItemsCount + totalSpacing;
        }

        return isHorizontal ? new Size(desiredLength, _maxItemHeight) : new Size(_maxItemWidth, desiredLength);
    }

    /// <inheritdoc />
    protected override Size ArrangeOverride(Size finalSize)
    {
        if (_visibleItemsCount == 0)
        {
            return finalSize;
        }

        var isHorizontal = Orientation == Orientation.Horizontal;
        var finalLength = isHorizontal ? finalSize.Width : finalSize.Height;
        var totalSpacing = Spacing * (_visibleItemsCount - 1);

        var itemLength = GetItemLength(isHorizontal);
        if (finalLength > _visibleItemsCount * itemLength + totalSpacing)
        {
            itemLength = (finalLength - totalSpacing) / _visibleItemsCount;
        }

        var offset = 0d;
        foreach (var child in Children)
        {
            if (!child.IsVisible)
            {
                continue;
            }

            child.Arrange(isHorizontal
                ? new Rect(offset, y: 0, itemLength, _maxItemHeight)
                : new Rect(x: 0, offset, _maxItemWidth, itemLength));

            offset += itemLength + Spacing;
        }

        return finalSize;
    }

    private double GetItemLength(bool isHorizontal)
    {
        return isHorizontal ? _maxItemWidth : _maxItemHeight;
    }

    private void SetItemLength(bool isHorizontal, double length)
    {
        if (isHorizontal)
        {
            _maxItemWidth = length;
        }
        else
        {
            _maxItemHeight = length;
        }
    }
}
