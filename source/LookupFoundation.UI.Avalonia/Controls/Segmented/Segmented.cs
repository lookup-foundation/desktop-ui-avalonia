// Portions of this file derive from the Windows Community Toolkit (https://github.com/CommunityToolkit/Windows), copyright .NET Foundation and Contributors, licensed under the MIT license.
// See THIRD-PARTY-NOTICES.md in the repository root.

using Avalonia;
using Avalonia.Animation;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media.Transformation;
using Avalonia.VisualTree;

namespace LookupFoundation.UI.Avalonia.Controls;

/// <summary>
///     Represents a list of adjoining segments from which a person selects one.
/// </summary>
/// <remarks>
///     <para>
///         Assistive technology reads the control as a list with one selected segment through <see cref="SegmentedAutomationPeer" />.
///     </para>
///     <para>
///         The control is a single tab stop.
///         The arrow keys move the focus to the previous or the next segment and select it.
///         Home and End select the first and the last enabled segment.
///         With Ctrl or Cmd, these keys move only the focus.
///         Space or Enter selects the focused segment.
///     </para>
///     <para>
///         The control selects exactly one segment.
///         The first segment is selected until a person or a binding selects another.
///     </para>
///     <para>
///         Every segment has the length of the longest one.
///         In a control that stretches along <see cref="Orientation" />, the segments share the complete length.
///         If the length is too short, the longest segments shrink first.
///     </para>
///     <para>
///         The default <see cref="ItemsControl.ItemsPanel" /> is an <see cref="EqualPanel" /> along <see cref="Orientation" />.
///         To give each segment the length of its content, set <see cref="ItemsControl.ItemsPanel" /> to a <see cref="StackPanel" />.
///         The arrow keys work only with a panel that implements <see cref="INavigableContainer" />.
///     </para>
///     <para>
///         The template draws the selected fill once, as the <c>PART_SelectionIndicator</c> part under the segments.
///         The fill slides to a newly selected segment and takes its size.
///         Without the part, each segment draws the selected fill.
///     </para>
/// </remarks>
[TemplatePart(SelectionIndicatorPartName, typeof(Control))]
[PublicAPI]
public sealed partial class Segmented : SelectingItemsControl
{
    /// <summary>
    ///     The name of the template part that draws the selected fill under the segments.
    /// </summary>
    private const string SelectionIndicatorPartName = "PART_SelectionIndicator";

    /// <summary>
    ///     The bounds of the selected fill relative to its parent.
    /// </summary>
    private Rect _indicatedBounds;

    /// <summary>
    ///     The index of the segment under the selected fill, or -1 when the fill is hidden.
    /// </summary>
    private int _indicatedIndex = -1;

    /// <summary>
    ///     The part that draws the selected fill, or <see langword="null" /> when the template has none.
    /// </summary>
    private Control? _selectionIndicator;

    /// <summary>
    ///     The transitions of the selected fill from the template, applied only while the fill slides to another segment.
    /// </summary>
    private Transitions? _selectionIndicatorTransitions;

    static Segmented()
    {
        SelectionModeProperty.OverrideDefaultValue<Segmented>(SelectionMode.Single | SelectionMode.AlwaysSelected);
        KeyboardNavigation.TabNavigationProperty.OverrideDefaultValue<Segmented>(KeyboardNavigationMode.Once);
    }

    /// <summary>
    ///     Gets or sets the axis along which the control arranges its segments.
    /// </summary>
    /// <value>Defaults to <see cref="global::Avalonia.Layout.Orientation.Horizontal" />.</value>
    [GeneratedStyledProperty]
    public partial Orientation Orientation { get; set; }

    /// <inheritdoc />
    public override bool UpdateSelectionFromEvent(Control container, RoutedEventArgs eventArgs)
    {
        // Ctrl or Cmd toggles a segment: a toggle of the selected segment clears the selection and selects the first segment
        var isToggledOff = IndexFromContainer(container) == SelectedIndex && ItemSelectionEventTriggers.HasToggleSelectionModifier(container, eventArgs);

        return !isToggledOff && base.UpdateSelectionFromEvent(container, eventArgs);
    }

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer()
    {
        return new SegmentedAutomationPeer(this);
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs eventArgs)
    {
        if (eventArgs.Key.ToNavigationDirection() is { } keyDirection && ToSegmentDirection(keyDirection) is { } direction)
        {
            eventArgs.Handled |= MoveToSegment(eventArgs.Source, direction, eventArgs.KeyModifiers);
        }

        base.OnKeyDown(eventArgs);
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs eventArgs)
    {
        base.OnApplyTemplate(eventArgs);

        _selectionIndicator = eventArgs.NameScope.Find<Control>(SelectionIndicatorPartName);
        _selectionIndicatorTransitions = _selectionIndicator?.Transitions;
        _indicatedIndex = -1;

        foreach (var container in GetRealizedContainers())
        {
            if (container is SegmentedItem segmentedItem)
            {
                segmentedItem.UpdateSelectionIndicator(_selectionIndicator is not null);
            }
        }
    }

    /// <inheritdoc />
    protected override Size ArrangeOverride(Size finalSize)
    {
        var arrangedSize = base.ArrangeOverride(finalSize);
        UpdateSelectionIndicator();

        return arrangedSize;
    }

    /// <inheritdoc />
    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey)
    {
        return new SegmentedItem();
    }

    /// <inheritdoc />
    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey)
    {
        return NeedsContainer<SegmentedItem>(item, out recycleKey);
    }

    /// <inheritdoc />
    protected override void PrepareContainerForItemOverride(Control container, object? item, int index)
    {
        base.PrepareContainerForItemOverride(container, item, index);

        if (container is SegmentedItem segmentedItem)
        {
            segmentedItem.UpdateOrientation(Orientation);
            segmentedItem.UpdateSelectionIndicator(_selectionIndicator is not null);
        }
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == SelectedIndexProperty)
        {
            MarkSegmentWithoutContainer(change.GetOldValue<int>(), isSelected: false);
            MarkSegmentWithoutContainer(change.GetNewValue<int>(), isSelected: true);
            InvalidateArrange();
        }
        else if (change.Property == OrientationProperty)
        {
            foreach (var container in GetRealizedContainers())
            {
                if (container is SegmentedItem segmentedItem)
                {
                    segmentedItem.UpdateOrientation(Orientation);
                }
            }
        }
    }

    /// <summary>
    ///     Marks an inline segment while the control has no containers, for example in a closed flyout.
    /// </summary>
    /// <remarks>
    ///     The base class marks only a segment with a container.
    ///     When it creates the containers again, <see cref="SelectingItemsControl.IsSelectedProperty" /> of an inline segment replaces the selection of the control.
    /// </remarks>
    /// <param name="index">The index of the segment, or -1.</param>
    /// <param name="isSelected"><see langword="true" /> to mark the segment as selected; otherwise, <see langword="false" />.</param>
    private void MarkSegmentWithoutContainer(int index, bool isSelected)
    {
        if (index >= 0 && index < ItemCount && ContainerFromIndex(index) is null && ItemsView[index] is SegmentedItem segment)
        {
            segment.SetCurrentValue(IsSelectedProperty, isSelected);
        }
    }

    /// <summary>
    ///     Converts the direction of a key to the direction between the segments.
    /// </summary>
    /// <remarks>
    ///     Each arrow key moves to the previous or the next segment in either orientation.
    ///     A stack panel moves the focus only along its orientation.
    /// </remarks>
    /// <param name="direction">The direction of the key.</param>
    /// <returns>The direction between the segments, or <see langword="null" /> for a key that moves to no segment.</returns>
    private static NavigationDirection? ToSegmentDirection(NavigationDirection direction)
    {
        return direction switch
        {
            NavigationDirection.Left or NavigationDirection.Up => NavigationDirection.Previous,
            NavigationDirection.Right or NavigationDirection.Down => NavigationDirection.Next,
            NavigationDirection.First or NavigationDirection.Last => direction,
            _ => null
        };
    }

    /// <summary>
    ///     Moves the focus from the segment that contains the source of a key to another segment and selects it.
    /// </summary>
    /// <remarks>With Ctrl or Cmd, the method moves only the focus.</remarks>
    /// <param name="source">The source of the key.</param>
    /// <param name="direction">The direction between the segments.</param>
    /// <param name="keyModifiers">The modifier keys of the key.</param>
    /// <returns><see langword="true" /> if another segment received the focus; otherwise, <see langword="false" />.</returns>
    private bool MoveToSegment(object? source, NavigationDirection direction, KeyModifiers keyModifiers)
    {
        var isSelecting = (keyModifiers & (KeyModifiers.Control | KeyModifiers.Meta)) == 0;
        if (GetContainerFromEventSource(source) is not { } container || FindSegment(container, direction, isSelecting && WrapSelection) is not { } nextContainer)
        {
            return false;
        }

        if (isSelecting)
        {
            SelectedIndex = IndexFromContainer(nextContainer);
        }

        // MoveSelection of the base class focuses the segment without a navigation method, which hides the focus ring
        return nextContainer.Focus(NavigationMethod.Directional, keyModifiers);
    }

    /// <summary>
    ///     Finds the enabled segment in the specified direction from another segment.
    /// </summary>
    /// <param name="container">The segment from which the search starts.</param>
    /// <param name="direction">The direction between the segments.</param>
    /// <param name="wrap"><see langword="true" /> to continue from the opposite edge segment; otherwise, <see langword="false" />.</param>
    /// <returns>The found segment, or <see langword="null" /> when the direction has no enabled segment.</returns>
    private Control? FindSegment(Control container, NavigationDirection direction, bool wrap)
    {
        // GetNextControl continues from a disabled edge segment down or up, where a horizontal panel has no segment
        if (direction is NavigationDirection.First or NavigationDirection.Last)
        {
            var segments = GetRealizedContainers().Where(segment => segment is { Focusable: true, IsEffectivelyEnabled: true, IsEffectivelyVisible: true });

            return direction == NavigationDirection.First ? segments.FirstOrDefault() : segments.LastOrDefault();
        }

        return Presenter?.Panel is INavigableContainer panel ? GetNextControl(panel, direction, container, wrap) as Control : null;
    }

    private void UpdateSelectionIndicator()
    {
        if (_selectionIndicator?.GetVisualParent() is not { } indicatorParent)
        {
            return;
        }

        var selectedIndex = SelectedIndex;
        var container = selectedIndex >= 0 ? ContainerFromIndex(selectedIndex) : null;
        var origin = container is { IsVisible: true } ? container.TranslatePoint(point: default, indicatorParent) : null;
        if (container is null || origin is null)
        {
            _selectionIndicator.IsVisible = false;
            _indicatedIndex = -1;
            return;
        }

        var bounds = new Rect(origin.Value, container.Bounds.Size);
        if (selectedIndex == _indicatedIndex && bounds == _indicatedBounds)
        {
            return;
        }

        var isSliding = _indicatedIndex >= 0 && selectedIndex != _indicatedIndex;
        _selectionIndicator.Transitions = isSliding ? _selectionIndicatorTransitions : null;

        var translation = TransformOperations.CreateBuilder(1);
        translation.AppendTranslate(bounds.X, bounds.Y);

        _selectionIndicator.Width = bounds.Width;
        _selectionIndicator.Height = bounds.Height;
        _selectionIndicator.RenderTransform = translation.Build();
        _selectionIndicator.IsVisible = true;

        _indicatedIndex = selectedIndex;
        _indicatedBounds = bounds;
    }
}
