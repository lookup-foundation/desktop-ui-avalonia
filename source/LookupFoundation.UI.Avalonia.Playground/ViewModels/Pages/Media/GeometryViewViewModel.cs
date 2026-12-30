using System.Globalization;
using Avalonia;
using CommunityToolkit.Mvvm.ComponentModel;
using LookupFoundation.UI.Avalonia.Inspection;
using LookupFoundation.UI.Avalonia.Playground.Markup;
using LookupFoundation.UI.Avalonia.Playground.SampleData;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Media;

/// <summary>
///     Represents the view model of the geometry view page: the kind and the size of the geometry in the first example, the geometries beside each other, and the code of the examples.
/// </summary>
[UsedImplicitly]
public sealed partial class GeometryViewViewModel : ObservableObject
{
    /// <summary>
    ///     The height of the roof in millimeters.
    /// </summary>
    private const double RoofHeight = 1_000;

    /// <summary>
    ///     The radius of the bend of a pipe in millimeters.
    /// </summary>
    private const double BendRadius = 500;

    /// <summary>
    ///     The number of the points on an arc.
    /// </summary>
    private const int ArcPointCount = 17;

    /// <summary>
    ///     Initializes a new instance of the <see cref="GeometryViewViewModel" /> class.
    /// </summary>
    public GeometryViewViewModel()
    {
        SelectedKind = Kinds[0];
    }

    /// <summary>
    ///     Gets the kinds of a geometry that the first example offers.
    /// </summary>
    /// <remarks>
    ///     The largest height of the box is its length.
    ///     The largest extrusion of the mesh is the height of the roof.
    ///     The largest diameter of the tube is two radii of its bend.
    ///     The largest scale of the solid and the largest length of the axes are the defaults of the control.
    /// </remarks>
    public IReadOnlyList<GeometryKind> Kinds { get; } =
    [
        new("Box", "Height", 4_000, 50, 170, static size => CreateBox(size), static size => $"new BoxGeometry3D(new Vector3D(0, 0, 0), new Vector3D(4000, 3000, {size}))"),
        new("Mesh", nameof(MeshGeometry3D.Extrusion), RoofHeight, 10, 280, static size => CreateRoof() with { Extrusion = size }, static size => $"new MeshGeometry3D(positions, triangleIndices) {{ Extrusion = {size} }}"),
        new("Solid", nameof(SolidGeometry3D.Scale), 1, 0.01, 200, static size => CreateStep() with { Scale = size }, static size => $"new SolidGeometry3D(positions, triangleIndices, edges) {{ Scale = {size} }}"),
        new("Curve", nameof(CurveGeometry3D.Diameter), 2 * BendRadius, 10, 220, static size => CreatePipe() with { Diameter = size }, static size => $"new CurveGeometry3D(lines) {{ Diameter = {size} }}"),
        new("Point", nameof(PointGeometry3D.AxisLength), 1, 0.01, 200, static size => new PointGeometry3D { AxisLength = size }, static size => $"new PointGeometry3D {{ AxisLength = {size} }}")
    ];

    /// <summary>
    ///     Gets the geometries beside each other: boxes of extreme sizes, an open surface, a closed surface, a solid, curves, and a point.
    /// </summary>
    public IReadOnlyList<GeometryPicture> Geometries { get; } =
    [
        new("Box", CreateBox(height: 2_500)),
        new("Long box", new BoxGeometry3D(new Vector3D(0, 0, 0), new Vector3D(100, 30000, 100))),
        new("Box without a height", CreateBox(height: 0)),
        new("Open mesh", CreateRoof()),
        new("Closed mesh", CreatePyramid()),
        new("Solid", CreateStep()),
        new("Solid without a surface", CreateStep()) { IsSurfaceVisible = false },
        new("Curves", CreatePipe()),
        new("Closed curve", CreateRing()),
        new("Point", new PointGeometry3D()),
        new("Point without planes", new PointGeometry3D()) { ArePlanesVisible = false }
    ];

    /// <summary>
    ///     Gets or sets the kind of the geometry in the first example: one of <see cref="Kinds" />.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Geometry), nameof(Frame), nameof(IsPoint), nameof(Xaml), nameof(Code))]
    public partial GeometryKind SelectedKind { get; set; }

    /// <summary>
    ///     Gets the largest size of the geometry in the first example.
    /// </summary>
    /// <remarks>The frame of the picture has this size, and the geometry fills the picture.</remarks>
    [ObservableProperty]
    public partial double MaximumSize { get; private set; } = 1;

    /// <summary>
    ///     Gets the step between two sizes of the geometry in the first example.
    /// </summary>
    [ObservableProperty]
    public partial double SizeStep { get; private set; }

    /// <summary>
    ///     Gets or sets the size of the geometry in the first example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Geometry), nameof(Code))]
    public partial double Size { get; set; } = 0.5;

    /// <summary>
    ///     Gets or sets the opacity of the surface in the first example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    public partial double SurfaceOpacity { get; set; } = 0.8;

    /// <summary>
    ///     Gets or sets a value indicating whether the first example has a surface.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    public partial bool IsSurfaceVisible { get; set; } = true;

    /// <summary>
    ///     Gets or sets a value indicating whether the first example has the planes of a point.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    public partial bool ArePlanesVisible { get; set; } = true;

    /// <summary>
    ///     Gets the largest width of the first example in pixels.
    /// </summary>
    /// <remarks>In a wider picture, the height limits the scale of the selected kind.</remarks>
    [ObservableProperty]
    public partial double MaximumWidth { get; private set; }

    /// <summary>
    ///     Gets or sets the width of the first example in pixels.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    public partial double Width { get; set; }

    /// <summary>
    ///     Gets the geometry of the first example.
    /// </summary>
    public Geometry3D Geometry => SelectedKind.Create(Size);

    /// <summary>
    ///     Gets a value indicating whether the geometry of the first example is a point.
    /// </summary>
    /// <remarks>A point has planes in place of a surface.</remarks>
    public bool IsPoint => Geometry is PointGeometry3D;

    /// <summary>
    ///     Gets the geometry that specifies the scale of the first example.
    /// </summary>
    public Geometry3D Frame => SelectedKind.Create(MaximumSize);

    /// <summary>
    ///     Gets the XAML of the first example with the current options.
    /// </summary>
    public string Xaml => XamlSnippet.WriteElement("inspection:GeometryView",
    [
        XamlSnippet.Attribute("Width", Width, double.NaN),
        XamlSnippet.Attribute("Height", PictureOptions.ShapeHeight, double.NaN),
        ("Geometry", "{Binding Geometry}"),
        ("Frame", "{Binding Frame}"),
        ("SurfaceColor", IsSurfaceVisible || IsPoint ? null : "{x:Null}"),
        XamlSnippet.Attribute("SurfaceOpacity", SurfaceOpacity, double.NaN),
        XamlSnippet.Attribute("ArePlanesVisible", ArePlanesVisible || !IsPoint, defaultValue: true)
    ]);

    /// <summary>
    ///     Gets the C# that creates the geometry of the first example.
    /// </summary>
    public string Code => $"Geometry = {WriteGeometry(Size)};\nFrame = {WriteGeometry(MaximumSize)};";

    /// <summary>
    ///     Gets the XAML of the geometries beside each other: a picture with the default options, a picture without a surface, and a picture without the planes of a point.
    /// </summary>
    public string GeometriesXaml => string.Join(separator: '\n', Geometries.Select(WritePicture).Distinct());

    partial void OnSelectedKindChanged(GeometryKind value)
    {
        var sizeRatio = Size / MaximumSize;

        // The slider limits and rounds its value: the range and the step change before the size
        MaximumSize = value.LargestSize;
        SizeStep = value.SizeStep;
        Size = sizeRatio * MaximumSize;

        MaximumWidth = value.LargestWidth;
        Width = MaximumWidth;
    }

    private string WriteGeometry(double size)
    {
        return SelectedKind.WriteCode(size.ToString(CultureInfo.InvariantCulture));
    }

    private static string WritePicture(GeometryPicture picture)
    {
        return XamlSnippet.WriteElement("inspection:GeometryView",
        [
            XamlSnippet.Attribute("Height", PictureOptions.ShapeHeight, double.NaN),
            ("Geometry", "{Binding Geometry}"),
            ("SurfaceColor", picture.IsSurfaceVisible ? null : "{x:Null}"),
            XamlSnippet.Attribute("ArePlanesVisible", picture.ArePlanesVisible, defaultValue: true)
        ]);
    }

    private static BoxGeometry3D CreateBox(double height)
    {
        return new BoxGeometry3D(new Vector3D(0, 0, 0), new Vector3D(4000, 3000, height));
    }

    private static MeshGeometry3D CreateRoof()
    {
        return new MeshGeometry3D(
            [new Vector3D(0, 0, 0), new Vector3D(4000, 0, 0), new Vector3D(0, 1500, RoofHeight), new Vector3D(4000, 1500, RoofHeight), new Vector3D(0, 3000, 0), new Vector3D(4000, 3000, 0)],
            [0, 1, 3, 0, 3, 2, 2, 3, 5, 2, 5, 4]);
    }

    private static MeshGeometry3D CreatePyramid()
    {
        return new MeshGeometry3D(
            [new Vector3D(0, 0, 0), new Vector3D(3000, 0, 0), new Vector3D(3000, 3000, 0), new Vector3D(0, 3000, 0), new Vector3D(1500, 1500, 2500)],
            [0, 1, 4, 1, 2, 4, 2, 3, 4, 3, 0, 4, 0, 2, 1, 0, 3, 2]);
    }

    private static SolidGeometry3D CreateStep()
    {
        const double depth = 2000;
        Vector3D[] front = [new(0, 0, 0), new(3000, 0, 0), new(3000, 0, 1000), new(1500, 0, 1000), new(1500, 0, 2000), new(0, 0, 2000)];
        Vector3D[] back = [.. front.Select(static corner => corner with { Y = depth })];
        var corners = Enumerable.Range(start: 0, front.Length).ToArray();

        // A straight line from the first corner to any other corner is inside the side
        int[] frontIndices = [.. corners.Skip(1).SkipLast(1).SelectMany(static index => new[] { 0, index, index + 1 })];
        int[] sideIndices = [.. corners.SelectMany(index => CreateSide(index, (index + 1) % front.Length, front.Length))];

        return new SolidGeometry3D(
            [.. front, .. back],
            [.. frontIndices, .. frontIndices.Reverse().Select(index => index + front.Length), .. sideIndices],
            [[.. front, front[0]], [.. back, back[0]], .. front.Zip(back, static (start, end) => new[] { start, end })]);
    }

    private static int[] CreateSide(int start, int end, int count)
    {
        return [start, start + count, end + count, start, end + count, end];
    }

    private static CurveGeometry3D CreatePipe()
    {
        var bend = Enumerable.Range(start: 0, ArcPointCount)
            .Select(static index => index * Math.PI / 2 / (ArcPointCount - 1))
            .Select(static angle => new Vector3D(2500 + BendRadius * Math.Sin(angle), 0, BendRadius * (1 - Math.Cos(angle))))
            .ToArray();

        return new CurveGeometry3D([[new Vector3D(0, 0, 0), bend[0]], bend, [bend[^1], new Vector3D(3000, 0, 2500)]]);
    }

    private static CurveGeometry3D CreateRing()
    {
        const int pointCount = 2 * ArcPointCount;

        return new CurveGeometry3D([[.. Enumerable.Range(start: 0, pointCount + 1).Select(static index => index * Math.Tau / pointCount).Select(static angle => new Vector3D(1500 * Math.Cos(angle), 1500 * Math.Sin(angle), 0))]]);
    }

    /// <summary>
    ///     Represents a kind of a geometry with one variable size.
    /// </summary>
    /// <param name="Name">The name in the list of the kinds.</param>
    /// <param name="SizeName">The name of the size.</param>
    /// <param name="LargestSize">The size that fills the picture.</param>
    /// <param name="SizeStep">The step between two sizes.</param>
    /// <param name="LargestWidth">The width in pixels from which the height of the picture limits the scale, as a multiple of 10.</param>
    /// <param name="Create">A function that creates the geometry with a size.</param>
    /// <param name="WriteCode">A function that writes the C# of the geometry with a size.</param>
    public sealed record GeometryKind(string Name, string SizeName, double LargestSize, double SizeStep, double LargestWidth, Func<double, Geometry3D> Create, Func<string, string> WriteCode)
    {
        /// <summary>
        ///     Gets the distance between two tick marks of the size: a tenth of the largest size.
        /// </summary>
        public double TickFrequency => LargestSize / 10;
    }
}
