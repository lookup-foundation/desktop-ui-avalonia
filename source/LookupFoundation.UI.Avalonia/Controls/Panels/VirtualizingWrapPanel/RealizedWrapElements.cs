// Portions of this file derive from Avalonia (https://github.com/AvaloniaUI/Avalonia), copyright AvaloniaUI OÜ, licensed under the MIT license.
// See THIRD-PARTY-NOTICES.md in the repository root.

using Avalonia.Controls;
using Avalonia.Layout;

namespace LookupFoundation.UI.Avalonia.Controls;

/// <summary>
///     Represents the realized elements of a <see cref="VirtualizingWrapPanel" />: one contiguous range of elements with the position and the measured size of each element.
/// </summary>
/// <remarks>
///     The indexes follow the items that are inserted into or removed from the source collection.
///     The collection recycles the elements by range.
/// </remarks>
internal sealed class RealizedWrapElements
{
    /// <summary>
    ///     The realized elements in source order, with <see langword="null" /> for an inserted item that is not realized yet.
    /// </summary>
    private List<Control?>? _elements;

    /// <summary>
    ///     The source-collection index of the first realized element.
    /// </summary>
    private int _firstIndex;

    /// <summary>
    ///     The position of each realized element in the panel, in the order of the elements.
    /// </summary>
    private List<FlowVector>? _positions;

    /// <summary>
    ///     The measured size of each realized element, in the order of the elements.
    /// </summary>
    private List<FlowVector>? _sizes;

    /// <summary>
    ///     Gets the number of realized elements.
    /// </summary>
    public int Count => _elements?.Count ?? 0;

    /// <summary>
    ///     Gets the index of the first realized element, or -1 when no element is realized.
    /// </summary>
    public int FirstIndex => _elements?.Count > 0 ? _firstIndex : -1;

    /// <summary>
    ///     Gets the index of the last realized element, or -1 when no element is realized.
    /// </summary>
    public int LastIndex => _elements?.Count > 0 ? _firstIndex + _elements.Count - 1 : -1;

    /// <summary>
    ///     Gets the realized elements.
    /// </summary>
    public IReadOnlyList<Control?> Elements => _elements ??= [];

    /// <summary>
    ///     Gets the positions of the realized elements in the panel.
    /// </summary>
    public IReadOnlyList<FlowVector> Positions => _positions ??= [];

    /// <summary>
    ///     Gets the measured sizes of the realized elements.
    /// </summary>
    public IReadOnlyList<FlowVector> Sizes => _sizes ??= [];

    /// <summary>
    ///     Adds a realized element at the start or the end of the realized range.
    /// </summary>
    /// <param name="index">The index of the element in the source collection.</param>
    /// <param name="element">The element.</param>
    /// <param name="position">The position of the element in the panel.</param>
    /// <param name="size">The measured size of the element.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="index" /> is negative.</exception>
    /// <exception cref="NotSupportedException"><paramref name="index" /> is not adjacent to the realized range.</exception>
    public void Add(int index, Control element, FlowVector position, FlowVector size)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(index);

        _elements ??= [];
        _positions ??= [];
        _sizes ??= [];

        if (Count == 0)
        {
            _elements.Add(element);
            _positions.Add(position);
            _sizes.Add(size);
            _firstIndex = index;
        }
        else if (index == LastIndex + 1)
        {
            _elements.Add(element);
            _positions.Add(position);
            _sizes.Add(size);
        }
        else if (index == FirstIndex - 1)
        {
            --_firstIndex;
            _elements.Insert(index: 0, element);
            _positions.Insert(index: 0, position);
            _sizes.Insert(index: 0, size);
        }
        else
        {
            throw new NotSupportedException($"The item index {index} is not adjacent to the realized elements {FirstIndex}-{LastIndex}. Add an element at the start or the end of the realized range.");
        }
    }

    /// <summary>
    ///     Gets the realized element of the specified source-collection index.
    /// </summary>
    /// <param name="index">The index of the item in the source collection.</param>
    /// <returns>The element, or <see langword="null" /> when the item is not realized.</returns>
    public Control? GetElement(int index)
    {
        var elementIndex = index - FirstIndex;
        if (elementIndex >= 0 && elementIndex < _elements?.Count)
        {
            return _elements[elementIndex];
        }

        return null;
    }

    /// <summary>
    ///     Gets the position of the realized element of the specified source-collection index.
    /// </summary>
    /// <param name="index">The index of the item in the source collection.</param>
    /// <returns>The position in the panel, or <see langword="null" /> when the item is not realized.</returns>
    public FlowVector? GetElementPosition(int index)
    {
        return GetAt(_positions, index - FirstIndex);
    }

    /// <summary>
    ///     Gets the measured size of the realized element of the specified source-collection index.
    /// </summary>
    /// <param name="index">The index of the item in the source collection.</param>
    /// <returns>The measured size, or <see langword="null" /> when the item is not realized.</returns>
    public FlowVector? GetElementSize(int index)
    {
        return GetAt(_sizes, index - FirstIndex);
    }

    /// <summary>
    ///     Gets the source-collection index of the specified element.
    /// </summary>
    /// <param name="element">The element to find.</param>
    /// <returns>The index, or -1 when the element is not realized.</returns>
    public int GetIndex(Control element)
    {
        return _elements?.IndexOf(element) is { } index and >= 0 ? index + FirstIndex : -1;
    }

    /// <summary>
    ///     Calculates the average measured size of the realized elements.
    /// </summary>
    /// <param name="orientation">The orientation of the main axis of the result.</param>
    /// <returns>The average size, or <see langword="null" /> when no realized element has a measured size.</returns>
    public FlowVector? GetAverageSize(Orientation orientation)
    {
        if (_sizes is null || _sizes.Count == 0)
        {
            return null;
        }

        double mainSum = 0, crossSum = 0;
        var count = 0;

        foreach (var size in _sizes)
        {
            if (!size.HasPositiveLengths)
            {
                continue;
            }

            mainSum += size.Main;
            crossSum += size.Cross;
            count++;
        }

        if (count == 0)
        {
            return null;
        }

        return new FlowVector(orientation)
        {
            Main = mainSum / count,
            Cross = crossSum / count
        };
    }

    /// <summary>
    ///     Shifts the realized elements after items are inserted into the source collection.
    /// </summary>
    /// <param name="index">The source-collection index of the first inserted item.</param>
    /// <param name="count">The number of inserted items.</param>
    /// <param name="updateElementIndex">The action that receives an element, its previous index, and its new index.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="index" /> is negative.</exception>
    public void ItemsInserted(int index, int count, Action<Control, int, int> updateElementIndex)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(index);

        if (_elements is null || _elements.Count == 0)
        {
            return;
        }

        var first = FirstIndex;
        var realizedIndex = index - first;

        if (realizedIndex >= Count)
        {
            return;
        }

        var elementCount = _elements.Count;
        var start = Math.Max(realizedIndex, val2: 0);
        var newIndex = realizedIndex + count;

        for (var elementIndex = start; elementIndex < elementCount; ++elementIndex)
        {
            if (_elements[elementIndex] is { } element)
            {
                updateElementIndex(element, newIndex - count, newIndex);
            }

            ++newIndex;
        }

        if (realizedIndex < 0)
        {
            _firstIndex += count;
            return;
        }

        var unmeasured = new FlowVector(Orientation.Horizontal, double.NaN, double.NaN);
        var unmeasuredSlots = new FlowVector[count];
        Array.Fill(unmeasuredSlots, unmeasured);

        _elements.InsertRange(realizedIndex, new Control?[count]);
        _positions!.InsertRange(realizedIndex, unmeasuredSlots);
        _sizes!.InsertRange(realizedIndex, unmeasuredSlots);
    }

    /// <summary>
    ///     Recycles and shifts the realized elements after items are removed from the source collection.
    /// </summary>
    /// <param name="index">The source-collection index of the first removed item.</param>
    /// <param name="count">The number of removed items.</param>
    /// <param name="updateElementIndex">The action that receives an element, its previous index, and its new index.</param>
    /// <param name="recycleElement">The action that recycles the element of a removed item.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="index" /> is negative.</exception>
    public void ItemsRemoved(
        int index,
        int count,
        Action<Control, int, int> updateElementIndex,
        Action<Control> recycleElement)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(index);

        if (_elements is null || _elements.Count == 0)
        {
            return;
        }

        var first = FirstIndex;
        var last = LastIndex;
        var startIndex = index - first;
        var endIndex = index + count - first;

        if (endIndex < 0)
        {
            _firstIndex -= count;

            var newIndex = _firstIndex;
            foreach (var element in _elements)
            {
                if (element is not null)
                {
                    updateElementIndex(element, newIndex - count, newIndex);
                }

                ++newIndex;
            }
        }
        else if (startIndex < _elements.Count)
        {
            var start = Math.Max(startIndex, val2: 0);
            var end = Math.Min(endIndex, _elements.Count);

            for (var elementIndex = start; elementIndex < end; ++elementIndex)
            {
                if (_elements[elementIndex] is { } element)
                {
                    _elements[elementIndex] = null;
                    recycleElement(element);
                }
            }

            _elements.RemoveRange(start, end - start);
            _positions!.RemoveRange(start, end - start);
            _sizes!.RemoveRange(start, end - start);

            if (startIndex <= 0 && end < last)
            {
                _firstIndex = first = index;
            }

            end = _elements.Count;
            var newIndex = first + start;
            for (var elementIndex = start; elementIndex < end; ++elementIndex)
            {
                if (_elements[elementIndex] is { } element)
                {
                    updateElementIndex(element, newIndex + count, newIndex);
                }

                ++newIndex;
            }
        }
    }

    /// <summary>
    ///     Recycles every realized element after the source collection is reset.
    /// </summary>
    /// <param name="recycleElement">The action that recycles an element.</param>
    public void ItemsReset(Action<Control> recycleElement)
    {
        if (_elements is null || _elements.Count == 0)
        {
            return;
        }

        for (var elementIndex = 0; elementIndex < _elements.Count; elementIndex++)
        {
            if (_elements[elementIndex] is { } element)
            {
                _elements[elementIndex] = null;
                recycleElement(element);
            }
        }

        _firstIndex = 0;
        _elements.Clear();
        _positions?.Clear();
        _sizes?.Clear();
    }

    /// <summary>
    ///     Recycles the realized elements before the specified source-collection index.
    /// </summary>
    /// <param name="index">The index of the first item that remains realized.</param>
    /// <param name="recycleElement">The action that recycles an element at its source-collection index.</param>
    public void RecycleElementsBefore(int index, Action<Control, int> recycleElement)
    {
        if (_elements is not { Count: > 0 } || index <= FirstIndex)
        {
            return;
        }

        if (index > LastIndex)
        {
            RecycleAllElements(recycleElement);
            return;
        }

        var endIndex = index - FirstIndex;

        for (var elementIndex = 0; elementIndex < endIndex; ++elementIndex)
        {
            if (_elements[elementIndex] is { } element)
            {
                _elements[elementIndex] = null;
                recycleElement(element, elementIndex + FirstIndex);
            }
        }

        _elements.RemoveRange(index: 0, endIndex);
        _positions!.RemoveRange(index: 0, endIndex);
        _sizes!.RemoveRange(index: 0, endIndex);
        _firstIndex = index;
    }

    /// <summary>
    ///     Recycles the realized elements after the specified source-collection index.
    /// </summary>
    /// <param name="index">The index of the last item that remains realized.</param>
    /// <param name="recycleElement">The action that recycles an element at its source-collection index.</param>
    public void RecycleElementsAfter(int index, Action<Control, int> recycleElement)
    {
        if (_elements is not { Count: > 0 } || index >= LastIndex)
        {
            return;
        }

        if (index < FirstIndex)
        {
            RecycleAllElements(recycleElement);
            return;
        }

        var startIndex = index + 1 - FirstIndex;
        var count = _elements.Count;

        for (var elementIndex = startIndex; elementIndex < count; ++elementIndex)
        {
            if (_elements[elementIndex] is { } element)
            {
                _elements[elementIndex] = null;
                recycleElement(element, elementIndex + FirstIndex);
            }
        }

        _elements.RemoveRange(startIndex, _elements.Count - startIndex);
        _positions!.RemoveRange(startIndex, _positions.Count - startIndex);
        _sizes!.RemoveRange(startIndex, _sizes.Count - startIndex);
    }

    /// <summary>
    ///     Recycles every realized element.
    /// </summary>
    /// <param name="recycleElement">The action that recycles an element at its source-collection index.</param>
    public void RecycleAllElements(Action<Control, int> recycleElement)
    {
        if (_elements is null || _elements.Count == 0)
        {
            return;
        }

        for (var elementIndex = 0; elementIndex < _elements.Count; elementIndex++)
        {
            if (_elements[elementIndex] is { } element)
            {
                _elements[elementIndex] = null;
                recycleElement(element, elementIndex + FirstIndex);
            }
        }

        _firstIndex = 0;
        _elements.Clear();
        _positions?.Clear();
        _sizes?.Clear();
    }

    private static FlowVector? GetAt(List<FlowVector>? values, int elementIndex)
    {
        if (values is null || elementIndex < 0)
        {
            return null;
        }

        return elementIndex < values.Count ? values[elementIndex] : null;
    }

    /// <summary>
    ///     Clears the elements without recycling them, for the reuse of the collection as the buffer of the next measure pass.
    /// </summary>
    public void ResetForReuse()
    {
        _firstIndex = 0;
        _elements?.Clear();
        _positions?.Clear();
        _sizes?.Clear();
    }
}
