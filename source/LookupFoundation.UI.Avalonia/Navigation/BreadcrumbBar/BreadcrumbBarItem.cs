using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Input;

namespace LookupFoundation.UI.Avalonia.Navigation;

/// <summary>
///     Represents an item of a <see cref="BreadcrumbBar" />: an entry of the path, the ellipsis that opens the overflow flyout, or an entry of that flyout.
/// </summary>
/// <remarks>
///     <para>
///         Only the breadcrumb bar creates its items.
///         An entry of the path shows its content followed by a chevron.
///         The last entry shows its content without a chevron and doesn't respond to clicks.
///     </para>
///     <para>
///         A click, or Enter or Space while the item has focus, invokes the item.
///     </para>
/// </remarks>
[PseudoClasses(LastPseudoClass, EllipsisPseudoClass, DropDownPseudoClass, PressedPseudoClass)]
[PublicAPI]
public class BreadcrumbBarItem : ContentControl
{
    /// <summary>
    ///     The pseudo-class of the last entry of the path.
    /// </summary>
    /// <remarks>The last entry shows no chevron.</remarks>
    private const string LastPseudoClass = ":last";

    /// <summary>
    ///     The pseudo-class of the ellipsis that opens the overflow flyout.
    /// </summary>
    private const string EllipsisPseudoClass = ":ellipsis";

    /// <summary>
    ///     The pseudo-class of an entry of the overflow flyout.
    /// </summary>
    private const string DropDownPseudoClass = ":drop-down";

    /// <summary>
    ///     The pseudo-class of the item while the left mouse button presses it.
    /// </summary>
    private const string PressedPseudoClass = ":pressed";

    /// <summary>
    ///     A value indicating whether the left mouse button pressed the item and has not been released yet.
    /// </summary>
    private bool _isPressed;

    /// <summary>
    ///     Gets or sets the breadcrumb bar that receives the invocations of the item.
    /// </summary>
    internal BreadcrumbBar? Owner { get; set; }

    /// <summary>
    ///     Gets or sets the position of the item in the items of the breadcrumb bar, for an entry of the overflow flyout.
    /// </summary>
    internal int DropDownIndex { get; set; }

    /// <summary>
    ///     Gets or sets the role of the item in the breadcrumb bar.
    /// </summary>
    internal BreadcrumbBarItemKind Kind
    {
        get;
        set
        {
            field = value;
            PseudoClasses.Set(LastPseudoClass, value == BreadcrumbBarItemKind.Last);
            PseudoClasses.Set(EllipsisPseudoClass, value == BreadcrumbBarItemKind.Ellipsis);
            PseudoClasses.Set(DropDownPseudoClass, value == BreadcrumbBarItemKind.DropDown);
        }
    }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(BreadcrumbBarItem);

    /// <summary>
    ///     Invokes the item.
    /// </summary>
    /// <remarks>
    ///     An entry raises <see cref="BreadcrumbBar.ItemClicked" />.
    ///     The ellipsis opens the overflow flyout.
    ///     The last entry of the path does nothing.
    /// </remarks>
    internal void Invoke()
    {
        Owner?.OnItemInvoked(this);
    }

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer()
    {
        return new BreadcrumbBarItemAutomationPeer(this);
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs eventArgs)
    {
        base.OnKeyDown(eventArgs);

        if (eventArgs.Handled || eventArgs.Key is not (Key.Enter or Key.Space))
        {
            return;
        }

        Invoke();
        eventArgs.Handled = true;
    }

    /// <inheritdoc />
    protected override void OnPointerPressed(PointerPressedEventArgs eventArgs)
    {
        base.OnPointerPressed(eventArgs);

        if (eventArgs.Handled || !eventArgs.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            return;
        }

        SetPressed(true);
        eventArgs.Pointer.Capture(this);
        eventArgs.Handled = true;
    }

    /// <inheritdoc />
    protected override void OnPointerReleased(PointerReleasedEventArgs eventArgs)
    {
        base.OnPointerReleased(eventArgs);

        if (!_isPressed || eventArgs.InitialPressMouseButton != MouseButton.Left)
        {
            return;
        }

        SetPressed(false);
        eventArgs.Pointer.Capture(null);
        eventArgs.Handled = true;

        var position = eventArgs.GetPosition(this);
        if (new Rect(Bounds.Size).Contains(position))
        {
            Invoke();
        }
    }

    /// <inheritdoc />
    protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs eventArgs)
    {
        base.OnPointerCaptureLost(eventArgs);
        SetPressed(false);
    }

    /// <inheritdoc />
    protected override void OnLostFocus(FocusChangedEventArgs eventArgs)
    {
        base.OnLostFocus(eventArgs);
        SetPressed(false);
    }

    private void SetPressed(bool isPressed)
    {
        _isPressed = isPressed;
        PseudoClasses.Set(PressedPseudoClass, isPressed);
    }
}
