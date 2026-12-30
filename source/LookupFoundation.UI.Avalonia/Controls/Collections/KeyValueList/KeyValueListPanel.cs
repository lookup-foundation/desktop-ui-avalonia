using Avalonia;
using Avalonia.Controls;
using Avalonia.VisualTree;

namespace LookupFoundation.UI.Avalonia.Controls;

/// <summary>
///     Represents the panel of a <see cref="KeyValueList" /> that gives the keys of all items the same width.
/// </summary>
internal sealed class KeyValueListPanel : StackPanel
{
    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize)
    {
        var items = Children.OfType<KeyValueItem>().Where(static item => item.IsVisible).ToArray();
        var minKeyWidth = this.FindAncestorOfType<KeyValueList>()?.MinKeyWidth ?? 0;
        var keyWidth = items.Select(static item => item.MeasureKey()).Append(minKeyWidth).Max();
        var columnSpacing = items.Select(static item => item.ColumnSpacing).Append(0).Max();

        // Two columns end when the keys have half of the width: https://every-layout.dev/layouts/sidebar/
        var isStacked = keyWidth + columnSpacing >= availableSize.Width / 2;

        foreach (var item in items)
        {
            item.UpdateKeyWidth(keyWidth, isStacked);
        }

        return base.MeasureOverride(availableSize);
    }
}
