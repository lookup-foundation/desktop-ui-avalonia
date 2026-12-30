using Avalonia;
using Avalonia.Headless;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using BenchmarkDotNet.Attributes;
using LookupFoundation.UI.Avalonia.Inspection;

namespace LookupFoundation.UI.Avalonia.Benchmarks.Inspection;

// ```
//
// BenchmarkDotNet v0.16.0-preview.2, Linux CachyOS
// AMD Ryzen 9 9950X3D 3.86GHz, 1 CPU, 32 logical and 16 physical cores
// Memory: 91.95 GB Total, 35.77 GB Available
// .NET SDK 11.0.101
//   [Host]     : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v4
//   DefaultJob : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v4
//
// ```
//
// | Method    | Triangles |      Mean |     Error |    StdDev | Ratio | RatioSD |     Gen0 |     Gen1 |     Gen2 |   Allocated | Alloc Ratio |
// |-----------|-----------|----------:|----------:|----------:|------:|--------:|---------:|---------:|---------:|------------:|------------:|
// | NewSolid  | 5000      |  3.923 ms | 0.0645 ms | 0.0604 ms |  1.00 |    0.00 |  66.4063 |  54.6875 |  54.6875 |  1677.58 KB |        1.00 |
// | SameSolid | 5000      |  2.992 ms | 0.0465 ms | 0.0435 ms |  0.76 |    0.02 |  23.4375 |  19.5313 |  19.5313 |    195.9 KB |        0.12 |
// |           |           |           |           |           |       |         |          |          |          |             |             |
// | NewSolid  | 100000    | 25.944 ms | 0.2266 ms | 0.2009 ms |  1.00 |    0.00 | 687.5000 | 562.5000 | 562.5000 | 30946.09 KB |        1.00 |
// | SameSolid | 100000    | 10.754 ms | 0.0830 ms | 0.0776 ms |  0.41 |    0.00 |        - |        - |        - |  2007.59 KB |        0.06 |

/// <summary>
///     Measures the time from a solid with a curved surface to its picture.
/// </summary>
[UsedImplicitly(ImplicitUseTargetFlags.WithMembers)]
public class SolidPictureBenchmark
{
    private static readonly PixelSize Size = new(256, 190);

    private RenderTargetBitmap _bitmap = null!;
    private GeometryView _view = null!;
    private SolidGeometry3D _solid = null!;

    /// <summary>
    ///     Gets or sets the number of the triangles.
    /// </summary>
    [Params(5_000, 100_000)] public int Triangles { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        AppBuilder.Configure<Application>().UseSkia().UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false }).SetupWithoutStarting();

        var ringLength = (int)Math.Round(Math.Sqrt(Triangles / 4d));
        var ringCount = 2 * ringLength;

        _bitmap = new RenderTargetBitmap(Size);
        _solid = new SolidGeometry3D(
            Enumerable.Range(0, ringCount * ringLength).Select(index => CreatePoint(index / ringLength / (double)ringCount, index % ringLength / (double)ringLength)).ToArray(),
            Enumerable.Range(0, ringCount * ringLength).SelectMany(index =>
            {
                var (ring, nextRing) = (index / ringLength * ringLength, (index / ringLength + 1) % ringCount * ringLength);
                var (point, nextPoint) = (index % ringLength, (index + 1) % ringLength);

                return new[] { ring + point, nextRing + point, nextRing + nextPoint, ring + point, nextRing + nextPoint, ring + nextPoint };
            }).ToArray(),
            []);
        _view = new GeometryView
        {
            SurfaceOpacity = 0.8,
            SurfaceColor = Colors.DodgerBlue,
            EdgeColor = Colors.Blue
        };
        _view.Measure(Size.ToSize(1));
        _view.Arrange(new Rect(Size.ToSize(1)));
    }

    [Benchmark(Baseline = true)]
    public RenderTargetBitmap NewSolid()
    {
        _view.Geometry = null;

        return Draw();
    }

    [Benchmark]
    public RenderTargetBitmap SameSolid()
    {
        return Draw();
    }

    private RenderTargetBitmap Draw()
    {
        _view.Geometry = _solid;
        _bitmap.Render(_view);

        return _bitmap;
    }

    /// <summary>
    ///     Creates a point of a torus.
    /// </summary>
    /// <param name="ring">The position along the ring from 0 to 1.</param>
    /// <param name="circle">The position on the circle of the cross section from 0 to 1.</param>
    /// <returns>The point of the torus with a diameter of 1.4 m.</returns>
    private static Vector3D CreatePoint(double ring, double circle)
    {
        var (ringSine, ringCosine) = Math.SinCos(ring * Math.Tau);
        var (circleSine, circleCosine) = Math.SinCos(circle * Math.Tau);
        var distance = 500 + 200 * circleCosine;

        return new Vector3D(distance * ringCosine, distance * ringSine, 200 * circleSine);
    }
}
