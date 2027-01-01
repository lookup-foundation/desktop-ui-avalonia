using Avalonia.Collections;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.Input;
using LookupFoundation.UI.Avalonia.Controls;
using LookupFoundation.UI.Avalonia.NativeAot.SampleData;
using ProCharts;
using TreeDataGrid.Abstractions;
using TreeDataGrid.Abstractions.Models;
using GridLength = TreeDataGrid.Abstractions.GridLength;

namespace LookupFoundation.UI.Avalonia.NativeAot.Views;

/// <summary>
///     Represents the view that shows the lists, the trees, and the tables.
/// </summary>
public sealed partial class CollectionsView : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="CollectionsView" /> class.
    /// </summary>
    public CollectionsView()
    {
        InitializeComponent();

        var tiles = new AvaloniaList<int>();
        Tiles.ItemsSource = tiles;
        IncrementalLoading.SetCommand(Tiles, new RelayCommand(() => tiles.AddRange(Enumerable.Range(tiles.Count + 1, count: 50)), () => tiles.Count < 200));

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

        PlanetFacts.ItemsSource = planets;
        PlanetTable.ItemsSource = planets;
        PlanetGrid.ItemsSource = planets;

        var planetTree = new HierarchicalTreeDataGridSource<PlanetGroup>(
        [
            new PlanetGroup("Planets with rings", [.. planets.Where(planet => planet.HasRings).Select(planet => new PlanetGroup(planet.Name, []))]),
            new PlanetGroup("Planets without rings", [.. planets.Where(planet => !planet.HasRings).Select(planet => new PlanetGroup(planet.Name, []))])
        ])
        {
            Columns =
            {
                new HierarchicalExpanderColumn<PlanetGroup>(new TextColumn<PlanetGroup, string>("Planet", group => group.Name, GridLength.Star), group => group.Planets),
                new TextColumn<PlanetGroup, int>("Count", group => group.Planets.Count, new GridLength(100))
            }
        };

        planetTree.ExpandAll();
        PlanetTree.Model = planetTree;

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
