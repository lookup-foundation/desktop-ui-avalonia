using Avalonia.Data.Converters;

namespace LookupFoundation.UI.Avalonia.Converters;

/// <summary>
///     Provides value converters that operate on <see cref="bool" /> values.
/// </summary>
public static class BooleanConverters
{
    /// <summary>
    ///     Converts a <see cref="bool" /> to the <see cref="double" /> opacity that shows the element when the value is <see langword="true" /> and hides it when the value is <see langword="false" />.
    /// </summary>
    /// <remarks>Converting back interprets any non-zero opacity as <see langword="true" />.</remarks>
    public static readonly IValueConverter ToOpacity = new FuncValueConverter<bool, double>(
        static value => value ? 1 : 0,
        static opacity => opacity != 0);
}
