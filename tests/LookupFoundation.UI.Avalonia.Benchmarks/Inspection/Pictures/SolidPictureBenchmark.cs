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
// AMD Ryzen 9 9950X3D 0.62GHz, 1 CPU, 32 logical and 16 physical cores
// Memory: 91.95 GB Total, 48.45 GB Available
// .NET SDK 11.0.101
//   [Host]     : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v4
//   DefaultJob : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v4
//
// ```
//
// | Method    | Solid       |      Mean |     Error |    StdDev | Ratio | RatioSD |     Gen0 |     Gen1 |     Gen2 |   Allocated | Alloc Ratio |
// |-----------|-------------|----------:|----------:|----------:|------:|--------:|---------:|---------:|---------:|------------:|------------:|
// | NewSolid  | Cylinder    |  1.807 ms | 0.0361 ms | 0.0604 ms |  1.00 |    0.00 |  23.4375 |  21.4844 |  21.4844 |   129.61 KB |        1.00 |
// | SameSolid | Cylinder    |  1.695 ms | 0.0092 ms | 0.0086 ms |  0.94 |    0.03 |  27.3438 |  27.3438 |  27.3438 |    44.84 KB |        0.35 |
// |           |             |           |           |           |       |         |          |          |          |             |             |
// | NewSolid  | CoarseTorus |  4.145 ms | 0.0541 ms | 0.0506 ms |  1.00 |    0.00 | 148.4375 | 140.6250 | 140.6250 |  2149.72 KB |        1.00 |
// | SameSolid | CoarseTorus |  3.118 ms | 0.0235 ms | 0.0220 ms |  0.75 |    0.01 |  19.5313 |  19.5313 |  19.5313 |   123.27 KB |        0.06 |
// |           |             |           |           |           |       |         |          |          |          |             |             |
// | NewSolid  | FineTorus   | 29.473 ms | 0.4972 ms | 0.4407 ms |  1.00 |    0.00 | 843.7500 | 687.5000 | 687.5000 | 40284.93 KB |        1.00 |
// | SameSolid | FineTorus   | 10.054 ms | 0.0887 ms | 0.0829 ms |  0.34 |    0.01 |        - |        - |        - |   451.28 KB |        0.01 |

/// <summary>
///     Measures the time from a solid with a curved surface to its picture.
/// </summary>
[UsedImplicitly(ImplicitUseTargetFlags.WithMembers)]
public class SolidPictureBenchmark
{
    private static readonly PixelSize Size = new(256, 190);

    private RenderTargetBitmap _bitmap = null!;
    private GeometryView _view = null!;
    private SolidGeometry3D _geometry = null!;

    /// <summary>
    ///     Gets or sets the solid of the picture.
    /// </summary>
    [Params(BenchmarkSolid.Cylinder, BenchmarkSolid.CoarseTorus, BenchmarkSolid.FineTorus)] public BenchmarkSolid Solid { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        AppBuilder.Configure<Application>().UseSkia().UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false }).SetupWithoutStarting();

        _bitmap = new RenderTargetBitmap(Size);
        _geometry = Solid switch
        {
            BenchmarkSolid.Cylinder => CreateCylinder(sideCount: 48),
            BenchmarkSolid.CoarseTorus => CreateTorus(triangleCount: 5_000),
            BenchmarkSolid.FineTorus => CreateTorus(triangleCount: 100_000),
            _ => throw new ArgumentOutOfRangeException(nameof(Solid), Solid, message: null)
        };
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
        _view.Geometry = _geometry;
        _bitmap.Render(_view);

        return _bitmap;
    }

    private static SolidGeometry3D CreateCylinder(int sideCount)
    {
        var circle = Enumerable.Range(0, sideCount).Select(index => Math.SinCos(index * Math.Tau / sideCount)).Select(static angle => new Vector3D(300 * angle.Cos, 300 * angle.Sin, 0)).ToArray();
        Vector3D[] positions = [.. circle, .. circle.Select(static point => point with { Z = 1200 })];
        var triangleIndices = Enumerable.Range(0, sideCount).SelectMany(index =>
        {
            var next = (index + 1) % sideCount;

            return new[] { index, next, next + sideCount, index, next + sideCount, index + sideCount, 0, next, index, sideCount, index + sideCount, next + sideCount };
        });

        return new SolidGeometry3D(positions, triangleIndices.ToArray(), [[.. positions[..sideCount], positions[0]], [.. positions[sideCount..], positions[sideCount]]]);
    }

    private static SolidGeometry3D CreateTorus(int triangleCount)
    {
        var ringLength = (int)Math.Round(Math.Sqrt(triangleCount / 4d));
        var ringCount = 2 * ringLength;
        var positions = Enumerable.Range(0, ringCount * ringLength).Select(index => CreatePoint(index / ringLength / (double)ringCount, index % ringLength / (double)ringLength));
        var triangleIndices = Enumerable.Range(0, ringCount * ringLength).SelectMany(index =>
        {
            var (ring, nextRing) = (index / ringLength * ringLength, (index / ringLength + 1) % ringCount * ringLength);
            var (point, nextPoint) = (index % ringLength, (index + 1) % ringLength);

            return new[] { ring + point, nextRing + point, nextRing + nextPoint, ring + point, nextRing + nextPoint, ring + nextPoint };
        });

        return new SolidGeometry3D(positions.ToArray(), triangleIndices.ToArray(), []);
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

/// <summary>
///     Determines the solid of <see cref="SolidPictureBenchmark" />.
/// </summary>
public enum BenchmarkSolid
{
    /// <summary>
    ///     A cylinder with 48 sides and 192 triangles.
    /// </summary>
    Cylinder,

    /// <summary>
    ///     A torus with 5,000 triangles.
    /// </summary>
    CoarseTorus,

    /// <summary>
    ///     A torus with 100,000 triangles.
    /// </summary>
    FineTorus
}
