using Avalonia.Data.Converters;

namespace LookupFoundation.UI.Avalonia.Converters;

/// <summary>
///     Provides value converters that operate on <see cref="bool" /> values.
/// </summary>
[PublicAPI]
public static class BooleanConverters
{
    /// <summary>
    ///     Converts a <see cref="bool" /> to the <see cref="double" /> opacity that shows the element when the value is <see langword="true" /> and hides it when the value is <see langword="false" />.
    /// </summary>
    /// <remarks>Converting back interprets any non-zero opacity as <see langword="true" />.</remarks>
    public static readonly IValueConverter ToOpacity = new FuncValueConverter<bool, double>(
        static value => value ? 1 : 0,
        static opacity => opacity != 0);

    /// <summary>
    ///     Converts a <see cref="bool" /> to the index of the selected option in a control with two options, for example a <see cref="Controls.Segmented" />: 0 for <see langword="false" /> and 1 for <see langword="true" />.
    /// </summary>
    /// <remarks>Converting back interprets every index except 1 as <see langword="false" />.</remarks>
    public static readonly IValueConverter ToIndex = new FuncValueConverter<bool, int>(
        static value => value ? 1 : 0,
        static index => index == 1);
}
