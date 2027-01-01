using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform;
using Avalonia.Styling;
using Avalonia.Threading;

namespace LookupFoundation.UI.Avalonia.Tests;

/// <summary>
///     Represents a white headless window that shows a control at its top-left corner, sends input to the control, and reads the rendered pixels.
/// </summary>
internal sealed class ControlWindow : IDisposable
{
    private ControlWindow(Window window)
    {
        Window = window;
    }

    /// <summary>
    ///     Gets the window that shows the control.
    /// </summary>
    public Window Window { get; }

    public void Dispose()
    {
        Window.Close();
    }

    /// <summary>
    ///     Shows the specified control in a window of the specified size and runs the layout.
    /// </summary>
    /// <param name="content">The control to show at the top-left corner of the window.</param>
    /// <param name="width">The width of the window.</param>
    /// <param name="height">The height of the window.</param>
    /// <returns>The shown window.</returns>
    public static ControlWindow Show(Control content, double width = 400, double height = 300)
    {
        var window = new Window
        {
            Width = width,
            Height = height,
            Background = Brushes.White,
            Content = new Panel
            {
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Top,
                Children = { content }
            }
        };

        window.Show();
        Dispatcher.UIThread.RunJobs();

        return new ControlWindow(window);
    }

    /// <summary>
    ///     Clicks the center of the specified control with the left mouse button.
    /// </summary>
    /// <param name="target">A control of the window.</param>
    public void Click(Visual target)
    {
        var center = target.TranslatePoint(new Point(target.Bounds.Width / 2, target.Bounds.Height / 2), Window)!.Value;
        Click(center);
    }

    /// <summary>
    ///     Clicks the specified point of the window with the left mouse button.
    /// </summary>
    /// <param name="point">The point in the coordinates of the window.</param>
    public void Click(Point point)
    {
        Window.MouseMove(point);
        Window.MouseDown(point, MouseButton.Left);
        Window.MouseUp(point, MouseButton.Left);
        Dispatcher.UIThread.RunJobs();
    }

    /// <summary>
    ///     Presses and releases the specified key.
    /// </summary>
    /// <param name="key">The key to press.</param>
    /// <param name="modifiers">The modifier keys held down with the key.</param>
    public void Press(Key key, RawInputModifiers modifiers = RawInputModifiers.None)
    {
        Window.KeyPress(key, modifiers, PhysicalKey.None, keySymbol: null);
        Window.KeyRelease(key, modifiers, PhysicalKey.None, keySymbol: null);
        Dispatcher.UIThread.RunJobs();
    }

    /// <summary>
    ///     Moves the focus to the specified control with the pointer and then with the keyboard, and compares the top-left corner of an element.
    /// </summary>
    /// <param name="control">The control to focus.</param>
    /// <param name="element">The control or a part of it with the frame.</param>
    /// <returns>A line of text for each row of 12 pixels, 4 of them outside the element. The character <c>#</c> is a pixel of the frame.</returns>
    public string ReadFocusFrame(Control control, Visual element)
    {
        const int outside = 4;
        const int size = 12;

        // The white and the black line of the frame differ from a dark gray surface
        Window.RequestedThemeVariant = ThemeVariant.Dark;
        Window.Background = Brushes.DimGray;

        control.Focus(NavigationMethod.Pointer);
        Dispatcher.UIThread.RunJobs();
        var (pixels, stride) = Capture();

        Window.FocusManager.Focus(null);
        control.Focus(NavigationMethod.Tab);
        Dispatcher.UIThread.RunJobs();
        var (focusedPixels, _) = Capture();

        var (left, top) = element.TranslatePoint(default, Window)!.Value;
        var rows = Enumerable.Range((int)top - outside, size);
        var columns = Enumerable.Range((int)left - outside, size).ToArray();

        return string.Join('\n', rows.Select(row => string.Concat(columns.Select(column => IsChanged(row * stride + column * 4) ? '#' : '.'))));

        bool IsChanged(int offset)
        {
            return !pixels.AsSpan(offset, length: 4).SequenceEqual(focusedPixels.AsSpan(offset, length: 4));
        }
    }

    /// <summary>
    ///     Renders the window and copies its pixels.
    /// </summary>
    /// <returns>The pixels in the BGRA layout and the length of a row in bytes.</returns>
    public (byte[] Pixels, int Stride) Capture()
    {
        using var frame = Window.CaptureRenderedFrame()!;
        using var buffer = frame.Lock();

        var pixels = new byte[buffer.RowBytes * buffer.Size.Height];
        Marshal.Copy(buffer.Address, pixels, startIndex: 0, pixels.Length);

        if (buffer.Format == PixelFormat.Rgba8888)
        {
            for (var offset = 0; offset < pixels.Length; offset += 4)
            {
                (pixels[offset], pixels[offset + 2]) = (pixels[offset + 2], pixels[offset]);
            }
        }

        return (pixels, buffer.RowBytes);
    }
}
