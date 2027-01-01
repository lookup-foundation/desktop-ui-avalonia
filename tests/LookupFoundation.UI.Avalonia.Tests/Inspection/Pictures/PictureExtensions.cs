using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml.Styling;
using Avalonia.Media;
using Avalonia.Media.Imaging;

namespace LookupFoundation.UI.Avalonia.Tests.Inspection;

/// <summary>
///     Contains extension members to read the pixels of a picture.
/// </summary>
internal static class PictureExtensions
{
    private static readonly Uri StylesSource = new("avares://LookupFoundation.UI.Avalonia.Inspection/Styles/Styles.axaml");

    /// <summary>
    ///     Adds the styles of the pictures to the application of a test.
    /// </summary>
    public static void IncludePictureStyles()
    {
        Application.Current!.Styles.Add(new StyleInclude(StylesSource)
        {
            Source = StylesSource
        });
    }

    /// <summary>
    ///     Calculates the center of a pixel.
    /// </summary>
    /// <param name="index">The index of the pixel in the rows from top to bottom.</param>
    /// <param name="width">The width of the picture in pixels.</param>
    /// <returns>The position in the picture.</returns>
    public static Point GetPixelCenter(int index, int width)
    {
        var (row, column) = Math.DivRem(index, width);

        return new Point(column + 0.5, row + 0.5);
    }

    /// <summary>
    ///     Defines extensions for <see cref="Control" />.
    /// </summary>
    /// <param name="picture">The picture outside a window. It has only the brushes and the colors of the test.</param>
    extension(Control picture)
    {
        /// <summary>
        ///     Draws the picture and reads its pixels.
        /// </summary>
        /// <param name="size">The size of the picture.</param>
        /// <returns>The colors of the rows from top to bottom.</returns>
        public Color[] ReadPixels(PixelSize size)
        {
            picture.Measure(size.ToSize(1));
            picture.Arrange(new Rect(size.ToSize(1)));

            using var bitmap = new RenderTargetBitmap(size);
            bitmap.Render(picture);

            return bitmap.ReadPixels();
        }

        /// <summary>
        ///     Draws the picture and counts its separate shapes.
        /// </summary>
        /// <param name="size">The size of the picture.</param>
        /// <returns>The number of the groups of adjacent pixels.</returns>
        public int CountRegions(PixelSize size)
        {
            var colors = picture.ReadPixels(size);
            var pixels = Enumerable.Range(0, colors.Length).Where(index => colors[index].A > 0).Select(index => (X: index % size.Width, Y: index / size.Width)).ToHashSet();
            var regionCount = 0;

            while (pixels.Count > 0)
            {
                var region = new Stack<(int X, int Y)>([pixels.First()]);
                regionCount++;

                while (region.TryPop(out var pixel))
                {
                    if (!pixels.Remove(pixel))
                    {
                        continue;
                    }

                    for (var x = pixel.X - 1; x <= pixel.X + 1; x++)
                    {
                        for (var y = pixel.Y - 1; y <= pixel.Y + 1; y++)
                        {
                            region.Push((x, y));
                        }
                    }
                }
            }

            return regionCount;
        }
    }
}
