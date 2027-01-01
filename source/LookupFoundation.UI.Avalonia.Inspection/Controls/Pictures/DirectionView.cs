using System.Globalization;
using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Media;

namespace LookupFoundation.UI.Avalonia.Inspection;

/// <summary>
///     Represents a picture of a direction as an arrow between the axes X, Y, and Z.
/// </summary>
/// <remarks>
///     Dashed lines to the horizontal plane show the height of the end of the arrow.
///     A direction to the viewer is a circle with a dot, and a direction away from the viewer is a circle with a cross.
/// </remarks>
[PublicAPI]
public sealed partial class DirectionView : Control
{
    static DirectionView()
    {
        AffectsRender<DirectionView>(DirectionProperty, DirectionBrushProperty, LabelBrushProperty, TextElement.FontFamilyProperty, TextElement.FontSizeProperty);
    }

    /// <summary>
    ///     Gets or sets the direction.
    /// </summary>
    /// <value>Defaults to <see langword="null" />: the control draws nothing.</value>
    /// <remarks>
    ///     The length of the vector has no effect on the picture.
    ///     A vector with the length 0 has no direction, and the picture contains only the axes.
    /// </remarks>
    [GeneratedStyledProperty]
    public partial Vector3D? Direction { get; set; }

    /// <summary>
    ///     Gets or sets the brush of the arrow and of its dashed lines.
    /// </summary>
    [GeneratedStyledProperty]
    public partial IBrush? DirectionBrush { get; set; }

    /// <summary>
    ///     Gets or sets the brush of the axes and of their names.
    /// </summary>
    [GeneratedStyledProperty]
    public partial IBrush? LabelBrush { get; set; }

    /// <inheritdoc />
    public override void Render(DrawingContext context)
    {
        if (Direction is not { } direction)
        {
            return;
        }

        var labels = AxonometricAxes.All.Select(axis => PictureLabel.CreateText(this, axis.Name, LabelBrush)).ToArray();
        var axes = CreateProjection(Bounds.Size, labels.Max(static label => label.Width));
        var origin = axes.Origin;

        foreach (var ((_, axis), label) in AxonometricAxes.All.Zip(labels))
        {
            context.DrawArrow(LabelBrush, origin, axes.Project(axis).ToPoint(), AxonometricAxes.AxisThickness, isTowardViewer: false);
            context.DrawText(label, AxonometricAxes.GetLabelCenter(axes, axis) - new Point(label.Width / 2, label.Height / 2));
        }

        if (direction.Length == 0)
        {
            return;
        }

        var projection = axes with { Scale = axes.Scale / AxonometricAxes.AxisLength };
        var vector = Vector3D.Normalize(direction);
        var end = projection.Project(vector);

        if (Point.Distance(origin, end.ToPoint()) >= ArrowExtensions.GetHeadLength(ArrowExtensions.VectorThickness))
        {
            // The projection to the horizontal plane shows the height of the vector
            AxonometricAxes.DrawDashes(context, DirectionBrush, origin, projection.Project(new Vector3D(vector.X, vector.Y, 0)).ToPoint(), end.ToPoint());
            context.DrawEllipse(DirectionBrush, pen: null, origin, ArrowExtensions.OriginRadius, ArrowExtensions.OriginRadius);
        }

        context.DrawArrow(DirectionBrush, origin, end.ToPoint(), ArrowExtensions.VectorThickness, end.Z > 0);
    }

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer()
    {
        return new PictureAutomationPeer(this, GetValueText, DirectionProperty);
    }

    /// <summary>
    ///     Creates the projection for which the axes, their names, and an arrow in any direction fit the picture.
    /// </summary>
    /// <param name="size">The size of the picture.</param>
    /// <param name="labelWidth">The largest width of the name of an axis.</param>
    /// <returns>The projection. Its origin is in the horizontal center.</returns>
    internal AxonometricProjection CreateProjection(Size size, double labelWidth)
    {
        var axes = AxonometricAxes.CreateProjection(size, PictureLabel.GetHeight(this));
        var sideWidth = size.Width / 2 - AxonometricAxes.Padding;
        var axisLength = (sideWidth - labelWidth / 2) / AxonometricAxes.HorizontalRatio - AxonometricAxes.LabelDistance;

        // In a large picture, an arrow between the axes X and Y is wider than an axis with its name
        var arrowLength = sideWidth / (AxonometricAxes.HorizontalRatio * Math.Sqrt(2));

        return axes with { Scale = Math.Max(Math.Min(axes.Scale, Math.Min(axisLength, arrowLength * AxonometricAxes.AxisLength)), 0) };
    }

    private string? GetValueText()
    {
        return Direction is { } direction ? PictureAutomationPeer.JoinCoordinates(new[] { direction.X, direction.Y, direction.Z }.Select(static coordinate => coordinate.ToString(CultureInfo.CurrentCulture))) : null;
    }
}
