using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;

namespace LookupFoundation.UI.Avalonia.Tests;

/// <summary>
///     Contains extension members for <see cref="Bitmap" />.
/// </summary>
internal static class BitmapExtensions
{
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
