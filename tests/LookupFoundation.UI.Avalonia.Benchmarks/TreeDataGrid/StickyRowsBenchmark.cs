using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Markup.Xaml.Styling;
using Avalonia.Threading;
using BenchmarkDotNet.Attributes;
using LookupFoundation.UI.Avalonia.Controls;
using TreeDataGrid.Abstractions;
using TreeDataGrid.Abstractions.Models;

namespace LookupFoundation.UI.Avalonia.Benchmarks.TreeDataGrid;

using TreeDataGrid = global::TreeDataGrid.Controls.A.TreeDataGrid;

// ```
//
// BenchmarkDotNet v0.16.0-preview.2, Linux CachyOS
// AMD Ryzen 9 9950X3D 0.62GHz, 1 CPU, 32 logical and 16 physical cores
// Memory: 91.95 GB Total, 13.72 GB Available
// .NET SDK 11.0.101
//   [Host]     : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v4
//   DefaultJob : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v4
//
// ```
//
// | Method            | Distance |      Mean |    Error |   StdDev | Ratio | RatioSD |   Gen0 |   Gen1 | Allocated | Alloc Ratio |
// |-------------------|---------:|----------:|---------:|---------:|------:|--------:|-------:|-------:|----------:|------------:|
// | WithoutStickyRows |       50 |  66.96 μs | 0.378 μs | 0.316 μs |  1.00 |    0.00 | 0.3662 | 0.1221 |  19.38 KB |        1.00 |
// | WithStickyRows    |       50 |  81.39 μs | 1.545 μs | 1.445 μs |  1.22 |    0.02 | 0.4883 | 0.2441 |  24.15 KB |        1.25 |
// |                   |          |           |          |          |       |         |        |        |           |             |
// | WithoutStickyRows |  1000000 | 467.55 μs | 3.367 μs | 3.150 μs |  1.00 |    0.00 | 3.9063 | 0.9766 | 214.11 KB |        1.00 |
// | WithStickyRows    |  1000000 | 595.23 μs | 6.747 μs | 5.981 μs |  1.27 |    0.01 | 4.8828 | 0.9766 | 252.30 KB |        1.18 |

/// <summary>
///     Measures the layout of an expanded tree with 300,330 rows in four levels after a scroll.
/// </summary>
[UsedImplicitly(ImplicitUseTargetFlags.WithMembers)]
public class StickyRowsBenchmark
{
    private TreeDataGrid _tree = null!;

    /// <summary>
    ///     Gets or sets the distance of a scroll in pixels: one step of the mouse wheel, or a drag of the scroll bar that replaces each visible row.
    /// </summary>
    [Params(50, 1_000_000)]
    public double Distance { get; set; }

    [GlobalSetup(Target = nameof(WithoutStickyRows))]
    public void SetupWithoutStickyRows()
    {
        Setup(hasStickyRows: false);
    }

    [GlobalSetup(Target = nameof(WithStickyRows))]
    public void SetupWithStickyRows()
    {
        Setup(hasStickyRows: true);
    }

    [Benchmark(Baseline = true)]
    public double WithoutStickyRows()
    {
        return Scroll();
    }

    [Benchmark]
    public double WithStickyRows()
    {
        return Scroll();
    }

    private double Scroll()
    {
        var scroll = _tree.Scroll!;
        scroll.Offset = new Vector(x: 0, (scroll.Offset.Y + Distance) % (scroll.Extent.Height - scroll.Viewport.Height));
        Dispatcher.UIThread.RunJobs();

        return scroll.Offset.Y;
    }

    private void Setup(bool hasStickyRows)
    {
        AppBuilder.Configure<Application>().UseSkia().UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false }).SetupWithoutStarting();
        foreach (var source in new Uri[] { new("avares://LookupFoundation.UI.Avalonia/Styles/Styles.axaml"), new("avares://LookupFoundation.UI.Avalonia.TreeDataGrid/Styles/Styles.axaml") })
        {
            Application.Current!.Styles.Add(new StyleInclude(source) { Source = source });
        }

        var folders = new HierarchicalTreeDataGridSource<Folder>(CreateFolders([30, 10, 10, 99]))
        {
            Columns =
            {
                new HierarchicalExpanderColumn<Folder>(new TextColumn<Folder, string>("Name", folder => folder.Name), folder => folder.Children),
                new TextColumn<Folder, int>("Children", folder => folder.Children.Count)
            }
        };

        folders.ExpandAll();

        _tree = new TreeDataGrid { Model = folders };
        StickyRows.SetIsEnabled(_tree, hasStickyRows);

        new Window { Width = 800, Height = 600, Content = _tree }.Show();
        Dispatcher.UIThread.RunJobs();
    }

    private static List<Folder> CreateFolders(int[] counts)
    {
        return counts.Length == 0 ? [] : [.. Enumerable.Range(start: 1, counts[0]).Select(number => new Folder($"Folder {number}", CreateFolders(counts[1..])))];
    }

    private sealed record Folder(string Name, List<Folder> Children);
}
