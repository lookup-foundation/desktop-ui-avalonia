// Portions of this file derive from VirtualizingWrapPanel (https://github.com/sbaeumlisberger/VirtualizingWrapPanel), copyright S. Bäumlisberger, licensed under the MIT license.
// Portions of this file derive from Avalonia (https://github.com/AvaloniaUI/Avalonia), copyright AvaloniaUI OÜ, licensed under the MIT license.
// See THIRD-PARTY-NOTICES.md in the repository root.

using System.Collections;
using System.Collections.Specialized;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.VisualTree;

namespace LookupFoundation.UI.Avalonia.Controls;

/// <summary>
///     Represents a virtualizing panel that arranges items one after another along one axis and starts a new line when the current line is full.
/// </summary>
/// <remarks>
///     <para>The following properties set the layout of the items:</para>
///     <list type="bullet">
///         <item>
///             <description><see cref="IsVariableItemSizeEnabled" /> arranges items of different sizes.</description>
///         </item>
///         <item>
///             <description><see cref="ItemAlignment" /> aligns the items of different sizes on the cross axis of a line.</description>
///         </item>
///         <item>
///             <description><see cref="IsGridLayoutEnabled" /> divides each line by the number of items that fit in it or by the number of items in it.</description>
///         </item>
///         <item>
///             <description><see cref="SpacingMode" /> distributes the free space of a line.</description>
///         </item>
///         <item>
///             <description><see cref="IsItemStretchingEnabled" /> stretches the items over the free space of a line.</description>
///         </item>
///     </list>
///     <para>
///         The surrounding <see cref="ScrollViewer" /> scrolls the panel and reports the viewport through <see cref="Layoutable.EffectiveViewportChanged" />.
///         The panel arranges its children at absolute positions and reports the full extent of the content as its desired size.
///         The realization and the recycling of the elements follow <see cref="VirtualizingStackPanel" />.
///     </para>
/// </remarks>
public sealed partial class VirtualizingWrapPanel : VirtualizingPanel
{
    /// <summary>
    ///     The viewport value that marks a viewport that is not known yet.
    /// </summary>
    private static readonly Rect InvalidViewport = new(double.PositiveInfinity, double.PositiveInfinity, width: 0, height: 0);

    /// <summary>
    ///     The recycle key of an item that is its own container.
    /// </summary>
    private static readonly object ItemIsItsOwnContainer = new();

    /// <summary>
    ///     The item size assumed while no item is measured.
    /// </summary>
    private static readonly Size FallbackItemSize = new(width: 48, height: 48);

    /// <summary>
    ///     The measured size of each item across measure passes.
    /// </summary>
    /// <remarks>The panel positions an off-screen item at its cached size without a new measure.</remarks>
    private readonly Dictionary<object, Size> _itemSizesCache = new();

    /// <summary>
    ///     The cached delegate that recycles an element that moves out of the realized range.
    /// </summary>
    private readonly Action<Control, int> _recycleElement;

    /// <summary>
    ///     The cached delegate that recycles the element of a removed item.
    /// </summary>
    private readonly Action<Control> _recycleElementOnItemRemoved;

    /// <summary>
    ///     The cached delegate that reports the new index of a realized element to the container generator.
    /// </summary>
    private readonly Action<Control, int, int> _updateElementIndex;

    /// <summary>
    ///     The average of the cached item sizes, or <see langword="null" /> when the average is out of date.
    /// </summary>
    private Size? _averageItemSizeCache;

    /// <summary>
    ///     A value indicating whether a measure or an arrange pass runs.
    /// </summary>
    /// <remarks>The panel ignores viewport changes and scrolling into view during the pass.</remarks>
    private bool _isInLayout;

    /// <summary>
    ///     The buffer that collects the realized range of a measure pass and then swaps with the realized elements.
    /// </summary>
    private RealizedWrapElements? _measureElements;

    /// <summary>
    ///     The elements realized by the last measure pass, with their positions and sizes.
    /// </summary>
    private RealizedWrapElements? _realizedElements;

    /// <summary>
    ///     The recycled containers by recycle key, or <see langword="null" /> until a container is recycled.
    /// </summary>
    private Dictionary<object, Stack<Control>>? _recyclePool;

    /// <summary>
    ///     The element that <see cref="ScrollIntoView" /> creates for an item outside the realized range, or <see langword="null" /> when no such element waits.
    /// </summary>
    /// <remarks>
    ///     The measure pass that realizes <see cref="_scrollToIndex" /> adopts the element into the realized elements.
    ///     <see cref="ScrollIntoView" /> recycles the element when no measure pass adopts it.
    /// </remarks>
    private Control? _scrollToElement;

    /// <summary>
    ///     The index of the item of <see cref="_scrollToElement" />, or -1 when no such element waits.
    /// </summary>
    private int _scrollToIndex = -1;

    /// <summary>
    ///     The scroll viewer that hosts the panel and takes its children as scroll anchor candidates, or <see langword="null" /> while the panel is detached.
    /// </summary>
    private ScrollViewer? _scrollViewer;

    /// <summary>
    ///     The measured size of the first item, or <see langword="null" /> until it is measured.
    /// </summary>
    /// <remarks>While the items share one size, the panel sizes every item to this size.</remarks>
    private Size? _sizeOfFirstItem;

    /// <summary>
    ///     The index of the first realized item, or -1 when nothing is realized.
    /// </summary>
    private int _startIndex = -1;

    /// <summary>
    ///     The visible part of the panel, or <see cref="InvalidViewport" /> until it is known.
    /// </summary>
    private Rect _viewport = InvalidViewport;

    static VirtualizingWrapPanel()
    {
        AffectsMeasure<VirtualizingWrapPanel>(OrientationProperty, ItemSizeProperty, IsVariableItemSizeEnabledProperty, CacheLengthProperty);
        AffectsArrange<VirtualizingWrapPanel>(SpacingModeProperty, IsItemStretchingEnabledProperty, ItemAlignmentProperty, IsGridLayoutEnabledProperty);
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="VirtualizingWrapPanel" /> class.
    /// </summary>
    public VirtualizingWrapPanel()
    {
        _recycleElement = RecycleElement;
        _recycleElementOnItemRemoved = RecycleElementOnItemRemoved;
        _updateElementIndex = UpdateElementIndex;
        EffectiveViewportChanged += OnEffectiveViewportChanged;
    }

    /// <summary>
    ///     Gets or sets the axis along which the items flow before they wrap.
    /// </summary>
    /// <value>Defaults to <see cref="Orientation.Horizontal" />.</value>
    [GeneratedStyledProperty(AddOwnerFrom = typeof(StackPanel), DefaultValue = Orientation.Horizontal)]
    public partial Orientation Orientation { get; set; }

    /// <summary>
    ///     Gets or sets the fixed size of every item.
    /// </summary>
    /// <value>Defaults to an empty size: the panel measures the realized items.</value>
    /// <remarks>A size with a width or a height that is not positive counts as unset.</remarks>
    [GeneratedStyledProperty]
    public partial Size ItemSize { get; set; }

    /// <summary>
    ///     Gets or sets a value indicating whether the items can differ in size.
    /// </summary>
    /// <value>Defaults to <see langword="false" />: the panel sizes every item to the first realized item.</value>
    /// <remarks>
    ///     The panel positions an off-screen item at the average size of the measured items.
    /// </remarks>
    [GeneratedStyledProperty]
    public partial bool IsVariableItemSizeEnabled { get; set; }

    /// <summary>
    ///     Gets or sets the alignment of the items on the cross axis of each line.
    /// </summary>
    /// <value>Defaults to <see cref="VirtualizingWrapPanelItemAlignment.Start" />.</value>
    /// <remarks>The alignment applies only while <see cref="IsVariableItemSizeEnabled" /> is <see langword="true" />.</remarks>
    [GeneratedStyledProperty]
    public partial VirtualizingWrapPanelItemAlignment ItemAlignment { get; set; }

    /// <summary>
    ///     Gets or sets the distribution of the free space of each line.
    /// </summary>
    /// <value>Defaults to <see cref="VirtualizingWrapPanelSpacingMode.Uniform" />.</value>
    [GeneratedStyledProperty(DefaultValue = VirtualizingWrapPanelSpacingMode.Uniform)]
    public partial VirtualizingWrapPanelSpacingMode SpacingMode { get; set; }

    /// <summary>
    ///     Gets or sets a value indicating whether the items stretch over the free space of each line.
    /// </summary>
    /// <value>Defaults to <see langword="false" />.</value>
    [GeneratedStyledProperty]
    public partial bool IsItemStretchingEnabled { get; set; }

    /// <summary>
    ///     Gets or sets a value indicating whether the items of a line take the columns of a grid.
    /// </summary>
    /// <value>
    ///     Defaults to <see langword="true" />: the panel divides each line by the number of items that fit in it.
    ///     <see langword="false" /> divides each line by the number of items in it.
    /// </value>
    /// <remarks>The grid applies only while <see cref="IsVariableItemSizeEnabled" /> is <see langword="false" />.</remarks>
    [GeneratedStyledProperty(DefaultValue = true)]
    public partial bool IsGridLayoutEnabled { get; set; }

    /// <summary>
    ///     Gets or sets the part of the viewport realized before and after the viewport, as a multiple of the viewport length.
    /// </summary>
    /// <value>
    ///     Defaults to 1: the panel realizes one viewport before and one after the visible items.
    ///     A value of 0 realizes only the visible items.
    ///     A negative value counts as 0.
    /// </value>
    /// <remarks>
    ///     A larger value realizes more items for a short scroll and realizes every buffered item again after a long jump.
    /// </remarks>
    [GeneratedStyledProperty(DefaultValue = 1.0)]
    public partial double CacheLength { get; set; }

    /// <summary>
    ///     Gets the index of the first realized element, or -1 when no element is realized.
    /// </summary>
    public int FirstRealizedIndex => _realizedElements?.FirstIndex ?? -1;

    /// <summary>
    ///     Gets the index of the last realized element, or -1 when no element is realized.
    /// </summary>
    public int LastRealizedIndex => _realizedElements?.LastIndex ?? -1;

    /// <summary>
    ///     Gets a value indicating whether the items flow horizontally before they wrap.
    /// </summary>
    private bool IsHorizontal => Orientation == Orientation.Horizontal;

    /// <summary>
    ///     Gets a value indicating whether <see cref="ItemSize" /> sets a fixed size for every item.
    /// </summary>
    private bool HasItemSize => ItemSize is { Width: > 0, Height: > 0 };

    [GeneratedAttachedProperty]
    private static partial object? GetRecycleKey(Control element);

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize)
    {
        var items = Items;

        if (items.Count == 0)
        {
            _realizedElements?.RecycleAllElements(_recycleElement);
            _startIndex = -1;
            return default;
        }

        _isInLayout = true;

        try
        {
            _realizedElements ??= new RealizedWrapElements();
            _measureElements ??= new RealizedWrapElements();
            _averageItemSizeCache = null;

            var viewport = _viewport != InvalidViewport ? _viewport : new Rect();

            var rowLength = GetMain(availableSize);
            if (!double.IsFinite(rowLength) || rowLength <= 0)
            {
                var viewportMainLength = GetMain(viewport.Size);
                rowLength = double.IsFinite(viewportMainLength) && viewportMainLength > 0 ? viewportMainLength : 0;
            }

            var viewportCrossStart = GetCross(viewport.Position);
            var viewportCrossLength = GetCross(viewport.Size);

            double startOffset;
            double endOffset;
            if (!double.IsFinite(viewportCrossLength) || viewportCrossLength <= 0)
            {
                // While the viewport is unknown, the measure realizes only the first line.
                startOffset = 0;
                endOffset = 0;
            }
            else
            {
                var bufferLength = viewportCrossLength * Math.Max(CacheLength, val2: 0);
                startOffset = Math.Max(viewportCrossStart - bufferLength, val2: 0);
                endOffset = viewportCrossStart + viewportCrossLength + bufferLength;
            }

            RealizeAndVirtualize(items, rowLength, startOffset, endOffset);

            return CalculateDesiredSize(items, rowLength);
        }
        finally
        {
            _isInLayout = false;
        }
    }

    /// <inheritdoc />
    protected override Size ArrangeOverride(Size finalSize)
    {
        if (_realizedElements is null)
        {
            return finalSize;
        }

        _isInLayout = true;

        try
        {
            var rowLength = GetMain(finalSize);
            var count = _realizedElements.Count;
            var rowStart = 0;

            while (rowStart < count)
            {
                var rowCrossPosition = _realizedElements.Positions[rowStart].Cross;
                var rowEnd = rowStart + 1;
                while (rowEnd < count && MathUtilities.AreClose(_realizedElements.Positions[rowEnd].Cross, rowCrossPosition))
                {
                    rowEnd++;
                }

                ArrangeLine(rowLength, rowStart, rowEnd, rowCrossPosition);
                rowStart = rowEnd;
            }

            return finalSize;
        }
        finally
        {
            _isInLayout = false;
        }
    }

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs eventArgs)
    {
        base.OnAttachedToVisualTree(eventArgs);
        _scrollViewer = this.FindAncestorOfType<ScrollViewer>();
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs eventArgs)
    {
        base.OnDetachedFromVisualTree(eventArgs);
        _scrollViewer = null;
    }

    /// <inheritdoc />
    protected override void OnItemsChanged(IReadOnlyList<object?> items, NotifyCollectionChangedEventArgs eventArgs)
    {
        InvalidateMeasure();
        RecycleScrollToElement();

        if (_realizedElements is null)
        {
            return;
        }

        switch (eventArgs.Action)
        {
            case NotifyCollectionChangedAction.Add:
                _realizedElements.ItemsInserted(eventArgs.NewStartingIndex, eventArgs.NewItems!.Count, _updateElementIndex);
                break;
            case NotifyCollectionChangedAction.Remove:
                _realizedElements.ItemsRemoved(eventArgs.OldStartingIndex, eventArgs.OldItems!.Count, _updateElementIndex,
                    _recycleElementOnItemRemoved);

                RemoveCachedSizes(eventArgs.OldItems);
                break;
            case NotifyCollectionChangedAction.Replace:
                _realizedElements.ItemsRemoved(eventArgs.OldStartingIndex, eventArgs.OldItems!.Count, _updateElementIndex,
                    _recycleElementOnItemRemoved);

                _realizedElements.ItemsInserted(eventArgs.NewStartingIndex, eventArgs.NewItems!.Count, _updateElementIndex);
                RemoveCachedSizes(eventArgs.OldItems);
                break;
            case NotifyCollectionChangedAction.Move:
                _realizedElements.ItemsRemoved(eventArgs.OldStartingIndex, eventArgs.OldItems!.Count, _updateElementIndex,
                    _recycleElementOnItemRemoved);

                _realizedElements.ItemsInserted(eventArgs.NewStartingIndex, eventArgs.NewItems!.Count, _updateElementIndex);
                break;
            case NotifyCollectionChangedAction.Reset:
                _realizedElements.ItemsReset(_recycleElementOnItemRemoved);
                _itemSizesCache.Clear();
                _averageItemSizeCache = null;
                _sizeOfFirstItem = null;
                break;
        }
    }

    /// <inheritdoc />
    protected override IEnumerable<Control> GetRealizedContainers()
    {
        return _realizedElements?.Elements.Where(element => element is not null)!;
    }

    /// <inheritdoc />
    protected override Control? ContainerFromIndex(int index)
    {
        if (index < 0 || index >= Items.Count)
        {
            return null;
        }

        if (index == _scrollToIndex)
        {
            return _scrollToElement;
        }

        if (_realizedElements?.GetElement(index) is { } realized)
        {
            return realized;
        }

        if (Items[index] is Control control && GetRecycleKey(control) == ItemIsItsOwnContainer)
        {
            return control;
        }

        return null;
    }

    /// <inheritdoc />
    protected override int IndexFromContainer(Control container)
    {
        if (container == _scrollToElement)
        {
            return _scrollToIndex;
        }

        return _realizedElements?.GetIndex(container) ?? -1;
    }

    /// <inheritdoc />
    protected override Control? ScrollIntoView(int index)
    {
        var items = Items;

        if (_isInLayout || !IsEffectivelyVisible)
        {
            return null;
        }

        if (index < 0 || index >= items.Count)
        {
            return null;
        }

        if (_realizedElements?.GetElement(index) is { } realized)
        {
            realized.BringIntoView();
            return realized;
        }

        if (VisualRoot?.GetLayoutManager() is not { } layoutManager)
        {
            return null;
        }

        // The element stays out of the realized elements until a measure pass realizes its index and adopts it.
        var element = GetOrCreateElement(items, index);
        var upfront = GetUpfrontKnownItemSize();
        element.Measure(upfront ?? Size.Infinity);
        var size = upfront ?? element.DesiredSize;

        var rowLength = ResolveRowLength();
        var offset = FindItemOffset(items, index, rowLength);
        element.Arrange(CreateRect(offset.Main, offset.Cross, GetMain(size), GetCross(size)));

        _scrollToElement = element;
        _scrollToIndex = index;

        element.BringIntoView();
        layoutManager.ExecuteLayoutPass();
        InvalidateMeasure();
        layoutManager.ExecuteLayoutPass();

        // An element that no measure pass adopted would stay a child at its estimated position, over the realized elements.
        if (element == _scrollToElement)
        {
            _scrollToElement = null;
            _scrollToIndex = -1;
            RecycleElement(element, index);
            return null;
        }

        // A change of the items during the layout recycles the element before a measure pass adopts it.
        return IndexFromContainer(element) >= 0 ? element : null;
    }

    /// <inheritdoc />
    protected override IInputElement? GetControl(NavigationDirection direction, IInputElement? from, bool wrap)
    {
        var count = Items.Count;

        if (count == 0 || from is not Control fromControl)
        {
            return null;
        }

        var fromIndex = IndexFromContainer(fromControl);
        var toIndex = fromIndex;

        switch (direction)
        {
            case NavigationDirection.First:
                toIndex = 0;
                break;
            case NavigationDirection.Last:
                toIndex = count - 1;
                break;
            case NavigationDirection.Next:
                ++toIndex;
                break;
            case NavigationDirection.Previous:
                --toIndex;
                break;
            case NavigationDirection.Left:
                if (IsHorizontal)
                {
                    --toIndex;
                }

                break;
            case NavigationDirection.Right:
                if (IsHorizontal)
                {
                    ++toIndex;
                }

                break;
            case NavigationDirection.Up:
                if (!IsHorizontal)
                {
                    --toIndex;
                }

                break;
            case NavigationDirection.Down:
                if (!IsHorizontal)
                {
                    ++toIndex;
                }

                break;
            default:
                return null;
        }

        if (fromIndex == toIndex)
        {
            return from;
        }

        if (wrap)
        {
            if (toIndex < 0)
            {
                toIndex = count - 1;
            }
            else if (toIndex >= count)
            {
                toIndex = 0;
            }
        }

        return ScrollIntoView(toIndex);
    }

    private void RealizeAndVirtualize(IReadOnlyList<object?> items, double rowLength, double startOffset,
        double endOffset)
    {
        var (startIndex, startMain, startCross) = FindStartIndex(items, rowLength, startOffset);
        _startIndex = startIndex;

        if (startIndex < 0)
        {
            _realizedElements!.RecycleAllElements(_recycleElement);
            SwapMeasureBuffer();
            return;
        }

        // A measure from the first item takes the reference size from that item again.
        if (startIndex == 0)
        {
            _sizeOfFirstItem = null;
        }

        double mainPosition = startMain, crossPosition = startCross, rowCrossLength = 0;
        var itemsInRow = 0;
        var endIndex = startIndex;

        for (var index = startIndex; index < items.Count; index++)
        {
            var item = items[index];
            var element = GetOrCreateElement(items, index);

            var upfront = GetUpfrontKnownItemSize();
            element.Measure(upfront ?? Size.Infinity);
            var size = upfront ?? element.DesiredSize;

            if (IsVariableItemSizeEnabled && item is not null)
            {
                _itemSizesCache[item] = size;
            }

            if (!IsVariableItemSizeEnabled && _sizeOfFirstItem is null)
            {
                _sizeOfFirstItem = size;
            }

            var itemMainLength = GetMain(size);
            var itemCrossLength = GetCross(size);

            if (IsRowFull(itemsInRow, mainPosition, itemMainLength, rowLength))
            {
                mainPosition = 0;
                crossPosition += rowCrossLength;
                rowCrossLength = 0;
                itemsInRow = 0;
            }

            _measureElements!.Add(
                index,
                element,
                new FlowVector(Orientation) { Main = mainPosition, Cross = crossPosition },
                new FlowVector(Orientation) { Main = itemMainLength, Cross = itemCrossLength });

            mainPosition += itemMainLength;
            rowCrossLength = Math.Max(rowCrossLength, itemCrossLength);
            itemsInRow++;
            endIndex = index;

            if (crossPosition > endOffset)
            {
                break;
            }
        }

        _realizedElements!.RecycleElementsBefore(startIndex, _recycleElement);
        _realizedElements!.RecycleElementsAfter(endIndex, _recycleElement);

        SwapMeasureBuffer();
    }

    private void SwapMeasureBuffer()
    {
        (_measureElements, _realizedElements) = (_realizedElements, _measureElements);
        _measureElements!.ResetForReuse();
    }

    private (int index, double startMain, double startCross) FindStartIndex(IReadOnlyList<object?> items, double rowLength,
        double startOffset)
    {
        if (items.Count == 0)
        {
            return (-1, 0, 0);
        }

        if (startOffset <= 0)
        {
            return (0, 0, 0);
        }

        double mainPosition = 0, crossPosition = 0, rowCrossLength = 0;
        var itemsInRow = 0;
        var indexOfFirstRowItem = 0;

        for (var itemIndex = 0; itemIndex < items.Count; itemIndex++)
        {
            var size = GetAssumedItemSize(items[itemIndex]);
            var itemMainLength = GetMain(size);
            var itemCrossLength = GetCross(size);

            if (IsRowFull(itemsInRow, mainPosition, itemMainLength, rowLength))
            {
                mainPosition = 0;
                crossPosition += rowCrossLength;
                rowCrossLength = 0;
                itemsInRow = 0;
                indexOfFirstRowItem = itemIndex;
            }

            mainPosition += itemMainLength;
            rowCrossLength = Math.Max(rowCrossLength, itemCrossLength);
            itemsInRow++;

            if (crossPosition + rowCrossLength > startOffset)
            {
                return (indexOfFirstRowItem, 0, crossPosition);
            }
        }

        // When the offset is past the end, the measure realizes the last line.
        return (indexOfFirstRowItem, 0, crossPosition);
    }

    private Size CalculateDesiredSize(IReadOnlyList<object?> items, double rowLength)
    {
        if (_startIndex < 0)
        {
            return default;
        }

        return !IsVariableItemSizeEnabled && (_sizeOfFirstItem is not null || HasItemSize)
            ? CalculateExtentForUniformItems(items, rowLength)
            : CalculateExtentForDifferentItems(items, rowLength);
    }

    private Size CalculateExtentForUniformItems(IReadOnlyList<object?> items, double rowLength)
    {
        var itemSize = HasItemSize ? ItemSize : _sizeOfFirstItem!.Value;
        var itemMainLength = GetMain(itemSize);
        var itemCrossLength = GetCross(itemSize);

        var itemsPerRow = Math.Min(GetItemsPerRow(rowLength, itemMainLength), items.Count);
        var crossExtent = Math.Ceiling((double)items.Count / itemsPerRow) * itemCrossLength;
        var mainExtent = itemsPerRow * itemMainLength;

        return CreateSize(mainExtent, crossExtent);
    }

    private Size CalculateExtentForDifferentItems(IReadOnlyList<object?> items, double rowLength)
    {
        double mainPosition = 0, crossPosition = 0, rowCrossLength = 0, maximumMainLength = 0;
        var itemsInRow = 0;

        foreach (var item in items)
        {
            var size = GetAssumedItemSize(item);
            var itemMainLength = GetMain(size);
            var itemCrossLength = GetCross(size);

            if (IsRowFull(itemsInRow, mainPosition, itemMainLength, rowLength))
            {
                mainPosition = 0;
                crossPosition += rowCrossLength;
                rowCrossLength = 0;
                itemsInRow = 0;
            }

            mainPosition += itemMainLength;
            maximumMainLength = Math.Max(maximumMainLength, mainPosition);
            rowCrossLength = Math.Max(rowCrossLength, itemCrossLength);
            itemsInRow++;
        }

        return CreateSize(maximumMainLength, crossPosition + rowCrossLength);
    }

    /// <summary>
    ///     Gets a value indicating whether the current row has no space for the next item.
    /// </summary>
    /// <param name="itemsInRow">The number of items in the current row.</param>
    /// <param name="mainPosition">The position of the next item along the main axis.</param>
    /// <param name="itemMainLength">The length of the next item along the main axis.</param>
    /// <param name="rowLength">The length of the row along the main axis.</param>
    /// <returns><see langword="true" /> if the next item starts a new row; otherwise, <see langword="false" />.</returns>
    /// <remarks>
    ///     A row of items of one size ends after the number of items that <see cref="GetItemsPerRow" /> returns.
    ///     A row of items of different sizes ends before the first item that ends past the row by more than the error of the floating-point arithmetic.
    /// </remarks>
    private bool IsRowFull(int itemsInRow, double mainPosition, double itemMainLength, double rowLength)
    {
        if (itemsInRow == 0)
        {
            return false;
        }

        if (!IsVariableItemSizeEnabled)
        {
            return itemsInRow >= GetItemsPerRow(rowLength, itemMainLength);
        }

        return !MathUtilities.LessThanOrClose(mainPosition + itemMainLength, rowLength);
    }

    /// <summary>
    ///     Gets the number of items of one length that fit in a row.
    /// </summary>
    /// <param name="rowLength">The length of the row along the main axis.</param>
    /// <param name="itemMainLength">The length of each item along the main axis.</param>
    /// <returns>The number of items, at least 1, or <see cref="int.MaxValue" /> when the row has no end or the items have no length.</returns>
    /// <remarks>
    ///     The measure, the arrange, and the extent of items of one size take the number of items in a row from this method.
    ///     The items fit when their total length exceeds the row by no more than the error of the floating-point arithmetic.
    /// </remarks>
    private static int GetItemsPerRow(double rowLength, double itemMainLength)
    {
        if (!double.IsFinite(rowLength) || itemMainLength <= 0)
        {
            return int.MaxValue;
        }

        var itemsPerRow = Math.Max(Math.Floor(rowLength / itemMainLength), val2: 1);

        // The quotient of lengths that fill the row exactly can fall below the whole number of items: 129.6 / 21.6 is 5.999999999999999.
        if (MathUtilities.LessThanOrClose((itemsPerRow + 1) * itemMainLength, rowLength))
        {
            itemsPerRow++;
        }

        return (int)itemsPerRow;
    }

    private void ArrangeLine(double rowLength, int rowStart, int rowEnd, double lineCrossPosition)
    {
        var elements = _realizedElements!;
        var childCount = rowEnd - rowStart;
        var firstChildMainLength = elements.Sizes[rowStart].Main;

        double summedMainLength;
        double extraMainLength = 0;
        int itemsPerRow;

        if (IsVariableItemSizeEnabled)
        {
            summedMainLength = 0;
            for (var elementIndex = rowStart; elementIndex < rowEnd; elementIndex++)
            {
                summedMainLength += elements.Sizes[elementIndex].Main;
            }

            itemsPerRow = childCount;

            if (IsItemStretchingEnabled)
            {
                extraMainLength = (rowLength - summedMainLength) / childCount;
                summedMainLength = rowLength;
            }
        }
        else
        {
            itemsPerRow = IsGridLayoutEnabled && double.IsFinite(rowLength) && firstChildMainLength > 0
                ? GetItemsPerRow(rowLength, firstChildMainLength)
                : childCount;

            if (IsItemStretchingEnabled)
            {
                var firstChild = elements.Elements[rowStart];
                var maximumMainLength = IsHorizontal
                    ? firstChild?.MaxWidth ?? double.PositiveInfinity
                    : firstChild?.MaxHeight ?? double.PositiveInfinity;

                var stretchedChildMainLength = Math.Min(rowLength / itemsPerRow, maximumMainLength);
                stretchedChildMainLength = Math.Max(stretchedChildMainLength, firstChildMainLength);
                extraMainLength = stretchedChildMainLength - firstChildMainLength;
                summedMainLength = itemsPerRow * stretchedChildMainLength;
            }
            else
            {
                summedMainLength = itemsPerRow * firstChildMainLength;
            }
        }

        double innerSpacing = 0, outerSpacing = 0;
        if (summedMainLength < rowLength)
        {
            CalculateRowSpacing(rowLength, itemsPerRow, summedMainLength, SpacingMode, out innerSpacing, out outerSpacing);
        }

        double lineCrossLength = 0;
        for (var elementIndex = rowStart; elementIndex < rowEnd; elementIndex++)
        {
            lineCrossLength = Math.Max(lineCrossLength, elements.Sizes[elementIndex].Cross);
        }

        var mainPosition = outerSpacing;

        for (var elementIndex = rowStart; elementIndex < rowEnd; elementIndex++)
        {
            var child = elements.Elements[elementIndex];
            var childMainLength = elements.Sizes[elementIndex].Main;

            if (child is not null)
            {
                var arrangedMainLength = childMainLength + extraMainLength;
                var crossSize = GetArrangeSizeCrossAxis(child, elements.Sizes[elementIndex].Cross, lineCrossLength);
                var crossPosition = GetArrangePositionCrossAxis(crossSize, lineCrossPosition, lineCrossLength);
                child.Arrange(CreateRect(mainPosition, crossPosition, arrangedMainLength, crossSize));
                _scrollViewer?.RegisterAnchorCandidate(child);
            }

            mainPosition += childMainLength + extraMainLength + innerSpacing;
        }
    }

    private double GetArrangePositionCrossAxis(double childCrossSize, double lineCrossPosition, double lineCrossLength)
    {
        return ItemAlignment switch
        {
            VirtualizingWrapPanelItemAlignment.End => lineCrossPosition + (lineCrossLength - childCrossSize),
            VirtualizingWrapPanelItemAlignment.Center => lineCrossPosition + (lineCrossLength - childCrossSize) / 2,
            _ => lineCrossPosition
        };
    }

    private double GetArrangeSizeCrossAxis(Control child, double childCrossSize, double lineCrossLength)
    {
        if (ItemAlignment != VirtualizingWrapPanelItemAlignment.Stretch)
        {
            return childCrossSize;
        }

        if (IsHorizontal && double.IsNaN(child.Height))
        {
            return Math.Min(lineCrossLength, child.MaxHeight);
        }

        if (!IsHorizontal && double.IsNaN(child.Width))
        {
            return Math.Min(lineCrossLength, child.MaxWidth);
        }

        return lineCrossLength;
    }

    private static void CalculateRowSpacing(
        double rowWidth, int itemsPerRow, double summedItemWidth,
        VirtualizingWrapPanelSpacingMode spacingMode,
        out double innerSpacing, out double outerSpacing)
    {
        var unusedWidth = Math.Max(val1: 0, rowWidth - summedItemWidth);

        switch (spacingMode)
        {
            case VirtualizingWrapPanelSpacingMode.Uniform:
                innerSpacing = outerSpacing = unusedWidth / (itemsPerRow + 1);
                break;
            case VirtualizingWrapPanelSpacingMode.BetweenItemsOnly:
                innerSpacing = unusedWidth / Math.Max(itemsPerRow - 1, val2: 1);
                outerSpacing = 0;
                break;
            case VirtualizingWrapPanelSpacingMode.StartAndEndOnly:
                innerSpacing = 0;
                outerSpacing = unusedWidth / 2;
                break;
            case VirtualizingWrapPanelSpacingMode.None:
            default:
                innerSpacing = 0;
                outerSpacing = 0;
                break;
        }
    }

    private Size? GetUpfrontKnownItemSize()
    {
        if (HasItemSize)
        {
            return ItemSize;
        }

        if (!IsVariableItemSizeEnabled && _sizeOfFirstItem is { } first)
        {
            return first;
        }

        return null;
    }

    private Size GetAssumedItemSize(object? item)
    {
        if (GetUpfrontKnownItemSize() is { } upfront)
        {
            return upfront;
        }

        if (item is not null && _itemSizesCache.TryGetValue(item, out var cached))
        {
            return cached;
        }

        return GetAverageItemSize();
    }

    private Size GetAverageItemSize()
    {
        if (HasItemSize)
        {
            return ItemSize;
        }

        if (!IsVariableItemSizeEnabled)
        {
            return _sizeOfFirstItem ?? FallbackItemSize;
        }

        return _averageItemSizeCache ??= CalculateAverageItemSize();
    }

    private Size CalculateAverageItemSize()
    {
        if (_itemSizesCache.Count > 0)
        {
            return new Size(
                Math.Round(_itemSizesCache.Values.Average(size => size.Width)),
                Math.Round(_itemSizesCache.Values.Average(size => size.Height)));
        }

        return FallbackItemSize;
    }

    /// <summary>
    ///     Removes the cached sizes of the items that left the list.
    /// </summary>
    /// <remarks>
    ///     The work is proportional to the removed items, not to the list.
    ///     An equal item that stays in the list loses its cached size too.
    ///     The panel measures it again when it is realized.
    /// </remarks>
    private void RemoveCachedSizes(IList removedItems)
    {
        if (_itemSizesCache.Count == 0)
        {
            return;
        }

        foreach (var item in removedItems)
        {
            if (item is not null)
            {
                _itemSizesCache.Remove(item);
            }
        }

        _averageItemSizeCache = null;
    }

    private FlowVector FindItemOffset(IReadOnlyList<object?> items, int targetIndex, double rowLength)
    {
        double mainPosition = 0, crossPosition = 0, rowCrossLength = 0;
        var itemsInRow = 0;

        for (var itemIndex = 0; itemIndex <= targetIndex && itemIndex < items.Count; itemIndex++)
        {
            var size = GetAssumedItemSize(items[itemIndex]);
            var itemMainLength = GetMain(size);
            var itemCrossLength = GetCross(size);

            if (IsRowFull(itemsInRow, mainPosition, itemMainLength, rowLength))
            {
                mainPosition = 0;
                crossPosition += rowCrossLength;
                rowCrossLength = 0;
                itemsInRow = 0;
            }

            if (itemIndex == targetIndex)
            {
                return new FlowVector(Orientation) { Main = mainPosition, Cross = crossPosition };
            }

            mainPosition += itemMainLength;
            rowCrossLength = Math.Max(rowCrossLength, itemCrossLength);
            itemsInRow++;
        }

        return new FlowVector(Orientation) { Main = mainPosition, Cross = crossPosition };
    }

    private double ResolveRowLength()
    {
        var viewportMainLength = GetMain(_viewport != InvalidViewport ? _viewport.Size : Bounds.Size);
        if (double.IsFinite(viewportMainLength) && viewportMainLength > 0)
        {
            return viewportMainLength;
        }

        var boundsMainLength = GetMain(Bounds.Size);
        return double.IsFinite(boundsMainLength) && boundsMainLength > 0 ? boundsMainLength : double.PositiveInfinity;
    }

    private Control GetOrCreateElement(IReadOnlyList<object?> items, int index)
    {
        if (_realizedElements?.GetElement(index) is { } realized)
        {
            return realized;
        }

        if (index == _scrollToIndex && _scrollToElement is { } scrollToElement)
        {
            _scrollToElement = null;
            _scrollToIndex = -1;
            return scrollToElement;
        }

        var item = items[index];
        var generator = ItemContainerGenerator!;

        if (generator.NeedsContainer(item, index, out var recycleKey))
        {
            return GetRecycledElement(item, index, recycleKey) ?? CreateElement(item, index, recycleKey);
        }

        return GetItemAsOwnContainer(item, index);
    }

    private Control GetItemAsOwnContainer(object? item, int index)
    {
        var controlItem = (Control)item!;
        var generator = ItemContainerGenerator!;

        if (!controlItem.IsSet(RecycleKeyProperty))
        {
            generator.PrepareItemContainer(controlItem, controlItem, index);
            AddInternalChild(controlItem);
            SetRecycleKey(controlItem, ItemIsItsOwnContainer);
            generator.ItemContainerPrepared(controlItem, item, index);
        }

        controlItem.SetCurrentValue(IsVisibleProperty, value: true);
        return controlItem;
    }

    private Control? GetRecycledElement(object? item, int index, object? recycleKey)
    {
        if (recycleKey is null)
        {
            return null;
        }

        var generator = ItemContainerGenerator!;

        if (_recyclePool?.TryGetValue(recycleKey, out var recyclePool) == true && recyclePool.Count > 0)
        {
            var recycled = recyclePool.Pop();
            recycled.SetCurrentValue(IsVisibleProperty, value: true);
            generator.PrepareItemContainer(recycled, item, index);
            AddInternalChild(recycled);
            generator.ItemContainerPrepared(recycled, item, index);
            return recycled;
        }

        return null;
    }

    private Control CreateElement(object? item, int index, object? recycleKey)
    {
        var generator = ItemContainerGenerator!;
        var container = generator.CreateContainer(item, index, recycleKey);

        SetRecycleKey(container, recycleKey);
        generator.PrepareItemContainer(container, item, index);
        AddInternalChild(container);
        generator.ItemContainerPrepared(container, item, index);

        return container;
    }

    private void RecycleElement(Control element, int index)
    {
        _scrollViewer?.UnregisterAnchorCandidate(element);

        var recycleKey = GetRecycleKey(element);

        if (recycleKey is null)
        {
            ItemContainerGenerator!.ClearItemContainer(element);
            RemoveInternalChild(element);
        }
        else if (recycleKey == ItemIsItsOwnContainer)
        {
            element.SetCurrentValue(IsVisibleProperty, value: false);
        }
        else
        {
            ItemContainerGenerator!.ClearItemContainer(element);
            PushToRecyclePool(recycleKey, element);
            element.SetCurrentValue(IsVisibleProperty, value: false);
            RemoveInternalChild(element);
        }
    }

    private void RecycleElementOnItemRemoved(Control element)
    {
        _scrollViewer?.UnregisterAnchorCandidate(element);

        var recycleKey = GetRecycleKey(element);

        if (recycleKey is null || recycleKey == ItemIsItsOwnContainer)
        {
            if (recycleKey is null)
            {
                ItemContainerGenerator!.ClearItemContainer(element);
            }

            RemoveInternalChild(element);
        }
        else
        {
            ItemContainerGenerator!.ClearItemContainer(element);
            PushToRecyclePool(recycleKey, element);
            element.SetCurrentValue(IsVisibleProperty, value: false);
            RemoveInternalChild(element);
        }
    }

    private void RecycleScrollToElement()
    {
        if (_scrollToElement is { } scrollToElement)
        {
            _scrollToElement = null;
            _scrollToIndex = -1;
            RecycleElementOnItemRemoved(scrollToElement);
        }
    }

    private void PushToRecyclePool(object recycleKey, Control element)
    {
        _recyclePool ??= new Dictionary<object, Stack<Control>>();

        if (!_recyclePool.TryGetValue(recycleKey, out var pool))
        {
            pool = new Stack<Control>();
            _recyclePool.Add(recycleKey, pool);
        }

        pool.Push(element);
    }

    private void UpdateElementIndex(Control element, int oldIndex, int newIndex)
    {
        ItemContainerGenerator!.ItemContainerIndexChanged(element, oldIndex, newIndex);
    }

    private void OnEffectiveViewportChanged(object? sender, EffectiveViewportChangedEventArgs eventArgs)
    {
        if (_isInLayout)
        {
            return;
        }

        var effectiveViewport = eventArgs.EffectiveViewport;

        if (effectiveViewport.Width <= 0 || effectiveViewport.Height <= 0)
        {
            return;
        }

        var oldViewport = _viewport;

        _viewport = double.IsFinite(effectiveViewport.Width)
                    && double.IsFinite(effectiveViewport.Height)
                    && effectiveViewport is { Right: > 0, Bottom: > 0 }
            ? effectiveViewport
            : effectiveViewport.Intersect(new Rect(Bounds.Size));

        if (!AreClose(oldViewport, _viewport))
        {
            InvalidateMeasure();
        }
    }

    private static bool AreClose(Rect firstViewport, Rect secondViewport)
    {
        return MathUtilities.AreClose(firstViewport.X, secondViewport.X)
               && MathUtilities.AreClose(firstViewport.Y, secondViewport.Y)
               && MathUtilities.AreClose(firstViewport.Right, secondViewport.Right)
               && MathUtilities.AreClose(firstViewport.Bottom, secondViewport.Bottom);
    }

    // The items flow along the main axis before they wrap.
    // The lines stack and scroll along the cross axis.
    private double GetMain(Size size)
    {
        return IsHorizontal ? size.Width : size.Height;
    }

    private double GetCross(Size size)
    {
        return IsHorizontal ? size.Height : size.Width;
    }

    private double GetCross(Point point)
    {
        return IsHorizontal ? point.Y : point.X;
    }

    private Size CreateSize(double mainLength, double crossLength)
    {
        return IsHorizontal ? new Size(mainLength, crossLength) : new Size(crossLength, mainLength);
    }

    private Rect CreateRect(double mainPosition, double crossPosition, double mainLength, double crossLength)
    {
        return IsHorizontal ? new Rect(mainPosition, crossPosition, mainLength, crossLength) : new Rect(crossPosition, mainPosition, crossLength, mainLength);
    }
}
