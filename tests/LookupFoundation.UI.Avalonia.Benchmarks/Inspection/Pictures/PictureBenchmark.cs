using Avalonia;
using Avalonia.Controls;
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
// Memory: 91.95 GB Total, 51.5 GB Available
// .NET SDK 11.0.101
//   [Host]     : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v4
//   DefaultJob : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v4
//
// ```
//
// | Method         |        Mean |     Error |    StdDev |    Gen0 |    Gen1 |    Gen2 | Allocated |
// |----------------|------------:|----------:|----------:|--------:|--------:|--------:|----------:|
// | Direction      |    66.70 μs |  0.870 μs |  0.813 μs |  0.7324 |  0.6104 |  0.2441 |  41.39 KB |
// | Point          |    99.54 μs |  1.553 μs |  1.376 μs |  1.2207 |  1.0986 |  0.6104 |   64.6 KB |
// | Outline        |    89.81 μs |  0.517 μs |  0.484 μs |  0.3662 |  0.2441 |       - |  21.78 KB |
// | Sheet          |    19.14 μs |  0.097 μs |  0.091 μs |  0.1526 |       - |       - |   8.07 KB |
// | MaterialLayers |    67.95 μs |  0.415 μs |  0.388 μs |  0.6104 |  0.4883 |  0.1221 |  30.84 KB |
// | Box            | 2,950.95 μs | 21.588 μs | 20.193 μs | 39.0625 | 39.0625 | 39.0625 |  61.94 KB |
// | Solid          | 2,750.61 μs | 12.878 μs | 10.753 μs | 39.0625 | 39.0625 | 39.0625 |  37.81 KB |
// | Curve          | 2,332.41 μs |  9.564 μs |  7.467 μs | 42.9688 | 42.9688 | 42.9688 |  29.18 KB |
// | PointGeometry  | 2,629.50 μs | 29.401 μs | 26.064 μs | 39.0625 | 39.0625 | 39.0625 |  57.65 KB |

/// <summary>
///     Measures the time from a new value to its picture, as it is during the movement of a slider.
/// </summary>
/// <remarks>Each geometry has its largest size: its picture has the most lines and pixels.</remarks>
[UsedImplicitly(ImplicitUseTargetFlags.WithMembers)]
public class PictureBenchmark
{
    private static readonly PixelSize Size = new(708, 200);

    private RenderTargetBitmap _bitmap = null!;

    [GlobalSetup]
    public void Setup()
    {
        AppBuilder.Configure<Application>().UseSkia().UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false }).SetupWithoutStarting();
        _bitmap = new RenderTargetBitmap(Size);
    }

    [Benchmark]
    public RenderTargetBitmap Direction()
    {
        return Draw(new DirectionView
        {
            Direction = new Vector3D(0.48, 0.6, 0.64),
            DirectionBrush = Brushes.Blue,
            LabelBrush = Brushes.Black
        });
    }

    [Benchmark]
    public RenderTargetBitmap Point()
    {
        return Draw(new PointView
        {
            Point = new Vector3D(-29000, -20304.57, -250),
            XText = "-29000 mm",
            YText = "-20304.57 mm",
            ZText = "-250 mm",
            PointBrush = Brushes.Blue,
            LabelBrush = Brushes.Black
        });
    }

    [Benchmark]
    public RenderTargetBitmap Outline()
    {
        Vector3D[] corners = [new(0, 0, 0), new(8000, 0, 0), new(8000, 4000, 0), new(4000, 4000, 0), new(4000, 8000, 0), new(0, 8000, 0)];

        return Draw(new OutlineView
        {
            Loops = [new OutlineLoop(corners.Select((corner, index) => new[] { corner, corners[(index + 1) % corners.Length] }).ToArray())],
            LineBrush = Brushes.Blue,
            SurfaceBrush = Brushes.LightBlue,
            DirectionBrush = Brushes.Red
        });
    }

    [Benchmark]
    public RenderTargetBitmap Sheet()
    {
        return Draw(new SheetView
        {
            SheetSize = new Size(841, 594),
            Viewports = [new Rect(40, 40, 300, 200), new Rect(440, 40, 300, 200), new Rect(40, 340, 300, 200)],
            ViewportBorderBrush = Brushes.Blue,
            ViewportBrush = Brushes.LightBlue,
            LineBrush = Brushes.Black
        });
    }

    [Benchmark]
    public RenderTargetBitmap MaterialLayers()
    {
        return Draw(new MaterialLayersView
        {
            Layers = Enumerable.Range(1, 8).Select(static number => new MaterialLayer(number * 10, Colors.Tan)).ToArray(),
            StartText = "Exterior",
            EndText = "Interior",
            TotalText = "360 mm",
            LineBrush = Brushes.Black,
            LabelBrush = Brushes.Black
        });
    }

    [Benchmark]
    public RenderTargetBitmap Box()
    {
        return Draw(CreateGeometryView(new BoxGeometry3D { Minimum = default, Maximum = new Vector3D(4000, 3000, 2000) }));
    }

    [Benchmark]
    public RenderTargetBitmap Solid()
    {
        Vector3D[] corners = [new(0, 0, 0), new(4000, 0, 0), new(0, 3000, 0), new(0, 0, 2000)];

        return Draw(CreateGeometryView(new SolidGeometry3D(corners, [0, 2, 1, 0, 1, 3, 0, 3, 2, 1, 2, 3], [[corners[0], corners[1], corners[2], corners[0]], [corners[0], corners[3]], [corners[1], corners[3], corners[2]]]) { Scale = 4 }));
    }

    [Benchmark]
    public RenderTargetBitmap Curve()
    {
        return Draw(CreateGeometryView(new CurveGeometry3D([[new Vector3D(0, 0, 0), new Vector3D(750, 250, 0), new Vector3D(1000, 1000, 0), new Vector3D(2000, 1000, 0)]]) { Diameter = 150 }));
    }

    [Benchmark]
    public RenderTargetBitmap PointGeometry()
    {
        return Draw(CreateGeometryView(new PointGeometry3D { AxisLength = 600 }));
    }

    private static GeometryView CreateGeometryView(Geometry3D geometry)
    {
        return new GeometryView
        {
            Geometry = geometry,
            SurfaceOpacity = 0.8,
            SurfaceColor = Colors.DodgerBlue,
            EdgeColor = Colors.Blue,
            AxisColor = Colors.Red,
            CurveColor = Colors.Blue,
            DirectionColor = Colors.Red,
            XAxisColor = Colors.Red,
            YAxisColor = Colors.Green,
            ZAxisColor = Colors.Blue,
            LineBrush = Brushes.Black
        };
    }

    private RenderTargetBitmap Draw(Control picture)
    {
        picture.Measure(Size.ToSize(1));
        picture.Arrange(new Rect(Size.ToSize(1)));
        _bitmap.Render(picture);

        return _bitmap;
    }
}
