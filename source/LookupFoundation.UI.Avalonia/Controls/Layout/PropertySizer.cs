// Portions of this file derive from the Windows Community Toolkit (https://github.com/CommunityToolkit/Windows), copyright .NET Foundation and Contributors, licensed under the MIT license.
// See THIRD-PARTY-NOTICES.md in the repository root.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;

namespace LookupFoundation.UI.Avalonia.Controls;

/// <summary>
///     Represents a splitter that changes a number, for example the width of a column, with the pointer and the arrow keys.
/// </summary>
/// <remarks>
///     <para>
///         The application binds <see cref="Binding" /> to the number and places the splitter at the edge that the number moves.
///         For two neighboring rows or columns of a grid, use <see cref="GridSplitter" />.
///     </para>
///     <para>When <see cref="Thumb.DragDelta" /> is raised, <see cref="Binding" /> contains the changed number.</para>
///     <para>If the application sets a number during a drag, for example in <see cref="InputElement.DoubleTapped" />, the splitter ignores the rest of the drag.</para>
/// </remarks>
[PublicAPI]
public partial class PropertySizer : Thumb
{
    /// <summary>
    ///     The position of the pointer in the window and the number at the start of the current drag.
    /// </summary>
    private (Point Position, double Number)? _dragStart;

    private bool _isChangingNumber;

    /// <summary>
    ///     Gets or sets the number that the splitter changes.
    /// </summary>
    /// <remarks>A binding of the property is two-way by default.</remarks>
    [GeneratedStyledProperty(DefaultBindingMode = BindingMode.TwoWay)]
    public partial double Binding { get; set; }

    /// <summary>
    ///     Gets or sets the smallest number that the splitter sets.
    /// </summary>
    /// <value>Defaults to 0.</value>
    /// <remarks>
    ///     The limit applies to a drag and to a key press, and not to a number that the application sets.
    ///     If the minimum is larger than <see cref="Maximum" />, the splitter sets the minimum.
    /// </remarks>
    [GeneratedStyledProperty]
    public partial double Minimum { get; set; }

    /// <summary>
    ///     Gets or sets the largest number that the splitter sets.
    /// </summary>
    /// <value>Defaults to <see cref="double.PositiveInfinity" />.</value>
    /// <remarks>The limit applies to a drag and to a key press, and not to a number that the application sets.</remarks>
    [GeneratedStyledProperty(DefaultValue = double.PositiveInfinity)]
    public partial double Maximum { get; set; }

    /// <summary>
    ///     Gets or sets the direction of the bar.
    /// </summary>
    /// <value>Defaults to <see cref="global::Avalonia.Layout.Orientation.Vertical" />.</value>
    /// <remarks>
    ///     A vertical bar moves to the left and to the right, with the pointer and with the Left and Right keys.
    ///     A horizontal bar moves up and down, with the pointer and with the Up and Down keys.
    /// </remarks>
    [GeneratedStyledProperty(DefaultValue = Orientation.Vertical)]
    public partial Orientation Orientation { get; set; }

    /// <summary>
    ///     Gets or sets the change of the number after a press of an arrow key.
    /// </summary>
    /// <value>Defaults to 8.</value>
    [GeneratedStyledProperty(DefaultValue = 8.0)]
    public partial double KeyboardIncrement { get; set; }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(PropertySizer);

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == BindingProperty && !_isChangingNumber)
        {
            _dragStart = null;
        }
    }

    /// <inheritdoc />
    protected override void OnPointerPressed(PointerPressedEventArgs eventArgs)
    {
        _dragStart = (eventArgs.GetPosition(relativeTo: null), Binding);

        base.OnPointerPressed(eventArgs);
    }

    /// <inheritdoc />
    protected override void OnPointerMoved(PointerEventArgs eventArgs)
    {
        if (_dragStart is var (position, number))
        {
            var movement = eventArgs.GetPosition(relativeTo: null) - position;
            SetNumber(number, Orientation is Orientation.Vertical ? movement.X : movement.Y);
        }

        base.OnPointerMoved(eventArgs);
    }

    /// <inheritdoc />
    protected override void OnDragCompleted(VectorEventArgs eventArgs)
    {
        _dragStart = null;

        base.OnDragCompleted(eventArgs);
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs eventArgs)
    {
        base.OnKeyDown(eventArgs);

        if (eventArgs.Handled || eventArgs.KeyModifiers != KeyModifiers.None)
        {
            return;
        }

        var direction = (Orientation, eventArgs.Key) switch
        {
            (Orientation.Vertical, Key.Left) or (Orientation.Horizontal, Key.Up) => -1,
            (Orientation.Vertical, Key.Right) or (Orientation.Horizontal, Key.Down) => 1,
            _ => 0
        };

        if (direction == 0)
        {
            return;
        }

        eventArgs.Handled = true;

        if (_dragStart is null)
        {
            SetNumber(Binding, direction * KeyboardIncrement);
        }
    }

    private void SetNumber(double start, double movement)
    {
        var isMirrored = Orientation is Orientation.Vertical && FlowDirection is FlowDirection.RightToLeft;
        var number = isMirrored ? start - movement : start + movement;

        _isChangingNumber = true;
        SetCurrentValue(BindingProperty, Math.Max(Minimum, Math.Min(Maximum, number)));
        _isChangingNumber = false;
    }
}
