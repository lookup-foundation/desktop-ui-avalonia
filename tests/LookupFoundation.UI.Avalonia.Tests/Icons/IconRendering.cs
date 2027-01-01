using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;

namespace LookupFoundation.UI.Avalonia.Tests.Icons;

/// <summary>
///     Provides the brightness of the pixels of an icon rendered black on white at a fixed offset of a headless window.
/// </summary>
internal sealed class IconRendering
{
    /// <summary>
    ///     The distance of the icon from the top-left corner of the window, in device-independent pixels.
    /// </summary>
    public const int Offset = 10;

    private const int WindowSize = 80;

    private readonly RenderedFrame _frame;

    private IconRendering(RenderedFrame frame)
    {
        _frame = frame;
    }

    /// <summary>
    ///     Renders the specified control in a window at a render scaling of 1.
    /// </summary>
    /// <param name="content">The control to render at <see cref="Offset" />.</param>
    /// <returns>The rendered frame.</returns>
    public static IconRendering Render(Control content)
    {
        content.HorizontalAlignment = HorizontalAlignment.Left;
        content.VerticalAlignment = VerticalAlignment.Top;
        content.Margin = new Thickness(Offset);

        var window = new Window
        {
            Width = WindowSize,
            Height = WindowSize,
            Background = Brushes.White,
            Foreground = Brushes.Black,
            Content = content
        };

        window.Show();
        Dispatcher.UIThread.RunJobs();

        using var bitmap = window.CaptureRenderedFrame()!;
        var frame = new RenderedFrame(bitmap, scaling: 1);
        window.Close();

        return new IconRendering(frame);
    }

    /// <summary>
    ///     Gets the brightness of the pixel at the specified position relative to the icon, from 0 for black to 255 for white.
    /// </summary>
    /// <param name="column">The horizontal position relative to the left edge of the icon.</param>
    /// <param name="row">The vertical position relative to the top edge of the icon.</param>
    /// <returns>The green channel of the pixel.</returns>
    public byte GetBrightness(int column, int row)
    {
        return _frame.GetPixel(Offset + column, Offset + row).G;
    }

    /// <summary>
    ///     Gets a value indicating whether two renderings have the same pixels.
    /// </summary>
    /// <param name="other">The rendering to compare with.</param>
    /// <returns><see langword="true" /> if every pixel is equal; otherwise, <see langword="false" />.</returns>
    public bool HasSamePixels(IconRendering other)
    {
        return _frame.Pixels.SequenceEqual(other._frame.Pixels);
    }
}
