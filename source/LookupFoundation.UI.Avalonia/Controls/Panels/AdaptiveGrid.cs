using Avalonia;
using Avalonia.Controls;

namespace LookupFoundation.UI.Avalonia.Controls;

/// <summary>
///     Represents a panel that arranges its children in rows of equal columns, as many columns as fit at <see cref="MinItemWidth" />.
/// </summary>
/// <remarks>
///     <para>
///         The columns share the width of the panel.
///         The children stretch with it.
///         The children of a row take the height of the tallest one.
///     </para>
///     <para>
///         The panel skips a hidden child.
///         With an unbounded width, the panel places every child in one row at <see cref="MinItemWidth" />.
///     </para>
/// </remarks>
[PublicAPI]
public sealed partial class AdaptiveGrid : Panel
{
    static AdaptiveGrid()
    {
        AffectsMeasure<AdaptiveGrid>(MinItemWidthProperty, ColumnSpacingProperty, RowSpacingProperty);
    }

    /// <summary>
    ///     Gets or sets the narrowest width of a column in pixels.
    /// </summary>
    /// <value>Defaults to 300.</value>
    /// <exception cref="ArgumentException">The assigned value is zero, negative, infinite, or <see cref="double.NaN" />.</exception>
    /// <remarks>The value must be a finite number greater than 0.</remarks>
    [GeneratedStyledProperty(DefaultValue = 300.0, ValidateMethodName = nameof(IsValidItemWidth))]
    public partial double MinItemWidth { get; set; }

    /// <summary>
    ///     Gets or sets the space between the columns in pixels.
    /// </summary>
    /// <value>Defaults to 12.</value>
    /// <exception cref="ArgumentException">The assigned value is negative, infinite, or <see cref="double.NaN" />.</exception>
    /// <remarks>The value must be a finite number of 0 or more.</remarks>
    [GeneratedStyledProperty(DefaultValue = 12.0, ValidateMethodName = nameof(IsValidSpacing))]
    public partial double ColumnSpacing { get; set; }

    /// <summary>
    ///     Gets or sets the space between the rows in pixels.
    /// </summary>
    /// <value>Defaults to 12.</value>
    /// <exception cref="ArgumentException">The assigned value is negative, infinite, or <see cref="double.NaN" />.</exception>
    /// <remarks>The value must be a finite number of 0 or more.</remarks>
    [GeneratedStyledProperty(DefaultValue = 12.0, ValidateMethodName = nameof(IsValidSpacing))]
    public partial double RowSpacing { get; set; }

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize)
    {
        var children = GetVisibleChildren();
        var layout = CreateLayout(availableSize.Width, children.Count);
        var height = 0d;

        foreach (var row in children.Chunk(layout.Columns))
        {
            var rowHeight = 0d;

            foreach (var child in row)
            {
                child.Measure(new Size(layout.ItemWidth, double.PositiveInfinity));
                rowHeight = Math.Max(rowHeight, child.DesiredSize.Height);
            }

            height += rowHeight + RowSpacing;
        }

        return new Size(layout.Width, Math.Max(val1: 0, height - RowSpacing));
    }

    /// <inheritdoc />
    protected override Size ArrangeOverride(Size finalSize)
    {
        var children = GetVisibleChildren();
        var layout = CreateLayout(finalSize.Width, children.Count);
        var top = 0d;

        foreach (var row in children.Chunk(layout.Columns))
        {
            var rowHeight = row.Max(child => child.DesiredSize.Height);

            for (var column = 0; column < row.Length; column++)
            {
                var left = column * (layout.ItemWidth + ColumnSpacing);
                row[column].Arrange(new Rect(left, top, layout.ItemWidth, rowHeight));
            }

            top += rowHeight + RowSpacing;
        }

        return finalSize;
    }

    private List<Control> GetVisibleChildren()
    {
        return Children.Where(child => child.IsVisible).ToList();
    }

    private GridLayout CreateLayout(double availableWidth, int childCount)
    {
        if (double.IsInfinity(availableWidth))
        {
            var columns = Math.Max(val1: 1, childCount);

            return new GridLayout
            {
                Columns = columns,
                ItemWidth = MinItemWidth,
                Width = columns * MinItemWidth + (columns - 1) * ColumnSpacing
            };
        }

        var fittingColumns = Math.Max(val1: 1, (int)((availableWidth + ColumnSpacing) / (MinItemWidth + ColumnSpacing)));
        var itemWidth = Math.Max(val1: 0, (availableWidth - ColumnSpacing * (fittingColumns - 1)) / fittingColumns);

        return new GridLayout
        {
            Columns = fittingColumns,
            ItemWidth = itemWidth,
            Width = availableWidth
        };
    }

    private static bool IsValidItemWidth(double value)
    {
        return value is > 0 and < double.PositiveInfinity;
    }

    private static bool IsValidSpacing(double value)
    {
        return value is >= 0 and < double.PositiveInfinity;
    }

    private readonly record struct GridLayout
    {
        public required int Columns { get; init; }

        public required double ItemWidth { get; init; }

        public required double Width { get; init; }
    }
}
