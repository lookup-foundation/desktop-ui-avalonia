using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Media;

namespace LookupFoundation.UI.Avalonia.Inspection;

/// <summary>
///     Represents a picture of a geometry as a shaded model with its edges, its directions, and its axes.
/// </summary>
[PublicAPI]
public sealed partial class GeometryView : Control
{
    private const double Padding = 20;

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

        var figures = _figures.Select(figure => (figure, FindColor(figure))).ToArray();
        var projection = CreateProjection();
        using var raster = new SurfaceRaster(Bounds.Size, TopLevel.GetTopLevel(this)?.RenderScaling ?? 1);

        var renderer = new GeometryRenderer(context, raster, projection);
        renderer.Draw(figures, Math.Clamp(SurfaceOpacity, 0, 1) * (Geometry is PointGeometry3D ? PlaneOpacity : 1));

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
        var scale = new Size(right - left + diameter, bottom - top + diameter).CalculateScale(area.Size);

        return new AxonometricProjection(scale, area.Center - new Point(left + right, top + bottom) * (scale / 2));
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
}
