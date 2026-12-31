using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Markup.Xaml.Styling;
using Avalonia.Threading;
using BenchmarkDotNet.Attributes;
using LookupFoundation.UI.Avalonia.Controls;
using TreeDataGridCore.Models;

namespace LookupFoundation.UI.Avalonia.Benchmarks.TreeDataGrid;

using TreeDataGrid = global::Avalonia.Controls.TreeDataGrid;

// ```
//
// BenchmarkDotNet v0.16.0-preview.2, Linux CachyOS
// AMD Ryzen 9 9950X3D 4.02GHz, 1 CPU, 32 logical and 16 physical cores
// Memory: 91.95 GB Total, 36.81 GB Available
// .NET SDK 11.0.101
//   [Host]     : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v4
//   DefaultJob : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v4
//
// ```
//
// | Method            | Distance |      Mean |     Error |    StdDev | Ratio | RatioSD |   Gen0 |   Gen1 | Allocated | Alloc Ratio |
// |-------------------|---------:|----------:|----------:|----------:|------:|--------:|-------:|-------:|----------:|------------:|
// | WithoutStickyRows |       50 |  81.85 μs |  1.610 μs |  1.582 μs |  1.00 |    0.00 | 0.3662 | 0.1221 |  19.41 KB |        1.00 |
// | WithStickyRows    |       50 |  97.74 μs |  1.692 μs |  1.583 μs |  1.19 |    0.03 | 0.4883 | 0.2441 |  24.74 KB |        1.27 |
// |                   |          |           |           |           |       |         |        |        |           |             |
// | WithoutStickyRows |  1000000 | 586.39 μs | 11.347 μs | 10.614 μs |  1.00 |    0.00 | 3.9063 | 0.9766 | 214.21 KB |        1.00 |
// | WithStickyRows    |  1000000 | 712.60 μs |  8.547 μs |  7.576 μs |  1.22 |    0.02 | 4.8828 | 0.9766 | 253.13 KB |        1.18 |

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

        var folders = new TreeDataGridCore.HierarchicalTreeDataGridSource<Folder>(CreateFolders([30, 10, 10, 99]))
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
