using Avalonia;
using Avalonia.Controls;

namespace LookupFoundation.UI.Avalonia.Controls;

/// <summary>
///     Represents a list of keys with their values in two columns.
/// </summary>
/// <remarks>
///     <para>
///         The items are <see cref="KeyValueItem" /> controls, in XAML or from <see cref="ItemsControl.ItemsSource" />.
///         For bound items, set <see cref="ItemsControl.ItemContainerTheme" /> to a theme that binds <see cref="KeyValueItem.Key" /> and <see cref="KeyValueItem.Value" />.
///     </para>
///     <para>
///         The values of all items start at one line, after the longest key.
///         If the longest key and the space after it have half of the width of the list or more, each value is below its key.
///     </para>
///     <para>
///         The default <see cref="ItemsControl.ItemsPanel" /> aligns the values.
///         With another panel, each value starts after its own key.
///     </para>
/// </remarks>
[PublicAPI]
public sealed partial class KeyValueList : ItemsControl
{
    /// <summary>
    ///     Gets or sets the minimum width of the column with the keys.
    /// </summary>
    /// <value>Defaults to 0: the column is as wide as the longest key.</value>
    /// <remarks>Several lists with the same value start their values at one line if no key is wider.</remarks>
    [GeneratedStyledProperty]
    public partial double MinKeyWidth { get; set; }

    /// <inheritdoc />
    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey)
    {
        return new KeyValueItem();
    }

    /// <inheritdoc />
    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey)
    {
        return NeedsContainer<KeyValueItem>(item, out recycleKey);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == MinKeyWidthProperty)
        {
            ItemsPanelRoot?.InvalidateMeasure();
        }
    }
}
