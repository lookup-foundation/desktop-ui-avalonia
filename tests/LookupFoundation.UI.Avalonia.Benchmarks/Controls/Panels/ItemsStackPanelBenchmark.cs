using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Headless;
using Avalonia.Markup.Xaml.Styling;
using Avalonia.Threading;
using BenchmarkDotNet.Attributes;
using LookupFoundation.UI.Avalonia.Controls;

namespace LookupFoundation.UI.Avalonia.Benchmarks.Controls;

// ```
//
// BenchmarkDotNet v0.16.0-preview.2, Linux CachyOS
// AMD Ryzen 9 9950X3D 5.18GHz, 1 CPU, 32 logical and 16 physical cores
// Memory: 91.95 GB Total, 4.65 GB Available
// .NET SDK 11.0.101
//   [Host]     : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v4
//   DefaultJob : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v4
//
// ```
//
// | Method              | Distance | GroupSize |       Mean |     Error |    StdDev |     Median | Ratio | RatioSD |   Gen0 |   Gen1 | Allocated | Alloc Ratio |
// |---------------------|---------:|----------:|-----------:|----------:|----------:|-----------:|------:|--------:|-------:|-------:|----------:|------------:|
// | WithoutStickyHeader |       50 |       100 |   121.8 μs |   1.64 μs |   1.37 μs |   121.7 μs |  1.00 |    0.00 | 0.7324 |      - |  42.59 KB |        1.00 |
// | WithStickyHeader    |       50 |       100 |   128.9 μs |   1.33 μs |   1.25 μs |   129.0 μs |  1.06 |    0.02 | 0.7324 |      - |  44.48 KB |        1.04 |
// |                     |          |           |            |           |           |            |       |         |        |        |           |             |
// | WithoutStickyHeader |       50 |    300000 |   121.8 μs |   0.97 μs |   0.86 μs |   121.7 μs |  1.00 |    0.00 | 0.7324 |      - |  42.56 KB |        1.00 |
// | WithStickyHeader    |       50 |    300000 |   142.3 μs |   6.76 μs |  19.17 μs |   134.1 μs |  1.17 |    0.16 | 0.7324 | 0.2441 |  44.25 KB |        1.04 |
// |                     |          |           |            |           |           |            |       |         |        |        |           |             |
// | WithoutStickyHeader |  1000000 |       100 | 1,816.7 μs |  86.69 μs | 251.50 μs | 1,790.2 μs |  1.00 |    0.00 | 7.8125 |      - | 498.03 KB |        1.00 |
// | WithStickyHeader    |  1000000 |       100 | 2,084.3 μs | 206.16 μs | 607.85 μs | 1,886.4 μs |  1.17 |    0.37 | 7.8125 |      - | 515.65 KB |        1.04 |
// |                     |          |           |            |           |           |            |       |         |        |        |           |             |
// | WithoutStickyHeader |  1000000 |    300000 | 1,942.7 μs |  99.87 μs | 294.48 μs | 1,911.1 μs |  1.00 |    0.00 | 7.8125 |      - | 496.21 KB |        1.00 |
// | WithStickyHeader    |  1000000 |    300000 | 1,816.3 μs | 102.13 μs | 299.54 μs | 1,745.0 μs |  0.96 |    0.21 | 7.8125 |      - | 496.84 KB |        1.00 |

/// <summary>
///     Measures the layout of a list with 300,000 items after a scroll.
/// </summary>
[UsedImplicitly(ImplicitUseTargetFlags.WithMembers)]
public class ItemsStackPanelBenchmark
{
    private const int ItemCount = 300_000;

    private ListBox _list = null!;

    /// <summary>
    ///     Gets or sets the distance of a scroll in pixels: one step of the mouse wheel, or a drag of the scroll bar that replaces each visible row.
    /// </summary>
    [Params(50, 1_000_000)]
    public double Distance { get; set; }

    /// <summary>
    ///     Gets or sets the number of items in a group with its header: a few screens, or the complete list.
    /// </summary>
    [Params(100, ItemCount)]
    public int GroupSize { get; set; }

    [GlobalSetup(Target = nameof(WithoutStickyHeader))]
    public void SetupWithoutStickyHeader()
    {
        Setup(hasStickyHeader: false);
    }

    [GlobalSetup(Target = nameof(WithStickyHeader))]
    public void SetupWithStickyHeader()
    {
        Setup(hasStickyHeader: true);
    }

    [Benchmark(Baseline = true)]
    public double WithoutStickyHeader()
    {
        return Scroll();
    }

    [Benchmark]
    public double WithStickyHeader()
    {
        return Scroll();
    }

    private double Scroll()
    {
        var scroll = (ScrollViewer)_list.Scroll!;
        scroll.Offset = new Vector(x: 0, (scroll.Offset.Y + Distance) % (scroll.Extent.Height - scroll.Viewport.Height));
        Dispatcher.UIThread.RunJobs();

        return scroll.Offset.Y;
    }

    private void Setup(bool hasStickyHeader)
    {
        AppBuilder.Configure<Application>().UseSkia().UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false }).SetupWithoutStarting();
        var source = new Uri("avares://LookupFoundation.UI.Avalonia/Styles/Styles.axaml");
        Application.Current!.Styles.Add(new StyleInclude(source) { Source = source });

        _list = new ListBox
        {
            ItemsSource = Enumerable.Range(start: 0, ItemCount).Select(object (index) => index % GroupSize == 0 ? new Group($"Group {index / GroupSize}") : $"Item {index}").ToList(),
            ItemsPanel = new FuncTemplate<Panel?>(() => new ItemsStackPanel { GroupHeaderType = typeof(Group), AreStickyGroupHeadersEnabled = hasStickyHeader })
        };

        new Window { Width = 800, Height = 600, Content = _list }.Show();
        Dispatcher.UIThread.RunJobs();
    }

    private sealed record Group(string Name);
}
