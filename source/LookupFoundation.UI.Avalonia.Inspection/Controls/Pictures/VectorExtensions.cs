using Avalonia;

namespace LookupFoundation.UI.Avalonia.Inspection;

/// <summary>
///     Contains the operations on the vectors of a drawing.
/// </summary>
internal static class VectorExtensions
{
    extension(Vector3D vector)
    {
        /// <summary>
        ///     Calculates the cross product of two vectors.
        /// </summary>
        /// <param name="other">The second vector.</param>
        /// <returns>The vector that is perpendicular to both vectors.</returns>
        public Vector3D Cross(Vector3D other)
        {
            return new Vector3D(vector.Y * other.Z - vector.Z * other.Y, vector.Z * other.X - vector.X * other.Z, vector.X * other.Y - vector.Y * other.X);
        }

        /// <summary>
        ///     Converts a position in a drawing with a depth to a point.
        /// </summary>
        /// <returns>The point without the depth.</returns>
        public Point ToPoint()
        {
            return new Point(vector.X, vector.Y);
        }
    }
}
