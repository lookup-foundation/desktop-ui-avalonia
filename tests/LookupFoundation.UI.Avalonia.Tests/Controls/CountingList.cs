using System.Collections;
using System.Collections.Specialized;

namespace LookupFoundation.UI.Avalonia.Tests.Controls;

/// <summary>
///     Represents a list of numbers that counts every read of an item through the indexer or an enumeration and reports its changes.
/// </summary>
internal sealed class CountingList(IEnumerable<int> items) : IList, IReadOnlyList<int>, INotifyCollectionChanged
{
    private readonly List<int> _items = [.. items];

    /// <summary>
    ///     Gets the number of item reads since the creation of the list or the last call to <see cref="ResetReads" />.
    /// </summary>
    public int ReadCount { get; private set; }

    public event NotifyCollectionChangedEventHandler? CollectionChanged;

    public int Count => _items.Count;

    public bool IsReadOnly => false;

    public bool IsFixedSize => false;

    public bool IsSynchronized => false;

    public object SyncRoot => this;

    public int this[int index]
    {
        get
        {
            ReadCount++;

            return _items[index];
        }
    }

    object? IList.this[int index]
    {
        get => this[index];
        set => throw new NotSupportedException();
    }

    public void ResetReads()
    {
        ReadCount = 0;
    }

    public void RemoveAt(int index)
    {
        var item = _items[index];
        _items.RemoveAt(index);
        CollectionChanged?.Invoke(this, new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Remove, item, index));
    }

    public IEnumerator<int> GetEnumerator()
    {
        foreach (var item in _items)
        {
            ReadCount++;

            yield return item;
        }
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    public int Add(object? value)
    {
        throw new NotSupportedException();
    }

    public void Clear()
    {
        throw new NotSupportedException();
    }

    public bool Contains(object? value)
    {
        return value is int number && IndexOf(number) >= 0;
    }

    public int IndexOf(object? value)
    {
        return value is int number ? IndexOf(number) : -1;
    }

    public void Insert(int index, object? value)
    {
        throw new NotSupportedException();
    }

    public void Remove(object? value)
    {
        throw new NotSupportedException();
    }

    public void CopyTo(Array array, int index)
    {
        throw new NotSupportedException();
    }

    private int IndexOf(int number)
    {
        for (var index = 0; index < _items.Count; index++)
        {
            ReadCount++;
            if (_items[index] == number)
            {
                return index;
            }
        }

        return -1;
    }
}
