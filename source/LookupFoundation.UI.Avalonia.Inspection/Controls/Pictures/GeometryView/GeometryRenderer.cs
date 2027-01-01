using Avalonia;
using Avalonia.Media;

namespace LookupFoundation.UI.Avalonia.Inspection;

/// <summary>
///     Draws the figures of a geometry.
/// </summary>
/// <remarks>
///     ISO 128-2:2022, 5.1: the widths of extra-wide, wide, and narrow lines are in the ratio 4:2:1.
///     ISO 128-24:1999: a visible edge is a continuous wide line, and a hidden edge is a dashed narrow line.
///     Technical illustrations have a bold outline and thin inner lines: https://faculty.cc.gatech.edu/~jarek/graphics/papers/11NPRGooch.pdf
/// </remarks>
internal sealed class GeometryRenderer
{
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

    private readonly DrawingContext _context;
    private readonly SurfaceRaster _raster;
    private readonly LineSplitter _splitter;
    private readonly AxonometricProjection _projection;

    /// <summary>
    ///     Creates a <see cref="GeometryRenderer" />.
    /// </summary>
    /// <param name="context">The context of the picture.</param>
    /// <param name="raster">A raster without triangles in the size of the picture.</param>
    /// <param name="projection">The position and the scale of the geometry in the picture.</param>
    public GeometryRenderer(DrawingContext context, SurfaceRaster raster, AxonometricProjection projection)
    {
        _context = context;
        _raster = raster;
        _splitter = new LineSplitter(raster);
        _projection = projection;
    }

    /// <summary>
    ///     Draws the figures with the hidden lines behind the surfaces and the visible lines in front of them.
    /// </summary>
    /// <param name="figures">The figures with their colors. A figure without a color is invisible, and its surface hides the lines behind it.</param>
    /// <param name="surfaceOpacity">The opacity of the surfaces from 0 to 1.</param>
    public void Draw(IReadOnlyList<(GeometryFigure Figure, Color? Color)> figures, double surfaceOpacity)
    {
        FillRaster(figures);

        var visibleFigures = figures.Where(static item => item.Color is not null).Select(static item => (item.Figure, Brush: new SolidColorBrush(item.Color.GetValueOrDefault()))).ToArray();

        foreach (var (figure, brush) in visibleFigures)
        {
            DrawBehindSurfaces(figure, brush);
        }

        using (_context.PushOpacity(surfaceOpacity))
        {
            DrawSurfaces(visibleFigures);
        }

        foreach (var (figure, brush) in visibleFigures)
        {
            DrawInFrontOfSurfaces(figure, brush);
        }
    }

    // A surface without a color hides the edges behind it, because these edges have another form
    private void FillRaster(IEnumerable<(GeometryFigure Figure, Color? Color)> figures)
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
                var (first, second, third) = (_projection.Project(surface.Corners[index]), _projection.Project(surface.Corners[index + 1]), _projection.Project(surface.Corners[index + 2]));
                var tones = surface.Tones.AsSpan(index, 3);

                if (color is not { } surfaceColor)
                {
                    _raster.Add(first, second, third, color: null);
                }
                else if (Math.Abs(tones[1] - tones[0]) < SurfaceLight.ToneStep && Math.Abs(tones[2] - tones[0]) < SurfaceLight.ToneStep)
                {
                    _raster.Add(first, second, third, SurfaceLight.Shade(surfaceColor, tones[0]));
                }
                else
                {
                    _raster.Add(first, second, third, tones, shades ??= SurfaceLight.CreateShades(surfaceColor));
                }
            }
        }
    }

    private void DrawBehindSurfaces(GeometryFigure figure, IBrush brush)
    {
        var lines = figure switch
        {
            EdgesFigure edges => edges.Lines,
            AxisFigure axis => [[-axis.End, default]],
            _ => []
        };

        var dashes = lines.SelectMany(line => _splitter.Split(_projection.ProjectLine(line))).Where(static part => part.Visibility is LineVisibility.Hidden).SelectMany(static part => part.Points.Dash());
        _context.DrawGeometry(brush: null, new Pen { Brush = brush, Thickness = NarrowThickness, LineJoin = PenLineJoin.Miter }, CreateGeometry(dashes));
    }

    private void DrawSurfaces(IEnumerable<(GeometryFigure Figure, SolidColorBrush Brush)> figures)
    {
        foreach (var (figure, brush) in figures)
        {
            if (figure is TubeFigure tube)
            {
                var pen = tube.Diameter is { } diameter ? new Pen(brush, diameter * _projection.Scale, lineJoin: PenLineJoin.Round) : CreatePen(brush, TubeThickness);
                _context.DrawGeometry(brush: null, pen, CreateGeometry(ProjectLines(tube.Lines)));
            }
        }

        _raster.Draw(_context);
    }

    private void DrawInFrontOfSurfaces(GeometryFigure figure, IBrush brush)
    {
        switch (figure)
        {
            case EdgesFigure edges:
                DrawVisibleParts(brush, edges.Lines.SelectMany(line => _splitter.Split(_projection.ProjectLine(line))), WideThickness);
                break;
            case SilhouetteFigure silhouette:
                DrawVisibleParts(brush, silhouette.Lines.SelectMany(line => _splitter.Split(_projection.ProjectLine(line))), WideThickness);
                break;
            case TrianglesFigure triangles:
                DrawTriangles(brush, triangles);
                break;
            case CurvesFigure curves:
                _context.DrawGeometry(brush: null, CreatePen(brush, CurveThickness), CreateGeometry(ProjectLines(curves.Lines)));
                break;
            case DirectionsFigure directions:
                foreach (var line in directions.Lines)
                {
                    DrawDirections(brush, _projection.ProjectLine(line));
                }

                break;
            case NormalFigure normal:
                DrawDirection(brush, normal.Origin, normal.Direction, ArrowExtensions.VectorThickness);
                break;
            case CornerAxesFigure axes:
                foreach (var direction in new[] { new Vector3D(axes.Sign, 0, 0), new Vector3D(0, axes.Sign, 0), new Vector3D(0, 0, axes.Sign) })
                {
                    DrawDirection(brush, axes.Corner, direction, WideThickness);
                }

                break;
            case AxisFigure axis:
                DrawVisibleParts(brush, _splitter.Split(_projection.ProjectLine([-axis.End, default])), NarrowThickness);
                DrawAxis(brush, _projection.Origin, _projection.Project(axis.End).ToPoint());
                break;
        }
    }

    private void DrawVisibleParts(IBrush brush, IEnumerable<LinePart> parts, double outlineThickness)
    {
        var lines = parts.ToLookup(static part => part.Visibility, static IReadOnlyList<Point> (part) => part.Points);

        _context.DrawGeometry(brush: null, CreatePen(brush, NarrowThickness), CreateGeometry(lines[LineVisibility.Inner]));
        _context.DrawGeometry(brush: null, CreatePen(brush, outlineThickness), CreateGeometry(lines[LineVisibility.Outer]));
    }

    private void DrawTriangles(IBrush brush, TrianglesFigure triangles)
    {
        var innerLines = new List<IReadOnlyList<Point>>();
        var outerLines = new List<IReadOnlyList<Point>>();

        for (var index = 0; index < triangles.Corners.Length; index += 3)
        {
            var (first, second, third) = (_projection.Project(triangles.Corners[index]), _projection.Project(triangles.Corners[index + 1]), _projection.Project(triangles.Corners[index + 2]));
            var isDense = GetHeight(first.ToPoint(), second.ToPoint(), third.ToPoint()) < MinTriangleHeight;

            foreach (var (start, end) in new[] { (first, second), (second, third), (third, first) })
            {
                foreach (var part in _splitter.Split([start, end]))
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

        _context.DrawGeometry(brush: null, CreatePen(brush, TriangleThickness), CreateGeometry(innerLines));
        _context.DrawGeometry(brush: null, CreatePen(brush, WideThickness), CreateGeometry(outerLines));
    }

    private static double GetHeight(Point first, Point second, Point third)
    {
        var area = Math.Abs((second.X - first.X) * (third.Y - first.Y) - (second.Y - first.Y) * (third.X - first.X));
        var longestSide = Math.Max(Point.Distance(first, second), Math.Max(Point.Distance(second, third), Point.Distance(third, first)));

        return longestSide > 0 ? area / longestSide : 0;
    }

    // Each straight part that is longer than two heads has a head in its middle. A curve of short parts has one head.
    private void DrawDirections(IBrush brush, Vector3D[] line)
    {
        var points = Array.ConvertAll(line, static position => position.ToPoint());
        var minLength = ArrowExtensions.GetMinLineLength(ArrowExtensions.VectorThickness);
        var segments = points.Zip(points.Skip(1)).Where(segment => Point.Distance(segment.First, segment.Second) >= minLength).ToArray();

        if (segments.Length == 0)
        {
            var (position, index) = points.FindPosition(points.GetLength() / 2);
            var direction = line[index + 1] - line[index];
            _context.DrawDirection(brush, position, direction.ToPoint(), ArrowExtensions.VectorThickness, direction.Z > 0);
            return;
        }

        foreach (var (start, end) in segments)
        {
            _context.DrawDirection(brush, (start + end) / 2, end - start, ArrowExtensions.VectorThickness, isTowardViewer: false);
        }
    }

    // The length is constant, because an arrow shows a direction and has no size in the model
    private void DrawDirection(IBrush brush, Vector3D origin, Vector3D direction, double thickness)
    {
        var start = _projection.Project(origin).ToPoint();
        var vector = AxonometricProjection.Unit.Project(direction);
        var length = ArrowExtensions.GetArrowLength(thickness);
        var projectedLength = Point.Distance(default, vector.ToPoint());

        // A vector near the direction to the viewer has a short projection
        var end = projectedLength * length < ArrowExtensions.GetHeadLength(thickness) ? start : start + vector.ToPoint() / projectedLength * length;
        _context.DrawArrow(brush, start, end, thickness, vector.Z > 0);
    }

    // The head of a short axis occupies the same part of the axis as the head of a normal
    private void DrawAxis(IBrush brush, Point origin, Point end)
    {
        var length = Point.Distance(origin, end);
        var thickness = Math.Min(WideThickness, WideThickness * length / ArrowExtensions.GetArrowLength(WideThickness));
        _context.DrawArrow(brush, origin, end, thickness, isTowardViewer: false);
    }

    private static Pen CreatePen(IBrush brush, double thickness)
    {
        return new Pen(brush, thickness, lineCap: PenLineCap.Round, lineJoin: PenLineJoin.Round);
    }

    private IEnumerable<IReadOnlyList<Point>> ProjectLines(IEnumerable<Vector3D[]> lines)
    {
        return lines.Select(line => Array.ConvertAll(_projection.ProjectLine(line), static position => position.ToPoint()));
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
