using Avalonia.Layout;

namespace LookupFoundation.UI.Avalonia.Controls;

/// <summary>
///     Provides extension methods for <see cref="Layoutable" />.
/// </summary>
internal static class LayoutableExtensions
{
    /// <summary>
    ///     Defines extensions for <see cref="Layoutable" />.
    /// </summary>
    /// <param name="control">The control that arranges its children.</param>
    extension(Layoutable control)
    {
        /// <summary>
        ///     Rounds a length or a position to a device pixel if the control uses layout rounding.
        /// </summary>
        /// <param name="value">The length or the position.</param>
        /// <returns>The rounded value, or the value itself if the control doesn't use layout rounding.</returns>
        public double RoundToPixel(double value)
        {
            return control.UseLayoutRounding ? LayoutHelper.RoundLayoutValue(value, LayoutHelper.GetLayoutScale(control)) : value;
        }
    }
}
