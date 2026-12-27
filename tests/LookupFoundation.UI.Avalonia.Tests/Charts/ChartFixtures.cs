using Avalonia;
using Avalonia.Markup.Xaml.Styling;
using ProCharts;
using ProCharts.Avalonia;

namespace LookupFoundation.UI.Avalonia.Tests.Charts;

/// <summary>
///     Creates the charts of the tests.
/// </summary>
internal static class ChartFixtures
{
    private static readonly Uri StylesSource = new("avares://LookupFoundation.UI.Avalonia.Charts/Styles/Styles.axaml");

    public static ProChartView CreateColumnChart(params ReadOnlySpan<ChartRange> ranges)
    {
        return CreateChart(ChartSeriesKind.Column, height: 101, ranges);
    }

    public static ProChartView CreateBarChart(params ReadOnlySpan<ChartRange> ranges)
    {
        return CreateChart(ChartSeriesKind.Bar, height: double.NaN, ranges);
    }

    public static ProChartView CreateChart(ChartSeriesKind kind, double height, params ReadOnlySpan<ChartRange> ranges)
    {
        Application.Current!.Styles.Add(new StyleInclude(StylesSource)
        {
            Source = StylesSource
        });

        return new ProChartView
        {
            Width = 300,
            Height = height,
            ChartModel = CreateModel(kind, ranges)
        };
    }

    public static ChartSample[] CreateSamples(params ReadOnlySpan<ChartRange> ranges)
    {
        var samples = new ChartSample[ranges.Length];
        for (var index = 0; index < ranges.Length; index++)
        {
            samples[index] = new ChartSample(index, ranges[index].Count, ranges[index].Name);
        }

        return samples;
    }

    private static ChartModel CreateModel(ChartSeriesKind kind, ReadOnlySpan<ChartRange> ranges)
    {
        var dataSource = new StreamingChartDataSource(capacity: 100, name: null, kind);
        dataSource.AppendRange(CreateSamples(ranges));

        return new ChartModel
        {
            DataSource = dataSource,
            CategoryAxis = { IsVisible = kind == ChartSeriesKind.Bar },
            ValueAxis = { IsVisible = false }
        };
    }
}

/// <summary>
///     Represents an item of a chart.
/// </summary>
/// <param name="Name">The name of the item.</param>
/// <param name="Count">The number of the item.</param>
internal readonly record struct ChartRange(string Name, double Count);
