using Avalonia;
using Avalonia.Media;

namespace LookupFoundation.UI.Avalonia.Inspection;

/// <summary>
///     Contains the positions of the axes X, Y, and Z around a value.
/// </summary>
internal static class AxonometricAxes
{
    /// <summary>
    ///     The space between the edge of the picture and its content.
    /// </summary>
    public const double Padding = 8;

    /// <summary>
    ///     The length of an axis in relation to a value with the length 1.
    /// </summary>
    /// <remarks>The projection of a unit vector has a length of up to 1.22, and the labels of the axes are farther than its end.</remarks>
    public const double AxisLength = 1.25;

    /// <summary>
    ///     The distance from the end of an axis to the center of its name.
    /// </summary>
    public const double LabelDistance = 10;

    /// <summary>
    ///     The thickness of an axis and of a dashed line.
    /// </summary>
    public const double AxisThickness = 1;

    /// <summary>
    ///     Gets the names and the directions of the axes.
    /// </summary>
    public static IReadOnlyList<(string Name, Vector3D Direction)> All { get; } =
    [
        ("X", new Vector3D(1, 0, 0)),
        ("Y", new Vector3D(0, 1, 0)),
        ("Z", new Vector3D(0, 0, 1))
    ];

    /// <summary>
    ///     Gets the horizontal length of the X axis and of the Y axis in relation to their length in the drawing.
    /// </summary>
    public static double HorizontalShare { get; } = AxonometricProjection.Unit.Project(new Vector3D(1, 0, 0)).X;

    /// <summary>
    ///     Creates the projection whose vertical axis fills the height of the picture.
    /// </summary>
    /// <param name="size">The size of the picture.</param>
    /// <param name="labelHeight">The height of the name of an axis.</param>
    /// <returns>The projection. An axis with the length 1 ends below its label.</returns>
    public static AxonometricProjection CreateProjection(Size size, double labelHeight)
    {
        // Only the vertical axis has a label above it
        var labelSpace = LabelDistance + labelHeight / 2;
        var length = Math.Max(size.Height - 2 * Padding - labelSpace, 0) / 2;

        return new AxonometricProjection(length, new Point(size.Width / 2, Padding + labelSpace + length));
    }

    /// <summary>
    ///     Finds the center of the name of an axis.
    /// </summary>
    /// <param name="projection">The projection.</param>
    /// <param name="direction">The direction of the axis.</param>
    /// <returns>The position behind the end of the axis.</returns>
    public static Point GetLabelCenter(AxonometricProjection projection, Vector3D direction)
    {
        return (projection with { Scale = projection.Scale + LabelDistance }).Project(direction).ToPoint();
    }

    /// <summary>
    ///     Draws a dashed line of the value.
    /// </summary>
    /// <param name="context">The context of the drawing.</param>
    /// <param name="brush">The brush of the line.</param>
    /// <param name="line">The points of the line.</param>
    public static void DrawDashes(DrawingContext context, IBrush? brush, params IReadOnlyList<Point> line)
    {
        var pen = new Pen(brush, AxisThickness);

        foreach (var dash in line.Dash())
        {
            context.DrawGeometry(brush: null, pen, new PolylineGeometry(dash, isFilled: false));
        }
    }
}
