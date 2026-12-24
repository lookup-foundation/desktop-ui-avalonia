// Portions of this file derive from Avalonia (https://github.com/AvaloniaUI/Avalonia), copyright AvaloniaUI OÜ, licensed under the MIT license.
// The type copies Avalonia.Utilities.MathUtilities, an internal type of Avalonia.Base.
// See THIRD-PARTY-NOTICES.md in the repository root.

namespace LookupFoundation.UI.Avalonia.Controls;

/// <summary>
///     Provides comparisons of <see cref="double" /> values with the tolerance of the Avalonia layout system.
/// </summary>
internal static class MathUtilities
{
    /// <summary>
    ///     The smallest value for which <c>1.0 + DoubleEpsilon != 1.0</c>.
    /// </summary>
    private const double DoubleEpsilon = 2.2204460492503131e-016;

    /// <summary>
    ///     Gets a value indicating whether two values are equal within the tolerance.
    /// </summary>
    /// <param name="firstValue">The first value to compare.</param>
    /// <param name="secondValue">The second value to compare.</param>
    /// <returns><see langword="true" /> if the values differ by less than the tolerance; otherwise, <see langword="false" />.</returns>
    public static bool AreClose(double firstValue, double secondValue)
    {
        // Two equal infinities are close.
        // The tolerance check below fails for them.
        // ReSharper disable once CompareOfFloatsByEqualityOperator
        if (firstValue == secondValue)
        {
            return true;
        }

        var tolerance = (Math.Abs(firstValue) + Math.Abs(secondValue) + 10.0) * DoubleEpsilon;
        var difference = firstValue - secondValue;

        return -tolerance < difference && tolerance > difference;
    }

    /// <summary>
    ///     Gets a value indicating whether the first value is less than the second value or equal to it within the tolerance.
    /// </summary>
    /// <param name="firstValue">The first value to compare.</param>
    /// <param name="secondValue">The second value to compare.</param>
    /// <returns><see langword="true" /> if the first value is less than the second value or close to it; otherwise, <see langword="false" />.</returns>
    public static bool LessThanOrClose(double firstValue, double secondValue)
    {
        return firstValue < secondValue || AreClose(firstValue, secondValue);
    }
}
