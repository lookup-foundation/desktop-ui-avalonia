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
// AMD Ryzen 9 9950X3D 5.13GHz, 1 CPU, 32 logical and 16 physical cores
// Memory: 91.95 GB Total, 51.7 GB Available
// .NET SDK 11.0.101
//   [Host]     : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v4
//   DefaultJob : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v4
//
// ```
//
// | Method   | Triangles |      Mean |     Error |    StdDev | Ratio | RatioSD |      Gen0 |      Gen1 |     Gen2 | Allocated | Alloc Ratio |
// |----------|-----------|----------:|----------:|----------:|------:|--------:|----------:|----------:|---------:|----------:|------------:|
// | NewMesh  | 5000      |  5.322 ms | 0.1062 ms | 0.0941 ms |  1.00 |    0.00 |  156.2500 |   62.5000 |  31.2500 |   7.02 MB |        1.00 |
// | SameMesh | 5000      |  4.775 ms | 0.0555 ms | 0.0492 ms |  0.90 |    0.02 |  164.0625 |   78.1250 |  39.0625 |   5.99 MB |        0.85 |
// |          |           |           |           |           |       |         |           |           |          |           |             |
// | NewMesh  | 100000    | 62.953 ms | 0.6391 ms | 0.5978 ms |  1.00 |    0.00 | 3000.0000 | 1250.0000 | 500.0000 | 138.63 MB |        1.00 |
// | SameMesh | 100000    | 61.620 ms | 1.2180 ms | 1.3032 ms |  0.98 |    0.02 | 2777.7778 | 1000.0000 | 444.4444 | 117.96 MB |        0.85 |

/// <summary>
///     Measures the time from a mesh to its picture.
/// </summary>
[UsedImplicitly(ImplicitUseTargetFlags.WithMembers)]
public class MeshPictureBenchmark
{
    private static readonly PixelSize Size = new(256, 190);

    private RenderTargetBitmap _bitmap = null!;
    private GeometryView _view = null!;
    private MeshGeometry3D _mesh = null!;

    /// <summary>
    ///     Gets or sets the number of the triangles.
    /// </summary>
    [Params(5_000, 100_000)] public int Triangles { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        AppBuilder.Configure<Application>().UseSkia().UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false }).SetupWithoutStarting();

        var cellCount = (int)Math.Round(Math.Sqrt(Triangles / 2d));
        var rowLength = cellCount + 1;

        _bitmap = new RenderTargetBitmap(Size);
        _mesh = new MeshGeometry3D(
            Enumerable.Range(0, rowLength * rowLength).Select(index => Math.DivRem(index, rowLength)).Select(position => CreatePoint(position.Remainder / (double)cellCount, position.Quotient / (double)cellCount)).ToArray(),
            Enumerable.Range(0, cellCount * cellCount).Select(cell => cell / cellCount * rowLength + cell % cellCount).SelectMany(corner => new[] { corner, corner + 1, corner + rowLength + 1, corner, corner + rowLength + 1, corner + rowLength }).ToArray());

        _view = new GeometryView
        {
            SurfaceOpacity = 0.8,
            SurfaceColor = Colors.DodgerBlue,
            MeshColor = Colors.Blue,
            NormalColor = Colors.Red
        };

        _view.Measure(Size.ToSize(1));
        _view.Arrange(new Rect(Size.ToSize(1)));
    }

    [Benchmark(Baseline = true)]
    public RenderTargetBitmap NewMesh()
    {
        _view.Geometry = null;

        return Draw();
    }

    [Benchmark]
    public RenderTargetBitmap SameMesh()
    {
        return Draw();
    }

    private RenderTargetBitmap Draw()
    {
        _view.Geometry = _mesh;
        _bitmap.Render(_view);

        return _bitmap;
    }

    /// <summary>
    ///     Creates a point of a surface with hills.
    /// </summary>
    /// <param name="x">The first coordinate from 0 to 1.</param>
    /// <param name="y">The second coordinate from 0 to 1.</param>
    /// <returns>The point of the surface with a side of 10 m.</returns>
    private static Vector3D CreatePoint(double x, double y)
    {
        return new Vector3D(x * 10_000, y * 10_000, Math.Sin(x * Math.Tau) * Math.Cos(y * Math.Tau) * 1_500);
    }
}
