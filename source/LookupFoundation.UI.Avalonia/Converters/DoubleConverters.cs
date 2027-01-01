// Portions of this file derive from WPF UI (https://github.com/lepoco/wpfui), copyright Leszek Pomianowski and WPF UI Contributors, licensed under the MIT license.
// See THIRD-PARTY-NOTICES.md in the repository root.

using Avalonia;
using Avalonia.Data.Converters;

namespace LookupFoundation.UI.Avalonia.Converters;

/// <summary>
///     Provides value converters that operate on <see cref="double" /> values.
/// </summary>
[PublicAPI]
public static class DoubleConverters
{
    /// <summary>
    ///     Converts a <see cref="double" /> to a uniform <see cref="CornerRadius" /> of half its value, rounded down.
    /// </summary>
    public static readonly IValueConverter ToCornerRadius = new FuncValueConverter<double, CornerRadius>(static value => new CornerRadius(Math.Floor(value / 2)));

    /// <summary>
    ///     Converts a <see cref="double" /> to <see langword="true" /> when it is greater than zero, such as the vertical offset of a scroll viewer that shows scrolled content.
    /// </summary>
    public static readonly IValueConverter IsPositive = new FuncValueConverter<double, bool>(static value => value > 0);
}
