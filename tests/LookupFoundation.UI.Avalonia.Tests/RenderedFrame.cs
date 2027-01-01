using Avalonia;
using Avalonia.Media;
using Avalonia.Media.Imaging;

namespace LookupFoundation.UI.Avalonia.Tests;

/// <summary>
///     Contains the pixels of a rendered window.
/// </summary>
internal sealed class RenderedFrame
{
    private readonly int _width;
    private readonly double _scaling;

    /// <summary>
    ///     Creates a frame from the image of a window.
    /// </summary>
    /// <param name="bitmap">The image of the window.</param>
    /// <param name="scaling">The render scaling of the window.</param>
    public RenderedFrame(Bitmap bitmap, double scaling)
    {
        _width = bitmap.PixelSize.Width;
        _scaling = scaling;
        Pixels = bitmap.ReadPixels();
    }

    /// <summary>
    ///     Gets the colors of the rows from top to bottom.
    /// </summary>
    public Color[] Pixels { get; }

    /// <summary>
    ///     Gets the color of a pixel.
    /// </summary>
    /// <param name="column">The column of the pixel.</param>
    /// <param name="row">The row of the pixel.</param>
    /// <returns>The color.</returns>
    public Color GetPixel(int column, int row)
    {
        return Pixels[row * _width + column];
    }

    /// <summary>
    ///     Gets the color of the pixel at a point of the window.
    /// </summary>
    /// <param name="point">The point in the coordinates of the window.</param>
    /// <returns>The color.</returns>
    public Color GetPixel(Point point)
    {
        return GetPixel((int)(point.X * _scaling), (int)(point.Y * _scaling));
    }

    /// <summary>
    ///     Gets the colors of an area.
    /// </summary>
    /// <param name="area">The area in pixels.</param>
    /// <returns>The colors of the rows from top to bottom.</returns>
    public Color[] GetPixels(PixelRect area)
    {
        return Enumerable.Range(area.Y, area.Height).SelectMany(row => Pixels.Skip(row * _width + area.X).Take(area.Width)).ToArray();
    }
}
