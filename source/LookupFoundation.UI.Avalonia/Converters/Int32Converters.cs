using Avalonia;
using Avalonia.Data.Converters;

namespace LookupFoundation.UI.Avalonia.Converters;

/// <summary>
///     Provides value converters that operate on <see cref="int" /> values.
/// </summary>
/// <remarks>
///     The converters take only an <see cref="int" />, such as the <c>Count</c> of a collection.
///     A value of another type, such as a <see cref="long" /> or a <see cref="double" />, converts to <see cref="AvaloniaProperty.UnsetValue" />.
///     <see cref="DoubleConverters" /> converts a <see cref="double" />.
/// </remarks>
[PublicAPI]
public static class Int32Converters
{
    /// <summary>
    ///     Converts an <see cref="int" /> integer to <see langword="true" /> when it is greater than zero, such as the <c>Count</c> of a collection that changes.
    /// </summary>
    public static readonly IValueConverter IsPositive = new FuncValueConverter<int, bool>(static value => value > 0);

    /// <summary>
    ///     Converts an <see cref="int" /> integer to <see langword="true" /> when it is zero, such as the <c>Count</c> of a collection that changes.
    /// </summary>
    public static readonly IValueConverter IsZero = new FuncValueConverter<int, bool>(static value => value == 0);
}
