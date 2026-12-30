using Avalonia;
using Avalonia.Media;

namespace LookupFoundation.UI.Avalonia.Inspection;

/// <summary>
///     Calculates the shades of the faces of a geometry.
/// </summary>
internal static class SurfaceLight
{
    /// <summary>
    ///     The tone of the darkest visible face of a box in relation to its top.
    /// </summary>
    public const double DarkestTone = 0.675;

    /// <summary>
    ///     The largest tone difference that <see cref="CreateShades" /> doesn't show.
    /// </summary>
    public const double ToneStep = 1d / (4 * byte.MaxValue);

    private const double MiddleTone = 0.65;
    private const double ToneRange = 0.35;

    /// <summary>
    ///     Gets the unit vector to the viewer of an axonometric drawing.
    /// </summary>
    public static Vector3D ViewerDirection { get; } = Vector3D.Normalize(new Vector3D(1, -1, 1));

    /// <summary>
    ///     Gets the unit vector to the light.
    /// </summary>
    /// <remarks>
    ///     With this direction, the tones of the three visible faces of a box have equal steps.
    ///     The contrast between two neighboring faces of a solid with the default color is at least 1.24:1 in both themes.
    /// </remarks>
    private static Vector3D LightDirection { get; } = Vector3D.Normalize(new Vector3D(0, -1, 2));

    /// <summary>
    ///     Gets the tone of a triangle.
    /// </summary>
    /// <param name="first">The first corner.</param>
    /// <param name="second">The second corner.</param>
    /// <param name="third">The third corner.</param>
    /// <returns>The part of the color from 0.3 to 1.</returns>
    /// <remarks>Matplotlib has the same range: https://github.com/matplotlib/matplotlib/blob/a009fbaf219d507a24a1c1d4050db7eac876761b/lib/mpl_toolkits/mplot3d/art3d.py#L1740</remarks>
    public static double GetTone(Vector3D first, Vector3D second, Vector3D third)
    {
        var normal = (second - first).Cross(third - first);

        return GetTone(normal, normal);
    }

    /// <summary>
    ///     Gets the tone of a curved surface at a corner of a triangle.
    /// </summary>
    /// <param name="normal">The normal of the surface at the corner.</param>
    /// <param name="triangleNormal">The normal of the triangle.</param>
    /// <returns>The part of the color from 0.3 to 1.</returns>
    public static double GetTone(Vector3D normal, Vector3D triangleNormal)
    {
        var length = normal.Length;
        if (length == 0)
        {
            return MiddleTone;
        }

        // Both sides of a triangle have the same tone
        var direction = Vector3D.Dot(triangleNormal, ViewerDirection) < 0 ? -1 : 1;

        return MiddleTone + ToneRange * direction * Vector3D.Dot(normal, LightDirection) / length;
    }

    /// <summary>
    ///     Creates a shade of a color.
    /// </summary>
    /// <param name="color">The color.</param>
    /// <param name="tone">The part of the color from 0 to 1.</param>
    /// <returns>The shade.</returns>
    public static Color Shade(Color color, double tone)
    {
        return Color.FromRgb((byte)Math.Round(color.R * tone), (byte)Math.Round(color.G * tone), (byte)Math.Round(color.B * tone));
    }

    /// <summary>
    ///     Creates the shades of a color for the tones from 0 to 1.
    /// </summary>
    /// <param name="color">The color.</param>
    /// <returns>The shades in equal steps from black to the color, four for each of the 255 steps of a color channel.</returns>
    public static uint[] CreateShades(Color color)
    {
        var shades = new uint[(int)Math.Round(1 / ToneStep) + 1];
        for (var index = 0; index < shades.Length; index++)
        {
            shades[index] = Shade(color, index * ToneStep).ToUInt32();
        }

        return shades;
    }
}
