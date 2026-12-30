using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Media;

namespace LookupFoundation.UI.Avalonia.Inspection;

/// <summary>
///     Represents a picture of closed loops with the directions of their segments.
/// </summary>
/// <remarks>A loop inside another one is an opening.</remarks>
[PublicAPI]
public sealed partial class OutlineView : Control
{
    private const double Padding = 20;
    /// <summary>
    ///     The opacity of the area between the loops.
    /// </summary>
    /// <remarks>With this opacity, the contrast between a loop and the area is at least 3:1 for each accent color of Windows.</remarks>
    private const double FillOpacity = 0.3;

    private const double LineThickness = 2;

    static OutlineView()
    {
        AffectsRender<OutlineView>(LoopsProperty, AccentBrushProperty, DirectionBrushProperty);
    }

    /// <summary>
    ///     Gets or sets the loops.
    /// </summary>
    /// <value>Defaults to <see langword="null" />: the control draws nothing.</value>
    /// <remarks>
    ///     The scale of the picture depends on the loops.
    ///     A loop with fewer than three points has no area, and the picture doesn't contain it.
    /// </remarks>
    [GeneratedStyledProperty]
    public partial IReadOnlyList<OutlineLoop>? Loops { get; set; }

    /// <summary>
    ///     Gets or sets the brush of the loops and of the area between them.
    /// </summary>
    [GeneratedStyledProperty]
    public partial IBrush? AccentBrush { get; set; }

    /// <summary>
    ///     Gets or sets the brush of the arrows that show the directions of the segments.
    /// </summary>
    /// <remarks>A segment that is shorter than two arrows has no arrow.</remarks>
    [GeneratedStyledProperty]
    public partial IBrush? DirectionBrush { get; set; }

    /// <inheritdoc />
    public override void Render(DrawingContext context)
    {
        if (Loops is not { } loops)
        {
            return;
        }

        // The end of a segment is the start of the next one
        var contours = loops.Select(static loop => ProjectPoints(loop.Segments.SelectMany(static segment => segment.SkipLast(1)))).Where(static contour => contour.Length > 2).ToArray();
        if (contours.Length == 0)
        {
            return;
        }

        var transform = CreateTransform(contours);
        var geometry = CreateGeometry(contours, transform);

        using (context.PushOpacity(FillOpacity))
        {
            context.DrawGeometry(AccentBrush, pen: null, geometry);
        }

        context.DrawGeometry(brush: null, new Pen(AccentBrush, LineThickness, lineJoin: PenLineJoin.Round), geometry);

        foreach (var segment in loops.SelectMany(static loop => loop.Segments))
        {
            DrawDirection(context, [.. ProjectPoints(segment).Select(point => point.Transform(transform))]);
        }
    }

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer()
    {
        return new PictureAutomationPeer(this);
    }

    private static Point[] ProjectPoints(IEnumerable<Vector3D> points)
    {
        return [.. points.Select(static point => AxonometricProjection.Unit.Project(point).ToPoint())];
    }

    // The heads of adjacent short segments overlap
    private void DrawDirection(DrawingContext context, Point[] segment)
    {
        var length = segment.GetLength();
        if (length < ArrowExtensions.GetMinLineLength(ArrowExtensions.VectorThickness))
        {
            return;
        }

        var (position, index) = segment.FindPosition(length / 2);
        context.DrawDirection(DirectionBrush, position, segment[index + 1] - segment[index], ArrowExtensions.VectorThickness, isTowardViewer: false);
    }

    private Matrix CreateTransform(IReadOnlyList<Point[]> contours)
    {
        var points = contours.SelectMany(static contour => contour).ToArray();
        var topLeft = new Point(points.Min(static point => point.X), points.Min(static point => point.Y));
        var bottomRight = new Point(points.Max(static point => point.X), points.Max(static point => point.Y));
        var bounds = new Rect(topLeft, bottomRight);

        var area = new Rect(Padding, Padding, Math.Max(Bounds.Width - 2 * Padding, 0), Math.Max(Bounds.Height - 2 * Padding, 0));
        var scale = Math.Min(GetScale(area.Width, bounds.Width), GetScale(area.Height, bounds.Height));

        // The points of a loop can have the same position
        if (double.IsInfinity(scale))
        {
            scale = 1;
        }

        return Matrix.CreateTranslation(-bounds.Center) * Matrix.CreateScale(scale, scale) * Matrix.CreateTranslation(area.Center);

        static double GetScale(double available, double size) => size > 0 ? available / size : double.PositiveInfinity;
    }

    private static StreamGeometry CreateGeometry(IEnumerable<Point[]> contours, Matrix transform)
    {
        var geometry = new StreamGeometry();
        using var context = geometry.Open();
        context.SetFillRule(FillRule.EvenOdd);

        foreach (var contour in contours)
        {
            context.BeginFigure(contour[0].Transform(transform));

            foreach (var point in contour.Skip(1))
            {
                context.LineTo(point.Transform(transform));
            }

            context.EndFigure(isClosed: true);
        }

        return geometry;
    }
}
