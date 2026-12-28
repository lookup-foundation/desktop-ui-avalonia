using Avalonia;
using Avalonia.Controls;
using BenchmarkDotNet.Attributes;
using LookupFoundation.UI.Avalonia.Controls;

namespace LookupFoundation.UI.Avalonia.Benchmarks.Controls;

// ```
//
// BenchmarkDotNet v0.16.0-preview.2, Linux CachyOS
// AMD Ryzen 9 9950X3D 0.62GHz, 1 CPU, 32 logical and 16 physical cores
// Memory: 91.95 GB Total, 15.59 GB Available
// .NET SDK 11.0.101
//   [Host]     : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v4
//   DefaultJob : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v4
//
// ```
//
// | Method                            | Children |       Mean |    Error |   StdDev | Ratio | RatioSD |   Gen0 | Allocated | Alloc Ratio |
// |-----------------------------------|----------|-----------:|---------:|---------:|------:|--------:|-------:|----------:|------------:|
// | EqualShareFitsEveryChild          | 3        |   595.4 ns |  4.07 ns |  3.80 ns |  1.00 |    0.00 | 0.0067 |     360 B |        1.00 |
// | LongestChildNeedsMoreThanTheShare | 3        |   879.8 ns |  2.88 ns |  2.25 ns |  1.48 |    0.01 | 0.0181 |     952 B |        2.64 |
// | ChildrenNeedMoreThanTheWidth      | 3        |   792.4 ns |  5.27 ns |  4.67 ns |  1.33 |    0.01 | 0.0162 |     824 B |        2.29 |
// |                                   |          |            |          |          |       |         |        |           |             |
// | EqualShareFitsEveryChild          | 10       | 1,654.8 ns | 32.99 ns | 47.32 ns |  1.00 |    0.00 | 0.0172 |     872 B |        1.00 |
// | LongestChildNeedsMoreThanTheShare | 10       | 2,079.7 ns | 40.16 ns | 54.97 ns |  1.26 |    0.05 | 0.0343 |    1848 B |        2.12 |
// | ChildrenNeedMoreThanTheWidth      | 10       | 1,504.8 ns |  8.88 ns |  8.31 ns |  0.91 |    0.03 | 0.0153 |     824 B |        0.94 |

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
