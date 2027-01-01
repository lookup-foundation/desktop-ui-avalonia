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
///         The panel measures a child that shrinks a second time, with its shorter length.
///         A picture then scales into this length, and a text wraps or ends with an ellipsis.
///     </para>
///     <para>
///         If <see cref="Layoutable.UseLayoutRounding" /> is <see langword="true" />, the spacing and the length of each child are whole device pixels.
///         If the equal shares have a remainder, each of the first children that share the length takes one more device pixel.
///         When the panel grows by one device pixel, one child grows by this pixel and the children after it move by it.
///     </para>
///     <para>
///         The panel moves the focus between its children with the arrow keys in either orientation.
///         Left and Up move the focus to the previous child.
///         Right and Down move it to the next one.
///     </para>
/// </remarks>
[PublicAPI]
public sealed partial class EqualPanel : Panel, INavigableContainer
{
    /// <summary>
    ///     The length that each visible child needs, from its first measure.
    /// </summary>
    private readonly List<double> _neededLengths = [];

    /// <summary>
    ///     The length that each visible child receives.
    /// </summary>
    private readonly List<double> _receivedLengths = [];

    /// <summary>
    ///     The size of the largest visible child across the <see cref="Orientation" />.
    /// </summary>
    private double _maxCrossLength;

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
        var isHorizontal = Orientation == Orientation.Horizontal;
        var maxNeededLength = 0d;

        _neededLengths.Clear();
        foreach (var child in Children)
        {
            if (!child.IsVisible)
            {
                continue;
            }

            child.Measure(availableSize);

            var neededLength = GetLength(child.DesiredSize, isHorizontal);
            _neededLengths.Add(neededLength);
            maxNeededLength = Math.Max(maxNeededLength, neededLength);
        }

        if (_neededLengths.Count == 0)
        {
            return default;
        }

        var availableLength = GetLength(availableSize, isHorizontal);
        var isStretched = isHorizontal ? HorizontalAlignment == HorizontalAlignment.Stretch : VerticalAlignment == VerticalAlignment.Stretch;

        // The panel stretches only into a finite length, because an infinite length has no equal share
        var desiredLength = isStretched && !double.IsInfinity(availableLength)
            ? availableLength
            : maxNeededLength * _neededLengths.Count + GetRoundedSpacing() * (_neededLengths.Count - 1);

        // The arrange rounds the length of the panel up to a device pixel
        var panelLength = Math.Min(desiredLength, availableLength);
        DistributeLength(UseLayoutRounding ? LayoutHelper.RoundLayoutValueUp(panelLength, LayoutHelper.GetLayoutScale(this)) : panelLength);
        MeasureShortenedChildren(availableSize, isHorizontal);

        return isHorizontal ? new Size(desiredLength, _maxCrossLength) : new Size(_maxCrossLength, desiredLength);
    }

    /// <inheritdoc />
    protected override Size ArrangeOverride(Size finalSize)
    {
        if (_neededLengths.Count == 0)
        {
            return finalSize;
        }

        var isHorizontal = Orientation == Orientation.Horizontal;
        var spacing = GetRoundedSpacing();
        DistributeLength(GetLength(finalSize, isHorizontal));

        var offset = 0d;
        var index = 0;
        foreach (var child in Children)
        {
            if (!child.IsVisible)
            {
                continue;
            }

            var receivedLength = _receivedLengths[index];
            child.Arrange(isHorizontal
                ? new Rect(offset, y: 0, receivedLength, _maxCrossLength)
                : new Rect(x: 0, offset, _maxCrossLength, receivedLength));

            offset += receivedLength + spacing;
            index++;
        }

        return finalSize;
    }

    private static double GetLength(Size size, bool isHorizontal)
    {
        return isHorizontal ? size.Width : size.Height;
    }

    private double GetRoundedSpacing()
    {
        return this.RoundToPixel(Spacing);
    }

    /// <summary>
    ///     Measures each child again that receives less than the length that it needs, and determines the size across the orientation.
    /// </summary>
    /// <param name="availableSize">The available size of the panel.</param>
    /// <param name="isHorizontal"><see langword="true" /> to shorten the width of a child; otherwise, <see langword="false" /> to shorten the height.</param>
    private void MeasureShortenedChildren(Size availableSize, bool isHorizontal)
    {
        _maxCrossLength = 0;

        var index = 0;
        foreach (var child in Children)
        {
            if (!child.IsVisible)
            {
                continue;
            }

            var receivedLength = _receivedLengths[index];
            if (receivedLength < _neededLengths[index])
            {
                child.Measure(isHorizontal ? availableSize.WithWidth(receivedLength) : availableSize.WithHeight(receivedLength));
            }

            _maxCrossLength = Math.Max(_maxCrossLength, GetLength(child.DesiredSize, !isHorizontal));
            index++;
        }
    }

    /// <summary>
    ///     Divides a length of the panel among the visible children.
    /// </summary>
    /// <param name="panelLength">The length of the panel with the spacing.</param>
    private void DistributeLength(double panelLength)
    {
        var scale = LayoutHelper.GetLayoutScale(this);
        var availableLength = Math.Max(panelLength - GetRoundedSpacing() * (_neededLengths.Count - 1), val2: 0);
        var isSpaceSufficient = _neededLengths.Sum() <= availableLength;
        var (equalLength, lengthToDistribute, distributedCount) = GetEqualLength(availableLength, isSpaceSufficient);

        _receivedLengths.Clear();
        foreach (var neededLength in _neededLengths)
        {
            var receivedLength = neededLength;
            if (isSpaceSufficient ? neededLength <= equalLength : neededLength >= equalLength)
            {
                // Each division rounds up: the first children take the remainder, one device pixel each
                receivedLength = lengthToDistribute / distributedCount;
                if (UseLayoutRounding)
                {
                    receivedLength = LayoutHelper.RoundLayoutValueUp(receivedLength, scale);
                }

                lengthToDistribute -= receivedLength;
                distributedCount--;
            }

            _receivedLengths.Add(receivedLength);
        }
    }

    /// <summary>
    ///     Gets the equal length of the children that don't take the length that they need.
    /// </summary>
    /// <param name="availableLength">The length of the panel without the spacing.</param>
    /// <param name="isSpaceSufficient"><see langword="true" /> if the sum of the needed lengths fits into <paramref name="availableLength" />; otherwise, <see langword="false" />.</param>
    /// <returns>The equal length, the length to distribute among these children, and their number.</returns>
    /// <remarks>
    ///     A child takes the length that it needs if this length is longer than the equal length in a sufficient space or shorter than the equal length in an insufficient space.
    ///     Each such child changes the equal length of the others.
    /// </remarks>
    private (double EqualLength, double LengthToDistribute, int DistributedCount) GetEqualLength(double availableLength, bool isSpaceSufficient)
    {
        var equalLength = availableLength / _neededLengths.Count;
        var previousCount = _neededLengths.Count;

        while (true)
        {
            var lengthToDistribute = availableLength;
            var distributedCount = 0;

            foreach (var neededLength in _neededLengths)
            {
                if (isSpaceSufficient ? neededLength <= equalLength : neededLength >= equalLength)
                {
                    distributedCount++;
                }
                else
                {
                    lengthToDistribute -= neededLength;
                }
            }

            if (distributedCount == previousCount || distributedCount == 0)
            {
                return (equalLength, lengthToDistribute, distributedCount);
            }

            // A rounding error of the division must not select a child again: the loop would never end
            var remainingLength = lengthToDistribute / distributedCount;
            equalLength = isSpaceSufficient ? Math.Min(equalLength, remainingLength) : Math.Max(equalLength, remainingLength);
            previousCount = distributedCount;
        }
    }
}
