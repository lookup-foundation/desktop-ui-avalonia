using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Media;
using Avalonia.Skia;
using Avalonia.Utilities;
using ProCharts.Skia;
using SkiaSharp;

namespace ProCharts.Avalonia;

/// <summary>
///     Represents a chart of a <see cref="ProCharts.ChartModel" />.
/// </summary>
/// <remarks>
///     <para>
///         The control theme sets the colors and the font.
///         A color of <see cref="SkiaChartStyle.Theme" /> or <see cref="SkiaChartStyle.SeriesColors" /> in <see cref="ChartStyle" /> replaces the color of the control theme.
///     </para>
///     <para>
///         A chart whose only series is a <see cref="ChartSeriesKind.Column" /> or a <see cref="ChartSeriesKind.Bar" /> series has an item for each number.
///         The axis of the numbers starts at zero.
///         The hit area of an item is its complete slot: a click above a low column clicks that column.
///     </para>
///     <para>
///         If <see cref="IsItemClickEnabled" /> is <see langword="true" />, a click, Enter, and Space on an item raise <see cref="ItemClicked" />.
///         The arrow keys, Home, and End move the focus between the items.
///     </para>
///     <para>
///         <see cref="ExportPng" /> and <see cref="ExportSvg" /> return the columns, the bars, and the axis of the numbers.
///         The names of the items, the numbers of the bars, <see cref="StartText" />, and <see cref="EndText" /> appear only in the window.
///     </para>
/// </remarks>
[PublicAPI]
public sealed partial class ProChartView
{
    /// <summary>
    ///     Gets or sets the font family of the texts.
    /// </summary>
    [GeneratedStyledProperty(AddOwnerFrom = typeof(TextElement))]
    public partial FontFamily FontFamily { get; set; }

    /// <summary>
    ///     Gets or sets the font size of the texts.
    /// </summary>
    [GeneratedStyledProperty(AddOwnerFrom = typeof(TextElement))]
    public partial double FontSize { get; set; }

    /// <summary>
    ///     Gets or sets the brush of the texts.
    /// </summary>
    [GeneratedStyledProperty(AddOwnerFrom = typeof(TextElement))]
    public partial IBrush? Foreground { get; set; }

    /// <summary>
    ///     Gets or sets the brush of the names of the bars.
    /// </summary>
    [GeneratedStyledProperty]
    public partial IBrush? ItemForeground { get; set; }

    /// <summary>
    ///     Gets or sets the brush of the first series.
    /// </summary>
    /// <remarks>A chart without the brush has the colors of <see cref="ChartStyle" />.</remarks>
    [GeneratedStyledProperty]
    public partial IBrush? Fill { get; set; }

    /// <summary>
    ///     Gets or sets the brush of the column or the bar under the pointer.
    /// </summary>
    [GeneratedStyledProperty]
    public partial IBrush? FillPointerOver { get; set; }

    /// <summary>
    ///     Gets or sets the brush of the column or the bar that the left mouse button presses.
    /// </summary>
    [GeneratedStyledProperty]
    public partial IBrush? FillPressed { get; set; }

    /// <summary>
    ///     Gets or sets the brush behind a clickable item under the pointer.
    /// </summary>
    [GeneratedStyledProperty]
    public partial IBrush? ItemBackgroundPointerOver { get; set; }

    /// <summary>
    ///     Gets or sets the brush of the axes and the grid lines.
    /// </summary>
    [GeneratedStyledProperty]
    public partial IBrush? GridlineBrush { get; set; }

    /// <summary>
    ///     Gets or sets the radius of the corners at the data end of a column.
    /// </summary>
    /// <remarks>The chart reads the top left corner.</remarks>
    [GeneratedStyledProperty(AddOwnerFrom = typeof(Border))]
    public partial CornerRadius CornerRadius { get; set; }

    private static void RegisterThemeProperties()
    {
        foreach (var property in (ReadOnlySpan<AvaloniaProperty>)[FillProperty, FillPointerOverProperty, FillPressedProperty, ForegroundProperty, ItemForegroundProperty, GridlineBrushProperty])
        {
            property.Changed.AddClassHandler<ProChartView>((chart, change) => chart.ObserveBrush(change));
        }

        foreach (var property in (ReadOnlySpan<AvaloniaProperty>)[FontFamilyProperty, FontSizeProperty, CornerRadiusProperty])
        {
            property.Changed.AddClassHandler<ProChartView>((chart, _) => chart.InvalidateChart());
        }
    }

    private static SKColor ToColor(IBrush? brush)
    {
        return brush is ISolidColorBrush solid ? solid.Color.ToSKColor().WithAlpha((byte)Math.Round(solid.Color.A * solid.Opacity)) : SKColors.Transparent;
    }

    private void ApplyControlTheme(SkiaChartStyle style)
    {
        style.Typeface = ChartTypefaceCache.GetTypeface(FontFamily);
        style.LabelSize = (float)FontSize;
        style.LegendTextSize = (float)FontSize;
        style.DataLabelTextSize = (float)FontSize;

        if (Fill is not null)
        {
            // The upstream view replaces the theme of the style in the dark variant
            style.Theme = ChartStyle?.Theme;
            style.Background = SKColors.Transparent;
            style.Text = ToColor(Foreground);
            style.DataLabelText = style.Text;
            style.DataLabelBackground = SKColors.Transparent;
            style.Axis = ToColor(GridlineBrush);
            style.Gridline = style.Axis;

            if (ReferenceEquals(style.SeriesColors, SkiaChartStyle.DefaultSeriesColors) && style.Theme?.SeriesColors is not { Count: > 0 } && style.CoreTheme?.SeriesColors is not { Count: > 0 })
            {
                style.SeriesColors = [ToColor(Fill), .. SkiaChartStyle.DefaultSeriesColors.Skip(1)];
            }
        }

        if (GetItemSeries() is { } series)
        {
            ApplyItemStyle(style, series);
        }
    }

    /// <summary>
    ///     Redraws the chart when the theme changes the color of a brush in use.
    /// </summary>
    private void ObserveBrush(AvaloniaPropertyChangedEventArgs change)
    {
        if (change.OldValue is AvaloniaObject oldBrush)
        {
            WeakEventHandlerManager.Unsubscribe<AvaloniaPropertyChangedEventArgs, ProChartView>(oldBrush, nameof(PropertyChanged), OnBrushPropertyChanged);
        }

        if (change.NewValue is AvaloniaObject newBrush)
        {
            WeakEventHandlerManager.Subscribe<AvaloniaObject, AvaloniaPropertyChangedEventArgs, ProChartView>(newBrush, nameof(PropertyChanged), OnBrushPropertyChanged);
        }

        InvalidateChart();
    }

    private void OnBrushPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs eventArgs)
    {
        InvalidateChart();
    }

    private void InvalidateChart()
    {
        _isDirty = true;
        InvalidateVisual();
        InvalidateArrange();
    }
}
