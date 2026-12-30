using Avalonia;
using Avalonia.Controls;

namespace LookupFoundation.UI.Avalonia.Tests.Controls;

/// <summary>
///     Represents a square child of a panel that records the sizes that the panel offers to it.
/// </summary>
/// <param name="neededLength">The width and the height of the child in an unlimited space.</param>
internal sealed class MeasuredChild(double neededLength) : Control
{
    /// <summary>
    ///     Gets the sizes that the panel offered, in the order of the measures.
    /// </summary>
    public List<Size> AvailableSizes { get; } = [];

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize)
    {
        AvailableSizes.Add(availableSize);
        return new Size(neededLength, neededLength);
    }
}
