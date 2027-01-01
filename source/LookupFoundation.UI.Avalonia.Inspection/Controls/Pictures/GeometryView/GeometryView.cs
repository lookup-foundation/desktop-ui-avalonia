using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Media;

namespace LookupFoundation.UI.Avalonia.Inspection;

/// <summary>
///     Represents a picture of a geometry as a shaded model with its edges, its directions, and its axes.
/// </summary>
/// <remarks>
///     ISO 128-2:2022, 5.1: the widths of extra-wide, wide, and narrow lines are in the ratio 4:2:1.
///     ISO 128-24:1999: a visible edge is a continuous wide line, and a hidden edge is a dashed narrow line.
///     Technical illustrations have a bold outline and thin inner lines: https://faculty.cc.gatech.edu/~jarek/graphics/papers/11NPRGooch.pdf
/// </remarks>
[PublicAPI]
public sealed partial class GeometryView : Control
{
    private const double Padding = 20;

    private const double NarrowThickness = 1;
    private const double WideThickness = 2 * NarrowThickness;

    /// <summary>
    ///     The thickness of a curve inside its tube.
    /// </summary>
    private const double CurveThickness = NarrowThickness * ArrowExtensions.WidthRatio;

    /// <summary>
    ///     The thickness of the tube around a curve.
    /// </summary>
    /// <remarks>ISO 128-2:2022, 5.1: 4 is the ratio between an extra-wide and a narrow line.</remarks>
    private const double TubeThickness = 4 * CurveThickness;

    /// <summary>
    ///     The thickness of the edges of the triangles inside a surface.
    /// </summary>
    /// <remarks>These lines are paler than the other edges because they cover a half of a pixel.</remarks>
    private const double TriangleThickness = NarrowThickness / 2;

    /// <summary>
    ///     The smallest height of a triangle whose edges are visible inside a surface.
    /// </summary>
    /// <remarks>ISO 128-2:2022, 6.1: the space between parallel lines is at least 0.7 mm, which is 2.65 units of 1/96 inch.</remarks>
    private const double MinTriangleHeight = 0.7 / 25.4 * 96;

    /// <summary>
    ///     The opacity of the planes of a point.
    /// </summary>
    /// <remarks>
    ///     The default color of the Z axis in the dark theme has the smallest contrast.
    ///     With this opacity, the contrast is 2.75:1 between the axis and its plane, and 1.74:1 between the plane and the background.
    /// </remarks>
    private const double PlaneOpacity = 0.35;

    private IReadOnlyList<GeometryFigure>? _figures;
    private IReadOnlyList<GeometryFigure>? _frameFigures;

    static GeometryView()
    {
        AffectsRender<GeometryView>(
            GeometryProperty,
            FrameProperty,
            SurfaceColorProperty,
            SurfaceOpacityProperty,
            EdgeColorProperty,
            MeshColorProperty,
            NormalColorProperty,
            AxisColorProperty,
            CurveColorProperty,
            DirectionColorProperty,
            XAxisColorProperty,
            YAxisColorProperty,
            ZAxisColorProperty,
            ArePlanesVisibleProperty,
            LineBrushProperty);
    }

    /// <summary>
    ///     Gets or sets the geometry.
    /// </summary>
    /// <value>Defaults to <see langword="null" />: the control draws nothing.</value>
    /// <remarks>
    ///     If an application changes a list of the geometry, it assigns a new geometry.
    ///     The control draws the picture on the UI thread.
    ///     A mesh of 5,000 triangles takes 5 milliseconds.
    ///     A mesh of 100,000 triangles takes 63 milliseconds and allocates 139 MB.
    /// </remarks>
    [GeneratedStyledProperty]
    public partial Geometry3D? Geometry { get; set; }

    /// <summary>
    ///     Gets or sets the geometry that specifies the scale and the center of the picture.
    /// </summary>
    /// <value>Defaults to <see langword="null" />: <see cref="Geometry" /> specifies them.</value>
    /// <remarks>
    ///     While a person changes a size, for example <see cref="MeshGeometry3D.Extrusion" />, the largest size in the frame makes the change visible.
    ///     A geometry that is larger than the frame is larger than the control.
    /// </remarks>
    [GeneratedStyledProperty]
    public partial Geometry3D? Frame { get; set; }

    /// <summary>
    ///     Gets or sets the color of the faces of a box or a solid, of a mesh, or of the tube around a curve, or <see langword="null" /> to hide them.
    /// </summary>
    /// <remarks>
    ///     The lightest triangle has exactly this color, and the others are darker.
    ///     The opacity of the color has no effect: <see cref="SurfaceOpacity" /> specifies the opacity.
    ///     A hidden surface covers the edges behind it.
    /// </remarks>
    [GeneratedStyledProperty]
    public partial Color? SurfaceColor { get; set; }

    /// <summary>
    ///     Gets or sets the opacity of the surface from 0 to 1.
    /// </summary>
    /// <value>Defaults to 1.</value>
    /// <remarks>Dashed lines show the edges behind the surface. If the opacity is 1, the surface covers them.</remarks>
    [GeneratedStyledProperty(DefaultValue = 1.0)]
    public partial double SurfaceOpacity { get; set; }

    /// <summary>
    ///     Gets or sets the color of the edges of a box or a solid, or <see langword="null" /> to hide them.
    /// </summary>
    /// <remarks>The outline of a curved surface of a solid has the same color.</remarks>
    [GeneratedStyledProperty]
    public partial Color? EdgeColor { get; set; }

    /// <summary>
    ///     Gets or sets the color of the edges of the triangles of a mesh, or <see langword="null" /> to hide them.
    /// </summary>
    [GeneratedStyledProperty]
    public partial Color? MeshColor { get; set; }

    /// <summary>
    ///     Gets or sets the color of the arrow that shows the normal in the center of a mesh, or <see langword="null" /> to hide the arrow.
    /// </summary>
    /// <remarks>A closed mesh has no common normal, and the picture has no arrow.</remarks>
    [GeneratedStyledProperty]
    public partial Color? NormalColor { get; set; }

    /// <summary>
    ///     Gets or sets the color of the arrows that show the directions of the axes at two corners of a box, or <see langword="null" /> to hide them.
    /// </summary>
    [GeneratedStyledProperty]
    public partial Color? AxisColor { get; set; }

    /// <summary>
    ///     Gets or sets the color of a curve, or <see langword="null" /> to hide it.
    /// </summary>
    [GeneratedStyledProperty]
    public partial Color? CurveColor { get; set; }

    /// <summary>
    ///     Gets or sets the color of the arrows that show the direction of a curve, or <see langword="null" /> to hide them.
    /// </summary>
    [GeneratedStyledProperty]
    public partial Color? DirectionColor { get; set; }

    /// <summary>
    ///     Gets or sets the color of the X axis through a point and of its plane, or <see langword="null" /> to hide both.
    /// </summary>
    [GeneratedStyledProperty]
    public partial Color? XAxisColor { get; set; }

    /// <summary>
    ///     Gets or sets the color of the Y axis through a point and of its plane, or <see langword="null" /> to hide both.
    /// </summary>
    [GeneratedStyledProperty]
    public partial Color? YAxisColor { get; set; }

    /// <summary>
    ///     Gets or sets the color of the Z axis through a point and of its plane, or <see langword="null" /> to hide both.
    /// </summary>
    [GeneratedStyledProperty]
    public partial Color? ZAxisColor { get; set; }

    /// <summary>
    ///     Gets or sets a value indicating whether the planes through a point are visible.
    /// </summary>
    /// <value>Defaults to <see langword="true" />.</value>
    /// <remarks>A plane has the color of its axis. If this color is <see langword="null" />, the plane is hidden too.</remarks>
    [GeneratedStyledProperty(DefaultValue = true)]
    public partial bool ArePlanesVisible { get; set; }

    /// <summary>
    ///     Gets or sets the brush of the dot at the position of a point.
    /// </summary>
    [GeneratedStyledProperty]
    public partial IBrush? LineBrush { get; set; }

    /// <inheritdoc />
    public override void Render(DrawingContext context)
    {
        if (Bounds is not { Width: > 0, Height: > 0 })
        {
            return;
        }

        _figures ??= GeometryFigures.Create(Geometry);
        if (_figures.Count == 0)
        {
            return;
        }

        var figures = _figures.Select(figure => (Figure: figure, Color: FindColor(figure))).ToArray();
        var projection = CreateProjection();
        using var raster = new SurfaceRaster(Bounds.Size, TopLevel.GetTopLevel(this)?.RenderScaling ?? 1);
        FillRaster(raster, figures, projection);

        var splitter = new LineSplitter(raster);
        var visibleFigures = figures.Where(static item => item.Color is not null).Select(static item => (item.Figure, Brush: new SolidColorBrush(item.Color.GetValueOrDefault()))).ToArray();

        foreach (var (figure, brush) in visibleFigures)
        {
            DrawBehindSurfaces(context, figure, brush, splitter, projection);
        }

        using (context.PushOpacity(Math.Clamp(SurfaceOpacity, 0, 1) * (Geometry is PointGeometry3D ? PlaneOpacity : 1)))
        {
            DrawSurfaces(context, raster, visibleFigures, projection);
        }

        foreach (var (figure, brush) in visibleFigures)
        {
            DrawInFrontOfSurfaces(context, figure, brush, splitter, projection);
        }

        if (Geometry is PointGeometry3D)
        {
            context.DrawEllipse(LineBrush, pen: null, projection.Origin, ArrowExtensions.OriginRadius, ArrowExtensions.OriginRadius);
        }
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == GeometryProperty)
        {
            _figures = null;
        }
        else if (change.Property == FrameProperty)
        {
            _frameFigures = null;
        }
    }

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer()
    {
        return new PictureAutomationPeer(this);
    }

    private AxonometricProjection CreateProjection()
    {
        var (left, top) = (double.PositiveInfinity, double.PositiveInfinity);
        var (right, bottom) = (double.NegativeInfinity, double.NegativeInfinity);

        _frameFigures ??= GeometryFigures.Create(Frame);
        var figures = _frameFigures.Count > 0 ? _frameFigures : _figures ?? [];
        var diameter = figures.OfType<TubeFigure>().Max(static tube => tube.Diameter) ?? 0;

        foreach (var figure in figures)
        {
            foreach (var point in GetPoints(figure))
            {
                var position = AxonometricProjection.Unit.Project(point);
                (left, top) = (Math.Min(left, position.X), Math.Min(top, position.Y));
                (right, bottom) = (Math.Max(right, position.X), Math.Max(bottom, position.Y));
            }
        }

        var area = new Rect(Bounds.Size).Deflate(new Thickness(Math.Min(Padding, Bounds.Width / 2), Math.Min(Padding, Bounds.Height / 2)));
        var scale = Math.Min(GetScale(area.Width, right - left + diameter), GetScale(area.Height, bottom - top + diameter));

        if (double.IsInfinity(scale))
        {
            scale = 1;
        }

        return new AxonometricProjection(scale, area.Center - new Point(left + right, top + bottom) * (scale / 2));

        static double GetScale(double available, double size)
        {
            return size > 0 ? available / size : double.PositiveInfinity;
        }
    }

    private static IEnumerable<Vector3D> GetPoints(GeometryFigure figure)
    {
        return figure switch
        {
            SurfaceFigure surface => surface.Corners,
            EdgesFigure edges => edges.Lines.SelectMany(static line => line),
            CurvesFigure curves => curves.Lines.SelectMany(static line => line),
            AxisFigure axis => [axis.End, -axis.End],
            // These figures are on the figures above or begin there with a length in pixels
            TubeFigure or SilhouetteFigure or TrianglesFigure or DirectionsFigure or NormalFigure or CornerAxesFigure => []
        };
    }

    private Color? FindColor(GeometryFigure figure)
    {
        if (figure is SurfaceFigure { IsPlane: true } && !ArePlanesVisible)
        {
            return null;
        }

        return figure.Part switch
        {
            GeometryPart.Surface => SurfaceColor,
            GeometryPart.Edges => EdgeColor,
            GeometryPart.Mesh => MeshColor,
            GeometryPart.Normal => NormalColor,
            GeometryPart.Axes => AxisColor,
            GeometryPart.Curve => CurveColor,
            GeometryPart.Direction => DirectionColor,
            GeometryPart.XAxis => XAxisColor,
            GeometryPart.YAxis => YAxisColor,
            GeometryPart.ZAxis => ZAxisColor,
            _ => null
        };
    }

    // A surface without a color hides the edges behind it, because these edges have another form
    private static void FillRaster(SurfaceRaster raster, IEnumerable<(GeometryFigure Figure, Color? Color)> figures, AxonometricProjection projection)
    {
        foreach (var (figure, color) in figures)
        {
            if (figure is not SurfaceFigure surface || surface.IsPlane && color is null)
            {
                continue;
            }

            uint[]? shades = null;

            for (var index = 0; index < surface.Corners.Length; index += 3)
            {
                var (first, second, third) = (projection.Project(surface.Corners[index]), projection.Project(surface.Corners[index + 1]), projection.Project(surface.Corners[index + 2]));
                var tones = surface.Tones.AsSpan(index, 3);

                if (color is not { } surfaceColor)
                {
                    raster.Add(first, second, third, color: null);
                }
                else if (Math.Abs(tones[1] - tones[0]) < SurfaceLight.ToneStep && Math.Abs(tones[2] - tones[0]) < SurfaceLight.ToneStep)
                {
                    raster.Add(first, second, third, SurfaceLight.Shade(surfaceColor, tones[0]));
                }
                else
                {
                    raster.Add(first, second, third, tones, shades ??= SurfaceLight.CreateShades(surfaceColor));
                }
            }
        }
    }

    private static void DrawBehindSurfaces(DrawingContext context, GeometryFigure figure, IBrush brush, LineSplitter splitter, AxonometricProjection projection)
    {
        var lines = figure switch
        {
            EdgesFigure edges => edges.Lines,
            AxisFigure axis => [[-axis.End, default]],
            _ => []
        };

        var dashes = lines.SelectMany(line => splitter.Split(projection.ProjectLine(line))).Where(static part => part.Visibility is LineVisibility.Hidden).SelectMany(static part => part.Points.Dash());
        context.DrawGeometry(brush: null, new Pen { Brush = brush, Thickness = NarrowThickness, LineJoin = PenLineJoin.Miter }, CreateGeometry(dashes));
    }

    private static void DrawSurfaces(DrawingContext context, SurfaceRaster raster, IEnumerable<(GeometryFigure Figure, SolidColorBrush Brush)> figures, AxonometricProjection projection)
    {
        foreach (var (figure, brush) in figures)
        {
            if (figure is TubeFigure tube)
            {
                var pen = tube.Diameter is { } diameter ? new Pen(brush, diameter * projection.Scale, lineJoin: PenLineJoin.Round) : CreatePen(brush, TubeThickness);
                context.DrawGeometry(brush: null, pen, CreateGeometry(ProjectLines(tube.Lines, projection)));
            }
        }

        raster.Draw(context);
    }

    private static void DrawInFrontOfSurfaces(DrawingContext context, GeometryFigure figure, IBrush brush, LineSplitter splitter, AxonometricProjection projection)
    {
        switch (figure)
        {
            case EdgesFigure edges:
                DrawVisibleParts(context, brush, edges.Lines.SelectMany(line => splitter.Split(projection.ProjectLine(line))), WideThickness);
                break;
            case SilhouetteFigure silhouette:
                DrawVisibleParts(context, brush, silhouette.Lines.SelectMany(line => splitter.Split(projection.ProjectLine(line))), WideThickness);
                break;
            case TrianglesFigure triangles:
                DrawTriangles(context, brush, triangles, splitter, projection);
                break;
            case CurvesFigure curves:
                context.DrawGeometry(brush: null, CreatePen(brush, CurveThickness), CreateGeometry(ProjectLines(curves.Lines, projection)));
                break;
            case DirectionsFigure directions:
                foreach (var line in directions.Lines)
                {
                    DrawDirections(context, brush, projection.ProjectLine(line));
                }

                break;
            case NormalFigure normal:
                DrawDirection(context, brush, normal.Origin, normal.Direction, ArrowExtensions.VectorThickness, projection);
                break;
            case CornerAxesFigure axes:
                foreach (var direction in new[] { new Vector3D(axes.Sign, 0, 0), new Vector3D(0, axes.Sign, 0), new Vector3D(0, 0, axes.Sign) })
                {
                    DrawDirection(context, brush, axes.Corner, direction, WideThickness, projection);
                }

                break;
            case AxisFigure axis:
                DrawVisibleParts(context, brush, splitter.Split(projection.ProjectLine([-axis.End, default])), NarrowThickness);
                DrawAxis(context, brush, projection.Origin, projection.Project(axis.End).ToPoint());
                break;
        }
    }

    private static void DrawVisibleParts(DrawingContext context, IBrush brush, IEnumerable<LinePart> parts, double outlineThickness)
    {
        var lines = parts.ToLookup(static part => part.Visibility, static IReadOnlyList<Point> (part) => part.Points);

        context.DrawGeometry(brush: null, CreatePen(brush, NarrowThickness), CreateGeometry(lines[LineVisibility.Inner]));
        context.DrawGeometry(brush: null, CreatePen(brush, outlineThickness), CreateGeometry(lines[LineVisibility.Outer]));
    }

    private static void DrawTriangles(DrawingContext context, IBrush brush, TrianglesFigure triangles, LineSplitter splitter, AxonometricProjection projection)
    {
        var innerLines = new List<IReadOnlyList<Point>>();
        var outerLines = new List<IReadOnlyList<Point>>();

        for (var index = 0; index < triangles.Corners.Length; index += 3)
        {
            var (first, second, third) = (projection.Project(triangles.Corners[index]), projection.Project(triangles.Corners[index + 1]), projection.Project(triangles.Corners[index + 2]));
            var isDense = GetHeight(first.ToPoint(), second.ToPoint(), third.ToPoint()) < MinTriangleHeight;

            foreach (var (start, end) in new[] { (first, second), (second, third), (third, first) })
            {
                foreach (var part in splitter.Split([start, end]))
                {
                    if (part.Visibility is LineVisibility.Outer)
                    {
                        outerLines.Add(part.Points);
                    }
                    else if (part.Visibility is LineVisibility.Inner && !isDense)
                    {
                        innerLines.Add(part.Points);
                    }
                }
            }
        }

        context.DrawGeometry(brush: null, CreatePen(brush, TriangleThickness), CreateGeometry(innerLines));
        context.DrawGeometry(brush: null, CreatePen(brush, WideThickness), CreateGeometry(outerLines));
    }

    private static double GetHeight(Point first, Point second, Point third)
    {
        var area = Math.Abs((second.X - first.X) * (third.Y - first.Y) - (second.Y - first.Y) * (third.X - first.X));
        var longestSide = Math.Max(Point.Distance(first, second), Math.Max(Point.Distance(second, third), Point.Distance(third, first)));

        return longestSide > 0 ? area / longestSide : 0;
    }

    // Each straight part that is longer than two heads has a head in its middle. A curve of short parts has one head.
    private static void DrawDirections(DrawingContext context, IBrush brush, Vector3D[] line)
    {
        var points = Array.ConvertAll(line, static position => position.ToPoint());
        var minLength = ArrowExtensions.GetMinLineLength(ArrowExtensions.VectorThickness);
        var segments = points.Zip(points.Skip(1)).Where(segment => Point.Distance(segment.First, segment.Second) >= minLength).ToArray();

        if (segments.Length == 0)
        {
            var (position, index) = points.FindPosition(points.GetLength() / 2);
            var direction = line[index + 1] - line[index];
            context.DrawDirection(brush, position, direction.ToPoint(), ArrowExtensions.VectorThickness, direction.Z > 0);
            return;
        }

        foreach (var (start, end) in segments)
        {
            context.DrawDirection(brush, (start + end) / 2, end - start, ArrowExtensions.VectorThickness, isTowardViewer: false);
        }
    }

    // The length is constant, because an arrow shows a direction and has no size in the model
    private static void DrawDirection(DrawingContext context, IBrush brush, Vector3D origin, Vector3D direction, double thickness, AxonometricProjection projection)
    {
        var start = projection.Project(origin).ToPoint();
        var vector = AxonometricProjection.Unit.Project(direction);
        var length = ArrowExtensions.GetArrowLength(thickness);
        var projectedLength = Point.Distance(default, vector.ToPoint());

        // A vector near the direction to the viewer has a short projection
        var end = projectedLength * length < ArrowExtensions.GetHeadLength(thickness) ? start : start + vector.ToPoint() / projectedLength * length;
        context.DrawArrow(brush, start, end, thickness, vector.Z > 0);
    }

    // The head of a short axis occupies the same part of the axis as the head of a normal
    private static void DrawAxis(DrawingContext context, IBrush brush, Point origin, Point end)
    {
        var length = Point.Distance(origin, end);
        var thickness = Math.Min(WideThickness, WideThickness * length / ArrowExtensions.GetArrowLength(WideThickness));
        context.DrawArrow(brush, origin, end, thickness, isTowardViewer: false);
    }

    private static Pen CreatePen(IBrush brush, double thickness)
    {
        return new Pen(brush, thickness, lineCap: PenLineCap.Round, lineJoin: PenLineJoin.Round);
    }

    private static IEnumerable<IReadOnlyList<Point>> ProjectLines(IEnumerable<Vector3D[]> lines, AxonometricProjection projection)
    {
        return lines.Select(line => Array.ConvertAll(projection.ProjectLine(line), static position => position.ToPoint()));
    }

    private static StreamGeometry CreateGeometry(IEnumerable<IReadOnlyList<Point>> lines)
    {
        var geometry = new StreamGeometry();
        using var context = geometry.Open();

        foreach (var line in lines)
        {
            context.BeginFigure(line[0], isFilled: false);

            foreach (var point in line.Skip(1))
            {
                context.LineTo(point);
            }

            context.EndFigure(isClosed: line[0] == line[^1]);
        }

        return geometry;
    }
}
