// Portions of this file derive from the Windows Community Toolkit (https://github.com/CommunityToolkit/Windows), copyright .NET Foundation and Contributors, licensed under the MIT license.
// See THIRD-PARTY-NOTICES.md in the repository root.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;

namespace LookupFoundation.UI.Avalonia.Controls;

/// <summary>
///     Represents a panel that arranges its visible children in one row or one column of equal lengths.
/// </summary>
/// <remarks>
///     <para>
///         When the panel stretches along <see cref="Orientation" /> and the available length is finite, the children share that length equally.
///         Otherwise each child takes the length of the longest child.
///     </para>
///     <para>
///         If a child needs more than the equal share, it takes the length that it needs.
///         The other children share the rest equally.
///         If the available length is too short for all children together, the longest children shrink to one common length.
///         A child that needs less than the common length doesn't shrink.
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
    ///     The height of the tallest visible child in the last measure.
    /// </summary>
    private double _maxItemHeight;

    /// <summary>
    ///     The width of the widest visible child in the last measure.
    /// </summary>
    private double _maxItemWidth;

    /// <summary>
    ///     The sum of the desired lengths of the visible children in the last measure, without the spacing.
    /// </summary>
    private double _totalItemsLength;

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
        _totalItemsLength = 0;
        _visibleItemsCount = 0;

        var isHorizontal = Orientation == Orientation.Horizontal;
        foreach (var child in Children)
        {
            if (!child.IsVisible)
            {
                continue;
            }

            child.Measure(availableSize);

            _visibleItemsCount++;
            _maxItemWidth = Math.Max(_maxItemWidth, child.DesiredSize.Width);
            _maxItemHeight = Math.Max(_maxItemHeight, child.DesiredSize.Height);
            _totalItemsLength += GetLength(child.DesiredSize, isHorizontal);
        }

        if (_visibleItemsCount == 0)
        {
            return default;
        }

        var availableLength = GetLength(availableSize, isHorizontal);
        var isStretched = isHorizontal ? HorizontalAlignment == HorizontalAlignment.Stretch : VerticalAlignment == VerticalAlignment.Stretch;

        // The panel stretches only into a finite length, because an infinite length has no equal share
        var desiredLength = isStretched && !double.IsInfinity(availableLength)
            ? availableLength
            : (isHorizontal ? _maxItemWidth : _maxItemHeight) * _visibleItemsCount + GetTotalSpacing();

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
        var availableLength = Math.Max(GetLength(finalSize, isHorizontal) - GetTotalSpacing(), val2: 0);
        var isSpaceSufficient = _totalItemsLength <= availableLength;
        var sharedLength = GetSharedLength(availableLength, isHorizontal, isSpaceSufficient);

        var offset = 0d;
        foreach (var child in Children)
        {
            if (!child.IsVisible)
            {
                continue;
            }

            var desiredLength = GetLength(child.DesiredSize, isHorizontal);
            var itemLength = isSpaceSufficient ? Math.Max(desiredLength, sharedLength) : Math.Min(desiredLength, sharedLength);

            child.Arrange(isHorizontal
                ? new Rect(offset, y: 0, itemLength, _maxItemHeight)
                : new Rect(x: 0, offset, _maxItemWidth, itemLength));

            offset += itemLength + Spacing;
        }

        return finalSize;
    }

    private static double GetLength(Size size, bool isHorizontal)
    {
        return isHorizontal ? size.Width : size.Height;
    }

    private double GetTotalSpacing()
    {
        return Spacing * (_visibleItemsCount - 1);
    }

    /// <summary>
    ///     Gets the length of each child that doesn't take its desired length.
    /// </summary>
    /// <param name="availableLength">The length of the panel without the spacing.</param>
    /// <param name="isHorizontal"><see langword="true" /> to compare the widths of the children; otherwise, <see langword="false" /> to compare the heights.</param>
    /// <param name="isSpaceSufficient"><see langword="true" /> if the sum of the desired lengths fits into <paramref name="availableLength" />; otherwise, <see langword="false" />.</param>
    /// <returns>The shortest length of a child if the space is sufficient; otherwise, the longest length of a child.</returns>
    /// <remarks>
    ///     A child takes its desired length if the length is longer than the share of a sufficient space or shorter than the share of an insufficient space.
    ///     Each such child changes the share of the others.
    /// </remarks>
    private double GetSharedLength(double availableLength, bool isHorizontal, bool isSpaceSufficient)
    {
        var sharingCount = _visibleItemsCount;
        var sharedLength = availableLength / sharingCount;

        if ((isHorizontal ? _maxItemWidth : _maxItemHeight) <= sharedLength)
        {
            return sharedLength;
        }

        while (true)
        {
            var remainingLength = availableLength;
            var remainingCount = 0;

            foreach (var child in Children)
            {
                if (!child.IsVisible)
                {
                    continue;
                }

                var desiredLength = GetLength(child.DesiredSize, isHorizontal);
                if (isSpaceSufficient ? desiredLength > sharedLength : desiredLength < sharedLength)
                {
                    remainingLength -= desiredLength;
                }
                else
                {
                    remainingCount++;
                }
            }

            if (remainingCount == sharingCount || remainingCount == 0)
            {
                return sharedLength;
            }

            // A rounding error of the division must not select a child again: the loop would never end
            var remainingShare = remainingLength / remainingCount;
            sharedLength = isSpaceSufficient ? Math.Min(sharedLength, remainingShare) : Math.Max(sharedLength, remainingShare);
            sharingCount = remainingCount;
        }
    }
}
