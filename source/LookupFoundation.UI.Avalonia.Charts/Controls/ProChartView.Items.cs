using System.Globalization;
using Avalonia;
using Avalonia.Controls.Metadata;
using Avalonia.Media;
using ProCharts.Skia;
using SkiaSharp;

namespace ProCharts.Avalonia;

[PseudoClasses(BarPseudoClass)]
public sealed partial class ProChartView
{
    private const string BarPseudoClass = ":bar";

    /// <summary>
    ///     The largest space between two columns.
    /// </summary>
    private const float ItemSpacing = 4;

    /// <summary>
    ///     The space between the columns and the texts under them.
    /// </summary>
    private const double TextSpacing = 4;

    private const double BarThickness = 4;

    /// <summary>
    ///     The thickness of the line under the columns and behind a bar.
    /// </summary>
    private const double LineThickness = 1;

    /// <summary>
    ///     The space between the name and the number of a bar.
    /// </summary>
    private const double BarTextSpacing = 12;

    /// <summary>
    ///     The distance that the background of a bar extends past the chart: the names of the bars align with the text above the chart.
    /// </summary>
    private const double BarOverhang = 8;

    /// <summary>
    ///     Gets or sets the height that the chart requests for each bar.
    /// </summary>
    [GeneratedStyledProperty]
    public partial double BarHeight { get; set; }

    /// <summary>
    ///     Gets or sets the text under the first column: the lower bound of a histogram, for example.
    /// </summary>
    /// <remarks>The text replaces the names of the columns.</remarks>
    /// <value>Defaults to <see langword="null" />.</value>
    [GeneratedStyledProperty]
    public partial string? StartText { get; set; }

    /// <summary>
    ///     Gets or sets the text under the last column: the upper bound of a histogram, for example.
    /// </summary>
    /// <remarks>The text replaces the names of the columns.</remarks>
    /// <value>Defaults to <see langword="null" />.</value>
    [GeneratedStyledProperty]
    public partial string? EndText { get; set; }

    private bool HasEndTexts => !string.IsNullOrEmpty(StartText) || !string.IsNullOrEmpty(EndText);

    private bool HasNames => ChartModel?.CategoryAxis.IsVisible is true;

    /// <summary>
    ///     Gets the name and the number of the item at the specified position.
    /// </summary>
    /// <param name="index">The position of the item.</param>
    /// <returns>The text of the tooltip, only the name for an item without a number, or <see langword="null" /> when the chart has no such item.</returns>
    internal string? GetItemText(int index)
    {
        if (GetItemSeries() is not { } series || index >= series.Values.Count)
        {
            return null;
        }

        var hit = CreateHit(series, index, location: default);

        return series.Values[index] is null ? hit.Category : FormatToolTip(hit);
    }

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize)
    {
        return GetItemSeries() is { Kind: ChartSeriesKind.Bar } series ? new Size(width: 0, series.Values.Count * BarHeight) : default;
    }

    /// <inheritdoc />
    protected override Size ArrangeOverride(Size finalSize)
    {
        if (_items.Count > 0 && TryGetPlot(finalSize, out var plot))
        {
            foreach (var item in _items)
            {
                item.Arrange(GetSlot(plot, item.Index, _items.Count));
            }
        }

        return finalSize;
    }

    private static Rect GetSlot(SkiaChartViewportInfo plot, int index, int count)
    {
        var area = plot.Plot;

        return plot.BarOnly
            ? new Rect(area.Left, area.Top + area.Height * index / count, area.Width, area.Height / count).Inflate(new Thickness(BarOverhang, 0))
            : new Rect(area.Left + area.Width * index / count, area.Top, area.Width / count, area.Height);
    }

    private static string FormatItemValue(double value, ChartAxisDefinition? valueAxis)
    {
        if (valueAxis is not (null or { LabelFormatter: null, ValueFormat: null, Kind: not ChartAxisKind.DateTime }))
        {
            return FormatAxisValue(valueAxis, value);
        }

        return value.ToString(Math.Abs(value) is 0 or >= 1 ? "#,##0.##" : "G3", CultureInfo.CurrentCulture);
    }

    private string FormatItem(string seriesName, SkiaChartHitTestResult hit, ChartAxisDefinition? valueAxis)
    {
        var item = $"{hit.Category}: {FormatItemValue(hit.Value, valueAxis)}";

        return string.IsNullOrWhiteSpace(hit.SeriesName) && ChartModel?.Snapshot.Series.Count == 1 ? item : $"{seriesName} - {item}";
    }

    /// <summary>
    ///     Gets the only series of the chart when it's a column or a bar series.
    /// </summary>
    private ChartSeriesSnapshot? GetItemSeries()
    {
        return ChartModel?.Snapshot is { Series: [{ Kind: ChartSeriesKind.Column or ChartSeriesKind.Bar, Values.Count: > 0 } series] } ? series : null;
    }

    private SkiaChartHitTestResult CreateHit(ChartSeriesSnapshot series, int index, SKPoint location)
    {
        var categories = ChartModel!.Snapshot.Categories;

        return new SkiaChartHitTestResult(seriesIndex: 0, index, series.Values[index] ?? 0, xValue: null, index < categories.Count ? categories[index] : null, series.Name, series.Kind, location);
    }

    private SkiaChartHitTestResult? HitTestItem(ChartSeriesSnapshot series, Point point)
    {
        if (!TryGetPlot(Bounds.Size, out var plot) || !plot.Plot.Contains((float)point.X, (float)point.Y))
        {
            return null;
        }

        var ratio = plot.BarOnly ? (point.Y - plot.Plot.Top) / plot.Plot.Height : (point.X - plot.Plot.Left) / plot.Plot.Width;
        var index = Math.Min((int)(ratio * series.Values.Count), series.Values.Count - 1);

        return series.Values[index] is null ? null : CreateHit(series, index, new SKPoint((float)point.X, (float)point.Y));
    }

    private bool TryGetPlot(Size size, out SkiaChartViewportInfo plot)
    {
        plot = default;

        return ChartModel is { } model && _renderer.TryGetViewportInfo(new SKRect(left: 0, top: 0, (float)size.Width, (float)size.Height), model.Snapshot, BuildEffectiveStyle(), out plot);
    }

    private void ApplyItemStyle(SkiaChartStyle style, ChartSeriesSnapshot series)
    {
        var isBar = series.Kind == ChartSeriesKind.Bar;

        style.ShowLegend = false;
        style.ShowDataLabels &= !isBar;
        style.ShowCategoryLabels = false;
        style.ShowCategoryAxisLine = !isBar;
        style.ShowValueAxisLine = false;
        style.ShowAxisLabels &= !isBar;
        style.ShowGridlines &= style.ShowAxisLabels;
        style.PaddingLeft = 0;
        style.PaddingTop = 0;
        style.PaddingRight = 0;
        style.PaddingBottom = isBar ? 0 : HasEndTexts || HasNames ? (float)(TextSpacing + CreateText("0", Foreground).Height) : (float)LineThickness;
        style.ItemSpacing = ItemSpacing;
        style.ItemCornerRadius = isBar ? (float)BarThickness / 2 : (float)CornerRadius.TopLeft;
        style.BarThickness = (float)BarThickness;

        if ((_pressedIndex is null ? FillPointerOver : FillPressed) is { } activeFill)
        {
            style.ActiveItemIndex = _pressedIndex ?? _hoveredIndex;
            style.ItemColor = ToColor(Fill);
            style.ActiveItemColor = ToColor(activeFill);
        }

        if (series.Values.All(value => value is null or >= 0))
        {
            style.ValueAxisMinimum ??= 0;
        }
        else if (series.Values.All(value => value is null or <= 0))
        {
            style.ValueAxisMaximum ??= 0;
        }
    }

    private void RenderItems(DrawingContext context)
    {
        if (GetItemSeries() is not { } series || !TryGetPlot(Bounds.Size, out var plot))
        {
            return;
        }

        if (IsItemClickEnabled && _hoveredIndex is { } index && ItemBackgroundPointerOver is { } background)
        {
            context.DrawRectangle(background, pen: null, new RoundedRect(GetSlot(plot, index, series.Values.Count), CornerRadius));
        }

        if (plot.BarOnly)
        {
            DrawBarTexts(context, plot, series);
        }
        else if (HasEndTexts)
        {
            DrawEndTexts(context, plot);
        }
        else if (HasNames)
        {
            DrawColumnNames(context, plot, series);
        }
    }

    private void DrawBarTexts(DrawingContext context, SkiaChartViewportInfo plot, ChartSeriesSnapshot series)
    {
        for (var index = 0; index < series.Values.Count; index++)
        {
            var slot = GetSlot(plot, index, series.Values.Count).Deflate(new Thickness(BarOverhang, 0));
            var value = CreateText(series.Values[index] is { } number ? FormatItemValue(number, ChartModel!.ValueAxis) : string.Empty, Foreground);
            var top = slot.Y + Math.Max(0, (slot.Height - BarThickness - value.Height) / 2);

            context.FillRectangle(GridlineBrush ?? Brushes.Transparent, new Rect(slot.X, slot.Bottom - (BarThickness + LineThickness) / 2, slot.Width, LineThickness));
            context.DrawText(value, new Point(slot.Right - value.Width, top));

            if (HasNames)
            {
                context.DrawText(CreateName(index, slot.Width - value.Width - BarTextSpacing, ItemForeground), new Point(slot.X, top));
            }
        }
    }

    private void DrawColumnNames(DrawingContext context, SkiaChartViewportInfo plot, ChartSeriesSnapshot series)
    {
        for (var index = 0; index < series.Values.Count; index++)
        {
            var slot = GetSlot(plot, index, series.Values.Count);
            var name = CreateName(index, slot.Width - ItemSpacing, Foreground);

            context.DrawText(name, new Point(slot.Center.X - name.Width / 2, slot.Bottom + TextSpacing));
        }
    }

    private void DrawEndTexts(DrawingContext context, SkiaChartViewportInfo plot)
    {
        var top = plot.Plot.Bottom + TextSpacing;
        var endText = CreateText(EndText ?? string.Empty, Foreground);

        context.DrawText(CreateText(StartText ?? string.Empty, Foreground), new Point(plot.Plot.Left, top));
        context.DrawText(endText, new Point(plot.Plot.Right - endText.Width, top));
    }

    private FormattedText CreateName(int index, double maximumWidth, IBrush? foreground)
    {
        var categories = ChartModel!.Snapshot.Categories;
        var name = CreateText(index < categories.Count ? categories[index] ?? string.Empty : string.Empty, foreground);
        name.MaxLineCount = 1;
        name.Trimming = TextTrimming.CharacterEllipsis;
        name.MaxTextWidth = Math.Max(1, maximumWidth);

        return name;
    }

    private FormattedText CreateText(string text, IBrush? foreground)
    {
        return new FormattedText(text, CultureInfo.CurrentCulture, FlowDirection, new Typeface(FontFamily), FontSize, foreground);
    }
}
