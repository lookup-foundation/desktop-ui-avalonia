using Avalonia.Controls;

namespace LookupFoundation.UI.Avalonia.Markdown.Rendering;

/// <summary>
///     Marks the position between the marker of a list item and its text.
/// </summary>
/// <param name="depth">The number of the lists that contain the item.</param>
internal sealed class ListLineStart(int depth) : Control
{
    /// <summary>
    ///     Gets the number of the lists that contain the item.
    /// </summary>
    public int Depth => depth;
}
