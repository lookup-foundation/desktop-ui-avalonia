using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.NativeAot.SampleData;
using ProCharts;

namespace LookupFoundation.UI.Avalonia.NativeAot.Views;

/// <summary>
///     Represents the view that shows the lists, the tree, and the tables.
/// </summary>
public sealed partial class CollectionsView : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="CollectionsView" /> class.
    /// </summary>
    public CollectionsView()
    {
        InitializeComponent();

        Tiles.ItemsSource = Enumerable.Range(start: 1, count: 200).ToList();

        var planets = new Planet[]
        {
            new("Mercury", MoonCount: 0, HasRings: false),
            new("Venus", MoonCount: 0, HasRings: false),
            new("Earth", MoonCount: 1, HasRings: false),
            new("Mars", MoonCount: 2, HasRings: false),
            new("Jupiter", MoonCount: 97, HasRings: true),
            new("Saturn", MoonCount: 274, HasRings: true),
            new("Uranus", MoonCount: 28, HasRings: true),
            new("Neptune", MoonCount: 16, HasRings: true)
        };

        PlanetTable.ItemsSource = planets;
        PlanetGrid.ItemsSource = planets;
        PlanetColumns.ChartModel = CreateMoonChart(ChartSeriesKind.Column, planets);
        PlanetBars.ChartModel = CreateMoonChart(ChartSeriesKind.Bar, planets);
    }

    private static ChartModel CreateMoonChart(ChartSeriesKind kind, Planet[] planets)
    {
        var dataSource = new StreamingChartDataSource(planets.Length, name: null, kind);
        dataSource.AppendRange([.. planets.Select((planet, index) => new ChartSample(index, planet.MoonCount, planet.Name))]);

        return new ChartModel { DataSource = dataSource };
    }
}
