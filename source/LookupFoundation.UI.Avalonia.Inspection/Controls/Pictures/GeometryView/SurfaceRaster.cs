using System.Buffers;
using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;

namespace LookupFoundation.UI.Avalonia.Inspection;

/// <summary>
///     Represents the triangles of a drawing with the depth of the nearest one at each position.
/// </summary>
/// <remarks>The order of the triangles has no effect on the drawing.</remarks>
internal sealed class SurfaceRaster : IDisposable
{
    private const double DefaultDpi = 96;

    /// <summary>
    ///     The number of samples along a side of a pixel on a screen without scaling.
    /// </summary>
    /// <remarks>The average of the samples makes the borders of the triangles smooth.</remarks>
    private const int SamplesPerPixel = 4;

    private readonly double _renderScaling;
    private readonly int _pixelSamples;
    private readonly double _scale;
    private readonly int _width;
    private readonly int _height;
    private readonly float[] _depths;
    private readonly uint[] _colors;

    /// <summary>
    ///     Creates a <see cref="SurfaceRaster" /> without triangles.
    /// </summary>
    /// <param name="size">The size of the drawing.</param>
    /// <param name="renderScaling">The number of pixels of the screen in a unit of the drawing.</param>
    public SurfaceRaster(Size size, double renderScaling)
    {
        _renderScaling = renderScaling;
        _pixelSamples = (int)Math.Ceiling(SamplesPerPixel / renderScaling);
        _scale = renderScaling * _pixelSamples;
        _width = (int)Math.Ceiling(size.Width * renderScaling) * _pixelSamples;
        _height = (int)Math.Ceiling(size.Height * renderScaling) * _pixelSamples;
        _depths = ArrayPool<float>.Shared.Rent(_width * _height);
        _colors = ArrayPool<uint>.Shared.Rent(_width * _height);

        _depths.AsSpan(0, _width * _height).Fill(float.NegativeInfinity);
        _colors.AsSpan(0, _width * _height).Clear();
    }

    /// <summary>
    ///     Adds a triangle.
    /// </summary>
    /// <param name="first">The first corner in the units of the drawing. A nearer corner has a greater third coordinate.</param>
    /// <param name="second">The second corner.</param>
    /// <param name="third">The third corner.</param>
    /// <param name="color">The opaque color, or <see langword="null" /> for a triangle that only covers the lines behind it.</param>
    public void Add(Vector3D first, Vector3D second, Vector3D third, Color? color)
    {
        Add(first, second, third, [0, 0, 0], [color?.ToUInt32() ?? 0]);
    }

    /// <summary>
    ///     Adds a triangle with a continuous shade.
    /// </summary>
    /// <param name="first">The first corner in the units of the drawing. A nearer corner has a greater third coordinate.</param>
    /// <param name="second">The second corner.</param>
    /// <param name="third">The third corner.</param>
    /// <param name="tones">The tones of the three corners from 0 to 1.</param>
    /// <param name="shades">The opaque colors for the tones from 0 to 1 in equal steps.</param>
    public void Add(Vector3D first, Vector3D second, Vector3D third, ReadOnlySpan<double> tones, ReadOnlySpan<uint> shades)
    {
        var lastIndex = shades.Length - 1;
        var (firstShade, secondShade, thirdShade) = (tones[0] * lastIndex, tones[1] * lastIndex, tones[2] * lastIndex);

        first *= _scale;
        second *= _scale;
        third *= _scale;

        var area = GetArea(first, second, third);
        if (area < 0)
        {
            (second, third) = (third, second);
            (secondShade, thirdShade) = (thirdShade, secondShade);
            area = -area;
        }

        // A triangle that is parallel to the view direction has no area
        if (area == 0)
        {
            return;
        }

        var (depthStepX, depthStepY) = GetSteps(first, second, third, area);
        var (shadeStepX, shadeStepY) = GetSteps(first with { Z = firstShade }, second with { Z = secondShade }, third with { Z = thirdShade }, area);
        var darkestShade = Math.Min(firstShade, Math.Min(secondShade, thirdShade));
        var lightestShade = Math.Max(firstShade, Math.Max(secondShade, thirdShade));
        var top = Math.Max((int)Math.Floor(Math.Min(first.Y, Math.Min(second.Y, third.Y))), 0);
        var bottom = Math.Min((int)Math.Ceiling(Math.Max(first.Y, Math.Max(second.Y, third.Y))), _height);

        for (var row = top; row < bottom; row++)
        {
            var y = row + 0.5;
            var (left, right) = (0d, (double)_width);
            ClipRow(first, second, y, ref left, ref right);
            ClipRow(second, third, y, ref left, ref right);
            ClipRow(third, first, y, ref left, ref right);

            var start = (int)Math.Ceiling(left - 0.5);
            var end = Math.Min((int)Math.Floor(right - 0.5), _width - 1);

            // The start of a row without samples can be the greatest integer
            if (start > end)
            {
                continue;
            }

            var depth = first.Z + (start + 0.5 - first.X) * depthStepX + (y - first.Y) * depthStepY;
            var shade = firstShade + (start + 0.5 - first.X) * shadeStepX + (y - first.Y) * shadeStepY;

            for (var index = row * _width + start; index <= row * _width + end; index++, depth += depthStepX, shade += shadeStepX)
            {
                if (depth > _depths[index])
                {
                    _depths[index] = (float)depth;
                    // The steps of a very narrow triangle have a large rounding error
                    _colors[index] = shades[(int)(double.MinNative(double.MaxNative(shade, darkestShade), lightestShade) + 0.5)];
                }
            }
        }
    }

    /// <summary>
    ///     Gets the depth of the nearest triangle at a position.
    /// </summary>
    /// <param name="x">The horizontal coordinate in the units of the drawing.</param>
    /// <param name="y">The vertical coordinate in the units of the drawing.</param>
    /// <returns>The depth, or <see cref="double.NegativeInfinity" /> at a position without triangles.</returns>
    public double GetDepth(double x, double y)
    {
        var column = (int)Math.Floor(x * _scale);
        var row = (int)Math.Floor(y * _scale);

        return column >= 0 && row >= 0 && column < _width && row < _height ? _depths[row * _width + column] / _scale : double.NegativeInfinity;
    }

    /// <summary>
    ///     Gets the distance from a position to the raster.
    /// </summary>
    /// <param name="x">The horizontal coordinate in the units of the drawing.</param>
    /// <param name="y">The vertical coordinate in the units of the drawing.</param>
    /// <returns>The greater of the horizontal and the vertical distance, or 0 inside the raster.</returns>
    public double GetDistance(double x, double y)
    {
        var horizontalDistance = Math.Max(-x, x - _width / _scale);
        var verticalDistance = Math.Max(-y, y - _height / _scale);

        return Math.Max(Math.Max(horizontalDistance, verticalDistance), 0);
    }

    /// <summary>
    ///     Draws the triangles.
    /// </summary>
    /// <param name="context">The context of the drawing.</param>
    public void Draw(DrawingContext context)
    {
        using var bitmap = CreateBitmap();
        context.DrawImage(bitmap, new Rect(bitmap.Size / _renderScaling));
    }

    /// <inheritdoc />
    public void Dispose()
    {
        ArrayPool<float>.Shared.Return(_depths);
        ArrayPool<uint>.Shared.Return(_colors);
    }

    private WriteableBitmap CreateBitmap()
    {
        var size = new PixelSize(_width / _pixelSamples, _height / _pixelSamples);
        var bitmap = new WriteableBitmap(size, new Vector(DefaultDpi, DefaultDpi), PixelFormats.Bgra8888, AlphaFormat.Premul);
        using var buffer = bitmap.Lock();
        var pixels = new int[size.Width];

        for (var row = 0; row < size.Height; row++)
        {
            for (var column = 0; column < size.Width; column++)
            {
                pixels[column] = GetAverage(column * _pixelSamples, row * _pixelSamples);
            }

            Marshal.Copy(pixels, 0, buffer.Address + row * buffer.RowBytes, pixels.Length);
        }

        return bitmap;
    }

    private static double GetArea(Vector3D first, Vector3D second, Vector3D third)
    {
        return (second.X - first.X) * (third.Y - first.Y) - (second.Y - first.Y) * (third.X - first.X);
    }

    // The change of the third coordinate for one sample to the right and for one sample down
    private static (double X, double Y) GetSteps(Vector3D first, Vector3D second, Vector3D third, double area)
    {
        return (((second.Z - first.Z) * (third.Y - first.Y) - (third.Z - first.Z) * (second.Y - first.Y)) / area, ((third.Z - first.Z) * (second.X - first.X) - (second.Z - first.Z) * (third.X - first.X)) / area);
    }

    // The inner side of each edge is to the right of its direction, because the vertical axis points down
    private static void ClipRow(Vector3D start, Vector3D end, double y, ref double left, ref double right)
    {
        var height = end.Y - start.Y;
        var distance = (end.X - start.X) * (y - start.Y);

        if (height == 0)
        {
            if (distance < 0)
            {
                right = double.NegativeInfinity;
            }

            return;
        }

        var x = start.X + distance / height;
        if (height > 0)
        {
            right = Math.Min(right, x);
        }
        else
        {
            left = Math.Max(left, x);
        }
    }

    private int GetAverage(int left, int top)
    {
        uint alpha = 0, red = 0, green = 0, blue = 0;

        for (var row = top; row < top + _pixelSamples; row++)
        {
            foreach (var color in _colors.AsSpan(row * _width + left, _pixelSamples))
            {
                alpha += color >> 24;
                red += color >> 16 & 0xFF;
                green += color >> 8 & 0xFF;
                blue += color & 0xFF;
            }
        }

        var count = (uint)(_pixelSamples * _pixelSamples);

        return (int)(alpha / count << 24 | red / count << 16 | green / count << 8 | blue / count);
    }
}
