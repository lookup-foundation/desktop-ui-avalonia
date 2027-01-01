using Avalonia;

namespace LookupFoundation.UI.Avalonia.Inspection;

/// <summary>
///     Provides extension methods for <see cref="Size" />.
/// </summary>
internal static class SizeExtensions
{
    /// <summary>
    ///     Defines extensions for <see cref="Size" />.
    /// </summary>
    /// <param name="drawingSize">The size of a drawing in its own units.</param>
    extension(Size drawingSize)
    {
        /// <summary>
        ///     Calculates the scale that fits the drawing into the available size.
        /// </summary>
        /// <param name="availableSize">The size of the area for the drawing.</param>
        /// <returns>The largest scale at which the drawing fits, or 1 for a drawing with the size of a point.</returns>
        public double CalculateScale(Size availableSize)
        {
            var horizontalScale = drawingSize.Width > 0 ? availableSize.Width / drawingSize.Width : double.PositiveInfinity;
            var verticalScale = drawingSize.Height > 0 ? availableSize.Height / drawingSize.Height : double.PositiveInfinity;
            var scale = Math.Min(horizontalScale, verticalScale);

            return double.IsInfinity(scale) ? 1 : scale;
        }
    }
}
