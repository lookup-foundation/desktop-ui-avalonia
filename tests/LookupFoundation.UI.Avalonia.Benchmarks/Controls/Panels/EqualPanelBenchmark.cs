using Avalonia;
using Avalonia.Controls;
using BenchmarkDotNet.Attributes;
using LookupFoundation.UI.Avalonia.Controls;

namespace LookupFoundation.UI.Avalonia.Benchmarks.Controls;

// ```
//
// BenchmarkDotNet v0.16.0-preview.2, Linux CachyOS
// AMD Ryzen 9 9950X3D 5.07GHz, 1 CPU, 32 logical and 16 physical cores
// Memory: 91.95 GB Total, 26.06 GB Available
// .NET SDK 11.0.101
//   [Host]     : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v4
//   DefaultJob : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v4
//
// ```
//
// | Method                            | Children |       Mean |    Error |   StdDev | Ratio | RatioSD |   Gen0 | Allocated | Alloc Ratio |
// |-----------------------------------|----------|-----------:|---------:|---------:|------:|--------:|-------:|----------:|------------:|
// | EqualShareFitsEveryChild          | 3        |   692.6 ns |  3.77 ns |  3.34 ns |  1.00 |    0.00 | 0.0086 |     464 B |        1.00 |
// | LongestChildNeedsMoreThanTheShare | 3        |   872.5 ns |  4.36 ns |  4.07 ns |  1.26 |    0.01 | 0.0162 |     848 B |        1.83 |
// | ChildrenNeedMoreThanTheWidth      | 3        |   760.0 ns |  3.06 ns |  2.71 ns |  1.10 |    0.01 | 0.0114 |     592 B |        1.28 |
// |                                   |          |            |          |          |       |         |        |           |             |
// | EqualShareFitsEveryChild          | 10       | 1,915.1 ns | 31.16 ns | 29.15 ns |  1.00 |    0.00 | 0.0286 |    1488 B |        1.00 |
// | LongestChildNeedsMoreThanTheShare | 10       | 2,163.6 ns | 11.88 ns |  9.92 ns |  1.13 |    0.02 | 0.0343 |    1744 B |        1.17 |
// | ChildrenNeedMoreThanTheWidth      | 10       | 1,521.5 ns |  6.41 ns |  5.35 ns |  0.79 |    0.01 | 0.0114 |     592 B |        0.40 |

/// <summary>
///     Measures the layout of an <see cref="EqualPanel" /> whose width changes by one pixel, as it does during the resize of a window.
/// </summary>
[UsedImplicitly(ImplicitUseTargetFlags.WithMembers)]
public class EqualPanelBenchmark
{
    private const double Spacing = 2;
    private const double Height = 32;

    private EqualPanel _panel = null!;
    private double _longestWidth;
    private double _totalWidth;
    private int _resizeCount;

    /// <summary>
    ///     Gets or sets the number of children, for example the segments of a control or the items of a toolbar.
    /// </summary>
    [Params(3, 10)] public int Children { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _panel = new EqualPanel { Spacing = Spacing };
        for (var index = 0; index < Children; index++)
        {
            var width = 50 + index * 10;
            _panel.Children.Add(new Border { Child = new Border { Width = width, Height = Height } });
            _longestWidth = width;
            _totalWidth += width;
        }

        _totalWidth += Spacing * (Children - 1);
    }

    [Benchmark(Baseline = true)]
    public double EqualShareFitsEveryChild()
    {
        return Resize((_longestWidth + Spacing) * Children);
    }

    [Benchmark]
    public double LongestChildNeedsMoreThanTheShare()
    {
        return Resize(_totalWidth + 10);
    }

    [Benchmark]
    public double ChildrenNeedMoreThanTheWidth()
    {
        return Resize(_totalWidth - 20);
    }

    private double Resize(double width)
    {
        _resizeCount++;
        var size = new Size(width + _resizeCount % 2, Height);
        _panel.Measure(size);
        _panel.Arrange(new Rect(size));
        return _panel.Children[^1].Bounds.Right;
    }
}
