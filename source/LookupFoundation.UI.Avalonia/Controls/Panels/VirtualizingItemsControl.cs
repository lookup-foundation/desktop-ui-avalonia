using Avalonia.Controls;

namespace LookupFoundation.UI.Avalonia.Controls;

/// <summary>
///     Represents an <see cref="ItemsControl" /> that virtualizes its items by default.
/// </summary>
/// <remarks>
///     The default items panel is a <see cref="VirtualizingWrapPanel" /> that arranges the items in rows from left to right.
///     The rows scroll vertically.
/// </remarks>
[PublicAPI]
public class VirtualizingItemsControl : ItemsControl
{
    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(VirtualizingItemsControl);
}
