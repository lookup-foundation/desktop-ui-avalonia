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
        AffectsRender<DirectionView>(DirectionProperty, AccentBrushProperty, LabelBrushProperty, TextElement.FontFamilyProperty, TextElement.FontSizeProperty);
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
    public partial IBrush? AccentBrush { get; set; }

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

        var axes = AxonometricAxes.CreateProjection(Bounds.Size, PictureLabel.GetHeight(this));
        var origin = axes.Origin;

        foreach (var (name, axis) in AxonometricAxes.All)
        {
            var label = PictureLabel.CreateText(this, name, LabelBrush);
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
            AxonometricAxes.DrawDashes(context, AccentBrush, origin, projection.Project(new Vector3D(vector.X, vector.Y, 0)).ToPoint(), end.ToPoint());
            context.DrawEllipse(AccentBrush, pen: null, origin, ArrowExtensions.OriginRadius, ArrowExtensions.OriginRadius);
        }

        context.DrawArrow(AccentBrush, origin, end.ToPoint(), ArrowExtensions.VectorThickness, end.Z > 0);
    }

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer()
    {
        return new PictureAutomationPeer(this, GetValueText, DirectionProperty);
    }

    private string? GetValueText()
    {
        return Direction is { } direction ? PictureAutomationPeer.JoinCoordinates(new[] { direction.X, direction.Y, direction.Z }.Select(static coordinate => coordinate.ToString(CultureInfo.CurrentCulture))) : null;
    }
}
