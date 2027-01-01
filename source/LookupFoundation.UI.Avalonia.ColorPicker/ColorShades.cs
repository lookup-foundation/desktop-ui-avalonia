using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace LookupFoundation.UI.Avalonia.ColorPicker;

/// <summary>
///     Represents the content of a color picker with the class <c>shades</c>: the code of the color between its lighter and darker shades.
/// </summary>
/// <remarks>Escape in the palette of the picker restores the color from before the palette opened.</remarks>
internal sealed class ColorShades : Grid
{
    private Flyout? _palette;
    private HsvColor _previousColor;

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs eventArgs)
    {
        base.OnAttachedToVisualTree(eventArgs);

        _palette = this.FindAncestorOfType<DropDownButton>()?.Flyout as Flyout;
        _palette?.Opened += OnPaletteOpened;
        (_palette?.Content as Control)?.AddHandler(KeyDownEvent, OnPaletteKeyDown, RoutingStrategies.Tunnel);
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs eventArgs)
    {
        base.OnDetachedFromVisualTree(eventArgs);

        _palette?.Opened -= OnPaletteOpened;
        (_palette?.Content as Control)?.RemoveHandler(KeyDownEvent, OnPaletteKeyDown);
        _palette = null;
    }

    private void OnPaletteOpened(object? sender, EventArgs eventArgs)
    {
        _previousColor = ((ColorView)TemplatedParent!).HsvColor;
    }

    private void OnPaletteKeyDown(object? sender, KeyEventArgs eventArgs)
    {
        if (eventArgs.Key is Key.Escape)
        {
            TemplatedParent!.SetCurrentValue(ColorView.HsvColorProperty, _previousColor);
        }
    }
}
