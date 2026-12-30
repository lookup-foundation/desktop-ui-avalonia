using Avalonia;

namespace LookupFoundation.UI.Avalonia.Inspection;

/// <summary>
///     Determines whether a surface covers a line, and whether the line is the outline of the drawing.
/// </summary>
internal enum LineVisibility
{
    /// <summary>
    ///     A surface is in front of the line.
    /// </summary>
    Hidden,

    /// <summary>
    ///     The line is in front of the surfaces, with a surface on both sides.
    /// </summary>
    Inner,

    /// <summary>
    ///     The line is in front of the surfaces, with the background on one side.
    /// </summary>
    Outer
}

/// <summary>
///     Represents a part of a line with one visibility.
/// </summary>
/// <param name="Visibility">The visibility.</param>
/// <param name="Points">The points of the part.</param>
internal sealed record LinePart(LineVisibility Visibility, List<Point> Points);

/// <summary>
///     Splits the lines of a drawing at the borders of the surfaces.
/// </summary>
/// <param name="raster">The surfaces.</param>
internal sealed class LineSplitter(SurfaceRaster raster)
{
    /// <summary>
    ///     The distance between the line and the positions beside it.
    /// </summary>
    private const double SideDistance = 1;

    /// <summary>
    ///     The depth by which a surface at a line can be nearer than the line.
    /// </summary>
    /// <remarks>A face of a box is nearer by the square root of 2 at a distance of 1, and a sample of the raster adds its size.</remarks>
    private const double DepthTolerance = 2;

    /// <summary>
    ///     Splits a line.
    /// </summary>
    /// <param name="line">The points of the line with their depths.</param>
    /// <returns>The parts from the start to the end.</returns>
    public List<LinePart> Split(IReadOnlyList<Vector3D> line)
    {
        var parts = new List<LinePart>();

        for (var index = 1; index < line.Count; index++)
        {
            var start = line[index - 1];
            var stepCount = Math.Max((int)Math.Ceiling(Point.Distance(start.ToPoint(), line[index].ToPoint())), 1);
            var step = (line[index] - start) * (1d / stepCount);
            var stepLength = Point.Distance(default, step.ToPoint());
            var number = 0;

            while (number < stepCount)
            {
                var position = start + step * number;
                var center = position + step * 0.5;
                var visibility = GetVisibility(center, step);

                if (parts is not [.., var part])
                {
                    parts.Add(new LinePart(visibility, [position.ToPoint()]));
                }
                else if (part.Visibility != visibility)
                {
                    if (number > 0)
                    {
                        part.Points.Add(position.ToPoint());
                    }

                    parts.Add(new LinePart(visibility, [position.ToPoint()]));
                }

                // Each step outside the raster has the same visibility
                var stepsToRaster = (int)Math.Min(raster.GetDistance(center.X, center.Y) / stepLength, stepCount - number);
                number += Math.Max(stepsToRaster, 1);
            }

            parts[^1].Points.Add(line[index].ToPoint());
        }

        return parts;
    }

    /// <summary>
    ///     Gets the visibility of a line at a position.
    /// </summary>
    /// <param name="position">The position with its depth.</param>
    /// <param name="direction">The direction of the line.</param>
    /// <returns>The visibility.</returns>
    public LineVisibility GetVisibility(Vector3D position, Vector3D direction)
    {
        var length = Point.Distance(default, direction.ToPoint());
        var (sideX, sideY) = length > 0 ? (-direction.Y / length * SideDistance, direction.X / length * SideDistance) : (SideDistance, 0);
        var left = raster.GetDepth(position.X - sideX, position.Y - sideY);
        var right = raster.GetDepth(position.X + sideX, position.Y + sideY);

        if (Math.Min(raster.GetDepth(position.X, position.Y), Math.Min(left, right)) > position.Z + DepthTolerance)
        {
            return LineVisibility.Hidden;
        }

        return double.IsNegativeInfinity(left) || double.IsNegativeInfinity(right) ? LineVisibility.Outer : LineVisibility.Inner;
    }
}
