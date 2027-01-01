using System.Globalization;
using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Media;

namespace LookupFoundation.UI.Avalonia.Inspection;

/// <summary>
///     Represents a picture of a point in the coordinate system of the axes X, Y, and Z.
/// </summary>
/// <remarks>
///     Dashed lines connect the point with its coordinates, and each axis has the text of its coordinate.
///     The origin of the axes is in the center of the control if the texts have their space beside it.
///     In a narrower control, the axes are shorter in proportion to the width, and the origin moves by the rest of the missing space.
///     The axes have one scale: with a scale for each axis, the points (30, 12, 0.1) and (5, 5, 3) have the same picture.
///     The line of a small coordinate has a minimum length, as a bar with <c>minBarLength</c> in Chart.js: https://github.com/chartjs/Chart.js/blob/66e2ac84bcaa228c17adf8f797021012e63faec6/src/controllers/controller.bar.ts#L750
/// </remarks>
[PublicAPI]
public sealed partial class PointView : Control
{
    /// <summary>
    ///     The radius of the point.
    /// </summary>
    /// <remarks>A point of a 3D chart in Plotly has a diameter of 8: https://github.com/plotly/plotly.js/blob/c9f647821a5aa7669cd6f25dbdecf4dc4beaced1/src/traces/scatter3d/attributes.js#L134</remarks>
    private const double PointRadius = 4;

    /// <summary>
    ///     The length of an axis for which a coordinate can have the length of a dash.
    /// </summary>
    private const double VisibleAxisLength = LineExtensions.DashLength * AxonometricAxes.AxisLength + PointRadius;

    static PointView()
    {
        AffectsRender<PointView>(
            PointProperty,
            XTextProperty,
            YTextProperty,
            ZTextProperty,
            PointBrushProperty,
            LabelBrushProperty,
            TextElement.FontFamilyProperty,
            TextElement.FontSizeProperty);
    }

    /// <summary>
    ///     Gets or sets the coordinates of the point.
    /// </summary>
    /// <value>Defaults to <see langword="null" />: the control draws nothing.</value>
    [GeneratedStyledProperty]
    public partial Vector3D? Point { get; set; }

    /// <summary>
    ///     Gets or sets the text of the coordinate on the X axis, for example the number with its unit.
    /// </summary>
    /// <value>Defaults to <see langword="null" />: the picture shows the number in the format of the current culture.</value>
    [GeneratedStyledProperty]
    public partial string? XText { get; set; }

    /// <summary>
    ///     Gets or sets the text of the coordinate on the Y axis, for example the number with its unit.
    /// </summary>
    /// <value>Defaults to <see langword="null" />: the picture shows the number in the format of the current culture.</value>
    [GeneratedStyledProperty]
    public partial string? YText { get; set; }

    /// <summary>
    ///     Gets or sets the text of the coordinate on the Z axis, for example the number with its unit.
    /// </summary>
    /// <value>Defaults to <see langword="null" />: the picture shows the number in the format of the current culture.</value>
    [GeneratedStyledProperty]
    public partial string? ZText { get; set; }

    /// <summary>
    ///     Gets or sets the brush of the point and of its dashed lines.
    /// </summary>
    [GeneratedStyledProperty]
    public partial IBrush? PointBrush { get; set; }

    /// <summary>
    ///     Gets or sets the brush of the axes and of the texts.
    /// </summary>
    [GeneratedStyledProperty]
    public partial IBrush? LabelBrush { get; set; }

    /// <inheritdoc />
    public override void Render(DrawingContext context)
    {
        if (Point is not { } point)
        {
            return;
        }

        var layout = CreateLayout(point, Bounds.Size);
        var origin = layout.Axes.Origin;

        foreach (var ((_, direction), coordinate) in AxonometricAxes.All.Zip([point.X, point.Y, point.Z]))
        {
            if (coordinate < 0)
            {
                context.DrawLine(new Pen { Brush = LabelBrush, Thickness = AxonometricAxes.AxisThickness }, origin, layout.Axes.Project(-direction).ToPoint());
            }

            context.DrawArrow(LabelBrush, origin, layout.Axes.Project(direction).ToPoint(), AxonometricAxes.AxisThickness, isTowardViewer: false);
        }

        foreach (var label in layout.Labels)
        {
            context.DrawText(label.Text, label.Position);
        }

        AxonometricAxes.DrawDashes(context, PointBrush, layout.XAxisPoint, layout.Foot);
        AxonometricAxes.DrawDashes(context, PointBrush, layout.YAxisPoint, layout.Foot);
        AxonometricAxes.DrawDashes(context, PointBrush, layout.Foot, layout.Position);
        context.DrawEllipse(PointBrush, pen: null, layout.Position, PointRadius, PointRadius);
    }

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer()
    {
        return new PictureAutomationPeer(this, GetValueText, PointProperty, XTextProperty, YTextProperty, ZTextProperty);
    }

    /// <summary>
    ///     Calculates the positions of the point, its coordinates, and the labels.
    /// </summary>
    /// <param name="point">The coordinates of the point.</param>
    /// <param name="size">The size of the picture.</param>
    /// <returns>The positions. The point is nearer to the origin than the ends of the axes, and the labels are farther.</returns>
    internal PointLayout CreateLayout(Vector3D point, Size size)
    {
        var names = AxonometricAxes.All.Select(axis => PictureLabel.CreateText(this, axis.Name, LabelBrush)).ToArray();
        var values = GetTexts(point).Select(text => PictureLabel.CreateText(this, text, LabelBrush)).ToArray();
        var labelHeight = PictureLabel.GetHeight(this);
        var axes = AxonometricAxes.CreateProjection(size, labelHeight);

        // The labels are on the right side, and only a negative coordinate requires the left side
        var horizontalRatio = AxonometricAxes.HorizontalRatio;
        var sideCount = point.X < 0 || point.Y < 0 ? 2 : 1;
        var nameWidth = AxonometricAxes.LabelDistance * horizontalRatio + names.Max(static name => name.Width) / 2 + PictureLabel.Spacing;
        var freeWidth = size.Width - 2 * AxonometricAxes.Padding - nameWidth;
        var valueWidth = values.Max(static value => value.Width);

        // The labels of X and Y have different rows if the axes have at least this length
        var minAxisLength = labelHeight - AxonometricAxes.LabelDistance;
        if (valueWidth > freeWidth - minAxisLength * horizontalRatio * sideCount)
        {
            valueWidth = freeWidth - VisibleAxisLength * horizontalRatio * sideCount;
        }

        // Without this scale, the origin of a narrower picture moves before the axes shorten
        var requiredWidth = axes.Scale * horizontalRatio + nameWidth + valueWidth;
        var widthRatio = Math.Clamp((size.Width / 2 - AxonometricAxes.Padding) / requiredWidth, 0, 1);
        var axisLength = Math.Min((freeWidth - valueWidth) / (horizontalRatio * sideCount), axes.Scale * widthRatio);
        var leftWidth = axisLength * horizontalRatio * (sideCount - 1);
        axes = MoveOrigin(axes with { Scale = axisLength }, size.Width, leftWidth, names, values, valueWidth);

        var projection = axes with { Scale = Math.Max(axisLength - PointRadius, 0) / AxonometricAxes.AxisLength };
        var vector = ExtendShortCoordinates(point, LineExtensions.DashLength / projection.Scale);

        return new PointLayout
        {
            Axes = axes,
            Position = projection.Project(vector).ToPoint(),
            Foot = projection.Project(new Vector3D(vector.X, vector.Y, 0)).ToPoint(),
            XAxisPoint = projection.Project(new Vector3D(vector.X, 0, 0)).ToPoint(),
            YAxisPoint = projection.Project(new Vector3D(0, vector.Y, 0)).ToPoint(),
            Labels = CreateLabels(axes, names, values, valueWidth, labelHeight)
        };
    }

    private string? GetValueText()
    {
        return Point is { } point ? PictureAutomationPeer.JoinCoordinates(GetTexts(point)) : null;
    }

    private string[] GetTexts(Vector3D point)
    {
        return
        [
            XText ?? point.X.ToString(CultureInfo.CurrentCulture),
            YText ?? point.Y.ToString(CultureInfo.CurrentCulture),
            ZText ?? point.Z.ToString(CultureInfo.CurrentCulture)
        ];
    }

    // The origin moves from the center only by the distance that a text on the right or a negative axis on the left requires
    private static AxonometricProjection MoveOrigin(AxonometricProjection axes, double width, double leftWidth, FormattedText[] names, FormattedText[] values, double valueWidth)
    {
        var rightWidth = AxonometricAxes.All.Zip(names, values).Max(label => GetValueLeft(AxonometricAxes.GetLabelCenter(axes, label.First.Direction), label.Second) + Math.Min(label.Third.Width, valueWidth)) - axes.Origin.X;
        var originX = Math.Max(Math.Min(axes.Origin.X, width - AxonometricAxes.Padding - rightWidth), AxonometricAxes.Padding + leftWidth);

        return axes with { Origin = axes.Origin.WithX(originX) };
    }

    private static PictureLabel[] CreateLabels(AxonometricProjection axes, FormattedText[] names, FormattedText[] values, double valueWidth, double labelHeight)
    {
        var centers = AxonometricAxes.All.Select(axis => AxonometricAxes.GetLabelCenter(axes, axis.Direction)).ToArray();

        // Short axes have less space between the labels of Y and Z than the height of a label
        centers[2] = centers[2].WithY(Math.Min(centers[2].Y, centers[1].Y - labelHeight));

        return [.. centers.SelectMany((center, index) => CreateRow(center, names[index], values[index]))];

        IEnumerable<PictureLabel> CreateRow(Point center, FormattedText name, FormattedText value)
        {
            if (value.Width > valueWidth)
            {
                PictureLabel.Trim(value, valueWidth);
            }

            yield return new PictureLabel(name, center - new Point(name.Width / 2, name.Height / 2));
            yield return new PictureLabel(value, new Point(GetValueLeft(center, name), center.Y - value.Height / 2));
        }
    }

    private static double GetValueLeft(Point nameCenter, FormattedText name)
    {
        return nameCenter.X + name.Width / 2 + PictureLabel.Spacing;
    }

    // The result has a length of up to 1. A coordinate that isn't zero is visible beside a much longer one.
    private static Vector3D ExtendShortCoordinates(Vector3D vector, double minCoordinate)
    {
        if (vector.Length == 0)
        {
            return vector;
        }

        var direction = Vector3D.Normalize(vector);
        var visibleVector = new Vector3D(Extend(direction.X), Extend(direction.Y), Extend(direction.Z));

        return visibleVector * (1 / Math.Max(visibleVector.Length, 1));

        double Extend(double coordinate)
        {
            return coordinate == 0 ? 0 : Math.CopySign(Math.Max(Math.Abs(coordinate), Math.Min(minCoordinate, 1)), coordinate);
        }
    }
}
