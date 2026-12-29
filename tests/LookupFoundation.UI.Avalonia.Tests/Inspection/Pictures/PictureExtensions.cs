using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml.Styling;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;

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

    /// <summary>
    ///     Defines extensions for <see cref="Bitmap" />.
    /// </summary>
    /// <param name="bitmap">The image.</param>
    extension(Bitmap bitmap)
    {
        /// <summary>
        ///     Reads the pixels.
        /// </summary>
        /// <returns>The colors of the rows from top to bottom.</returns>
        public Color[] ReadPixels()
        {
            var size = bitmap.PixelSize;
            var pixels = new int[size.Width * size.Height];
            var handle = GCHandle.Alloc(pixels, GCHandleType.Pinned);

            try
            {
                bitmap.CopyPixels(new PixelRect(size), handle.AddrOfPinnedObject(), pixels.Length * sizeof(int), size.Width * sizeof(int));
            }
            finally
            {
                handle.Free();
            }

            var isRedFirst = bitmap.Format == PixelFormats.Rgba8888;

            return
            [
                .. pixels.Select(pixel =>
                {
                    var color = Color.FromUInt32((uint)pixel);

                    return isRedFirst ? Color.FromArgb(color.A, color.B, color.G, color.R) : color;
                })
            ];
        }
    }
}
