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
    ///     The largest diameter of a tube in millimeters.
    /// </summary>
    private const double MaximumDiameter = 150;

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
    ///     The largest scale of the solid and the largest length of the axes are the defaults of the control.
    /// </remarks>
    public IReadOnlyList<GeometryKind> Kinds { get; } =
    [
        new()
        {
            Name = "Box",
            SizeName = "Height",
            LargestSize = 4_000,
            SizeStep = 50,
            LargestWidth = 180,
            Create = static size => GeometrySamples.CreateBox(size),
            WriteCode = static size => $"new BoxGeometry3D {{ Minimum = new Vector3D(0, 0, 0), Maximum = new Vector3D(4000, 3000, {size}) }}"
        },
        new()
        {
            Name = "Face",
            SizeName = nameof(MeshGeometry3D.Extrusion),
            LargestSize = 600,
            SizeStep = 10,
            LargestWidth = 190,
            Create = static size => GeometrySamples.Face with { Extrusion = size },
            WriteCode = WriteMesh
        },
        new()
        {
            Name = "Mesh",
            SizeName = nameof(MeshGeometry3D.Extrusion),
            LargestSize = 150,
            SizeStep = 5,
            LargestWidth = 310,
            Create = static size => GeometrySamples.Terrain with { Extrusion = size },
            WriteCode = WriteMesh
        },
        new()
        {
            Name = "Solid",
            SizeName = nameof(SolidGeometry3D.Scale),
            LargestSize = 1,
            SizeStep = 0.01,
            LargestWidth = 190,
            Create = static size => GeometrySamples.Beam with { Scale = size },
            WriteCode = static size => $"new SolidGeometry3D(positions, triangleIndices, edges) {{ Scale = {size} }}"
        },
        new()
        {
            Name = "Curve",
            SizeName = nameof(CurveGeometry3D.Diameter),
            LargestSize = MaximumDiameter,
            SizeStep = 5,
            LargestWidth = 440,
            Create = static size => GeometrySamples.Curve with { Diameter = size },
            WriteCode = WriteCurve
        },
        new()
        {
            Name = "Closed curve",
            SizeName = nameof(CurveGeometry3D.Diameter),
            LargestSize = MaximumDiameter,
            SizeStep = 5,
            LargestWidth = 320,
            Create = static size => GeometrySamples.ClosedCurve with { Diameter = size },
            WriteCode = WriteCurve
        },
        new()
        {
            Name = "Point",
            SizeName = nameof(PointGeometry3D.AxisLength),
            LargestSize = 1,
            SizeStep = 0.01,
            LargestWidth = 200,
            Create = static size => new PointGeometry3D { AxisLength = size },
            WriteCode = static size => $"new PointGeometry3D {{ AxisLength = {size} }}"
        }
    ];

    /// <summary>
    ///     Gets the geometries beside each other: boxes of extreme sizes, open surfaces, a closed surface, solids, curves, and a point.
    /// </summary>
    public IReadOnlyList<GeometryPicture> Geometries { get; } =
    [
        new("Box", GeometrySamples.CreateBox(height: 2_000)),
        new("Long box", new BoxGeometry3D { Minimum = new Vector3D(0, 0, 0), Maximum = new Vector3D(100, 30000, 100) }),
        new("Box without a height", GeometrySamples.CreateBox(height: 0)),
        new("Face", GeometrySamples.Face),
        new("Mesh", GeometrySamples.Terrain),
        new("Closed mesh", GeometrySamples.Pyramid),
        new("Solid", GeometrySamples.Beam),
        new("Solid without a surface", GeometrySamples.Beam) { IsSurfaceVisible = false },
        new("Cylinder", GeometrySamples.Cylinder),
        new("Curve", GeometrySamples.Curve),
        new("Closed curve", GeometrySamples.ClosedCurve),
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
    /// <remarks>In a wider picture, the height limits the scale of the selected kind. The narrowest example area limits the width of a flat curve.</remarks>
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

        // The slider rounds its value to the step and limits it to the range: the step changes first and the size last
        SizeStep = value.SizeStep;
        MaximumSize = value.LargestSize;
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

    private static string WriteMesh(string size)
    {
        return $"new MeshGeometry3D(positions, triangleIndices) {{ Extrusion = {size} }}";
    }

    private static string WriteCurve(string size)
    {
        return $"new CurveGeometry3D(lines) {{ Diameter = {size} }}";
    }

    /// <summary>
    ///     Represents a kind of a geometry with one variable size.
    /// </summary>
    public sealed record GeometryKind
    {
        /// <summary>
        ///     Gets or initializes the name in the list of the kinds.
        /// </summary>
        public required string Name { get; init; }

        /// <summary>
        ///     Gets or initializes the name of the size.
        /// </summary>
        public required string SizeName { get; init; }

        /// <summary>
        ///     Gets or initializes the size that fills the picture.
        /// </summary>
        public required double LargestSize { get; init; }

        /// <summary>
        ///     Gets or initializes the step between two sizes.
        /// </summary>
        public required double SizeStep { get; init; }

        /// <summary>
        ///     Gets or initializes the width in pixels from which the height of the picture limits the scale, as a multiple of 10 up to the narrowest example area.
        /// </summary>
        public required double LargestWidth { get; init; }

        /// <summary>
        ///     Gets or initializes a function that creates the geometry with a size.
        /// </summary>
        public required Func<double, Geometry3D> Create { get; init; }

        /// <summary>
        ///     Gets or initializes a function that writes the C# of the geometry with a size.
        /// </summary>
        public required Func<string, string> WriteCode { get; init; }

        /// <summary>
        ///     Gets the distance between two tick marks of the size: a tenth of the largest size.
        /// </summary>
        public double TickFrequency => LargestSize / 10;
    }
}
