using Bogus;
using CommunityToolkit.Mvvm.ComponentModel;
using Humanizer;
using LookupFoundation.UI.Avalonia.Playground.Markup;
using LookupFoundation.UI.Avalonia.Playground.SampleData;
using ProCharts;
using ProCharts.Skia;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Collections;

/// <summary>
///     Represents the view model of the chart page: the charts, the options of the first example, the code of each example, and the output of a click.
/// </summary>
[UsedImplicitly]
public sealed partial class ProChartViewViewModel : ObservableObject
{
    /// <summary>
    ///     The number of deliveries that the first example counts.
    /// </summary>
    private const int DeliveryCount = 1_200;

    /// <summary>
    ///     The number of minutes that one column of the first example covers.
    /// </summary>
    private const int DeliveryRangeMinutes = 3;

    /// <summary>
    ///     The number of columns of the first example.
    /// </summary>
    private const int DeliveryRangeCount = 20;

    /// <summary>
    ///     The names of the columns of the clickable example.
    /// </summary>
    private static readonly string[] Weekdays = ["Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun"];

    /// <summary>
    ///     Gets the chart of columns that the state matrix shows.
    /// </summary>
    public static ChartModel StateColumns { get; } = CreateModel(ChartSeriesKind.Column, areNamesVisible: false, [("A", 6), ("B", 10), ("C", 3), ("D", 0.01), ("E", 0)]);

    /// <summary>
    ///     Gets the chart of named columns that the state matrix shows.
    /// </summary>
    public static ChartModel StateNamedColumns { get; } = CreateModel(ChartSeriesKind.Column, areNamesVisible: true, [("Low", 3), ("Medium", 10), ("Extremely high", 6)]);

    /// <summary>
    ///     Gets the chart of numbers above and below zero that the state matrix shows.
    /// </summary>
    public static ChartModel StateNegativeColumns { get; } = CreateModel(ChartSeriesKind.Column, areNamesVisible: false, [("A", 6), ("B", -4), ("C", 10), ("D", -8), ("E", 2)]);

    /// <summary>
    ///     Gets the chart of bars that the state matrix shows.
    /// </summary>
    public static ChartModel StateBars { get; } = CreateModel(ChartSeriesKind.Bar, areNamesVisible: true, [("Lisbon", 1_200), ("Santa Maria da Feira, Portugal", 480), ("Porto", 0)]);

    /// <summary>
    ///     Gets the XAML of the bar chart example.
    /// </summary>
    public static string BarXaml { get; } = XamlSnippet.WriteElement("ui:ProChartView", [("ChartModel", "{Binding CitiesByContinent}")]);

    /// <summary>
    ///     Gets the C# of the bar chart example.
    /// </summary>
    public static string BarCode { get; } = """
        var source = new StreamingChartDataSource(continents.Count, kind: ChartSeriesKind.Bar);
        source.AppendRange(
        [
            .. continents.Select((item, index) => new ChartSample(index, item.CityCount, item.Name))
        ]);

        CitiesByContinent = new ChartModel { DataSource = source };
        """;

    /// <summary>
    ///     Gets the XAML of the clickable example.
    /// </summary>
    public static string ClickXaml { get; } = XamlSnippet.WriteElement("ui:ProChartView",
    [
        ("Height", "160"),
        ("ChartModel", "{Binding OrdersByWeekday}"),
        ("IsItemClickEnabled", "True"),
        ("ItemClicked", "OnWeekdayClicked")
    ]);

    /// <summary>
    ///     Gets the C# of the clickable example.
    /// </summary>
    public static string ClickCode { get; } = """
        private void OnWeekdayClicked(object? sender, ChartItemClickedEventArgs eventArgs)
        {
            OpenOrders(weekdays[eventArgs.Hit.PointIndex]);
        }
        """;

    /// <summary>
    ///     Gets the chart of the first example: the number of deliveries in each range of minutes.
    /// </summary>
    public ChartModel DeliveriesByTime { get; } = CreateDeliveryModel(SampleFaker.Create());

    /// <summary>
    ///     Gets the chart of the bar example: the number of sample cities on each continent.
    /// </summary>
    public ChartModel CitiesByContinent { get; } = CreateModel(ChartSeriesKind.Bar, areNamesVisible: true,
        [.. SampleFaker.Create().Cities().CountBy(city => city.Continent).OrderByDescending(continent => continent.Value).Select(continent => (continent.Key, (double)continent.Value))]);

    /// <summary>
    ///     Gets the chart of the clickable example: the number of orders on each day of a week.
    /// </summary>
    public ChartModel OrdersByWeekday { get; } = CreateOrderModel(SampleFaker.Create());

    /// <summary>
    ///     Gets or sets the text under the first column of the first example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ColumnXaml))]
    public partial string? StartText { get; set; } = "0 min";

    /// <summary>
    ///     Gets or sets the text under the last column of the first example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ColumnXaml))]
    public partial string? EndText { get; set; } = "60 min";

    /// <summary>
    ///     Gets or sets a value indicating whether the first example shows the axis with the number of deliveries.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ColumnCode))]
    public partial bool IsValueAxisVisible { get; set; }

    /// <summary>
    ///     Gets or sets a value indicating whether the first example is enabled.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ColumnXaml))]
    public partial bool IsColumnChartEnabled { get; set; } = true;

    /// <summary>
    ///     Gets the report of the last click on a column.
    /// </summary>
    /// <value>An empty string until the first click.</value>
    [ObservableProperty]
    public partial string ClickOutput { get; private set; } = string.Empty;

    /// <summary>
    ///     Gets the XAML of the first example with the current options.
    /// </summary>
    public string ColumnXaml => XamlSnippet.WriteElement("ui:ProChartView",
    [
        ("Height", "160"),
        ("ChartModel", "{Binding DeliveriesByTime}"),
        XamlSnippet.Attribute("StartText", StartText, defaultValue: null),
        XamlSnippet.Attribute("EndText", EndText, defaultValue: null),
        XamlSnippet.Attribute("IsEnabled", IsColumnChartEnabled, defaultValue: true)
    ]);

    /// <summary>
    ///     Gets the C# of the first example with the current options.
    /// </summary>
    public string ColumnCode => $$"""
        var source = new StreamingChartDataSource(ranges.Count, kind: ChartSeriesKind.Column);
        source.AppendRange(
        [
            .. ranges.Select((range, index) => new ChartSample(index, range.Count, range.Name))
        ]);

        DeliveriesByTime = new ChartModel
        {
            DataSource = source,
            ValueAxis = { IsVisible = {{(IsValueAxisVisible ? "true" : "false")}} }
        };
        """;

    /// <summary>
    ///     Reports a click on a column of the clickable example.
    /// </summary>
    /// <param name="hit">The clicked column.</param>
    public void ReportClick(SkiaChartHitTestResult hit)
    {
        ClickOutput = $"Clicked {hit.Category}: {"order".ToQuantity(hit.Value, "N0")}";
    }

    private static ChartModel CreateDeliveryModel(Faker faker)
    {
        var counts = new int[DeliveryRangeCount];
        for (var delivery = 0; delivery < DeliveryCount; delivery++)
        {
            // The sum of several draws makes the times in the middle more frequent
            var share = Enumerable.Range(start: 0, count: 4).Average(_ => faker.Random.Double());
            counts[(int)(share * DeliveryRangeCount)]++;
        }

        return CreateModel(ChartSeriesKind.Column, areNamesVisible: false,
            [.. counts.Select((count, range) => ($"{range * DeliveryRangeMinutes} to {(range + 1) * DeliveryRangeMinutes} min", (double)count))]);
    }

    private static ChartModel CreateOrderModel(Faker faker)
    {
        return CreateModel(ChartSeriesKind.Column, areNamesVisible: true, [.. Weekdays.Select(weekday => (weekday, (double)faker.Random.Int(min: 3, max: 240)))]);
    }

    private static ChartModel CreateModel(ChartSeriesKind kind, bool areNamesVisible, ReadOnlySpan<(string Name, double Value)> items)
    {
        var samples = new ChartSample[items.Length];
        for (var index = 0; index < items.Length; index++)
        {
            samples[index] = new ChartSample(index, items[index].Value, items[index].Name);
        }

        var source = new StreamingChartDataSource(samples.Length, kind: kind);
        source.AppendRange(samples);

        return new ChartModel
        {
            DataSource = source,
            CategoryAxis = { IsVisible = areNamesVisible },
            ValueAxis = { IsVisible = false }
        };
    }

    partial void OnIsValueAxisVisibleChanged(bool value)
    {
        DeliveriesByTime.ValueAxis.IsVisible = value;
    }
}
