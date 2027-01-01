using Avalonia;

namespace LookupFoundation.UI.Avalonia.Tests;

/// <summary>
///     Contains extension members for <see cref="Visual" />.
/// </summary>
internal static class VisualExtensions
{
    /// <summary>
    ///     Defines extensions for <see cref="Visual" />.
    /// </summary>
    /// <param name="visual">The element.</param>
    extension(Visual visual)
    {
        /// <summary>
        ///     Gets the bounds of the element in the coordinates of another element.
        /// </summary>
        /// <param name="ancestor">An element that contains this one.</param>
        /// <returns>The bounds.</returns>
        public Rect GetBoundsIn(Visual ancestor)
        {
            return new Rect(visual.Bounds.Size).TransformToAABB(visual.TransformToVisual(ancestor)!.Value);
        }
    }
}
