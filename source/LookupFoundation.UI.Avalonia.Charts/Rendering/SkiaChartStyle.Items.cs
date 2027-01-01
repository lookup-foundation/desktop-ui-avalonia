using SkiaSharp;

namespace ProCharts.Skia;

/// <summary>
///     Represents the colors, the sizes, and the fonts of a chart.
/// </summary>
public sealed partial class SkiaChartStyle
{
    /// <summary>
    ///     Gets or sets the typeface of the texts.
    /// </summary>
    /// <value>Defaults to <see langword="null" />: the default typeface of Skia.</value>
    internal SKTypeface? Typeface { get; set; }

    /// <summary>
    ///     Gets or sets the radius of the corners at the data end of a column and a bar.
    /// </summary>
    internal float ItemCornerRadius { get; set; }

    /// <summary>
    ///     Gets or sets the largest space between two columns.
    /// </summary>
    /// <value>Defaults to <see langword="null" />: the space takes a quarter of the slot of a column.</value>
    internal float? ItemSpacing { get; set; }

    /// <summary>
    ///     Gets or sets the height of a bar at the bottom of its slot, under the name of the bar.
    /// </summary>
    /// <value>Defaults to <see langword="null" />: the bar takes three quarters of its slot.</value>
    internal float? BarThickness { get; set; }

    /// <summary>
    ///     Gets or sets the position of the column with <see cref="ActiveItemColor" />.
    /// </summary>
    /// <value>Defaults to <see langword="null" />: every column has the color of its series.</value>
    internal int? ActiveItemIndex { get; set; }

    /// <summary>
    ///     Gets or sets the color that <see cref="ActiveItemColor" /> replaces.
    /// </summary>
    /// <remarks>A column in a color of the application has that color under the pointer.</remarks>
    internal SKColor ItemColor { get; set; }

    /// <summary>
    ///     Gets or sets the color of the column under the pointer.
    /// </summary>
    internal SKColor ActiveItemColor { get; set; }

    private void CopyItemStyle(SkiaChartStyle source)
    {
        Typeface = source.Typeface;
        ItemCornerRadius = source.ItemCornerRadius;
        ItemSpacing = source.ItemSpacing;
        BarThickness = source.BarThickness;
        ActiveItemIndex = source.ActiveItemIndex;
        ItemColor = source.ItemColor;
        ActiveItemColor = source.ActiveItemColor;
    }

    internal int GetItemStyleHash()
    {
        return HashCode.Combine(Typeface, ItemCornerRadius, ItemSpacing, BarThickness, ActiveItemIndex, ItemColor, ActiveItemColor);
    }
}
