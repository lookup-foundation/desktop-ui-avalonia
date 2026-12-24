using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Chrome;
using Avalonia.Input;
using Avalonia.VisualTree;

namespace LookupFoundation.UI.Avalonia.Controls;

/// <summary>
///     Provides the attached properties that track the width of the caption buttons in a window that draws its own title bar.
/// </summary>
/// <remarks>
///     <para>
///         When <see cref="Window.IsExtendedIntoWindowDecorations" /> is <see langword="true" />, the window decorations draw the minimize, maximize, full screen, and close buttons over the window content.
///         <see cref="CaptionButtonsMarginProperty" /> stores the width of the buttons at the left edge in <see cref="Thickness.Left" /> and at the right edge in <see cref="Thickness.Right" />.
///         The value counts only the buttons that the platform and <see cref="WindowDrawnDecorations.TitleBarDecorationsProperty" /> show.
///     </para>
///     <para>
///         The value is zero when the platform draws the title bar itself or when the window shows no caption buttons, for example on a Linux window manager that doesn't extend the client area.
///         The styles of the library track the margin of every window that extends its client area.
///     </para>
/// </remarks>
/// <example>
///     <code lang="xml">
///         &lt;Grid Margin="{Binding $parent[Window].(controls:WindowTitleBar.CaptionButtonsMargin)}" /&gt;
///     </code>
/// </example>
[PublicAPI]
public static partial class WindowTitleBar
{
    static WindowTitleBar()
    {
        IsCaptionButtonsMarginTrackedProperty.Changed.AddClassHandler<Window, bool>(OnIsCaptionButtonsMarginTrackedChanged);
    }

    /// <summary>
    ///     Gets the width of the caption buttons at the left and the right edge of the specified window.
    /// </summary>
    /// <param name="window">The window that draws its own title bar.</param>
    /// <returns>The width of the caption buttons at each edge, or zero when the window shows no drawn caption buttons.</returns>
    /// <remarks>The window assigns the value after each layout pass while <see cref="IsCaptionButtonsMarginTrackedProperty" /> is <see langword="true" />.</remarks>
    [GeneratedAttachedProperty]
    public static partial Thickness GetCaptionButtonsMargin(Window window);

    /// <summary>
    ///     Gets a value indicating whether the specified window updates <see cref="CaptionButtonsMarginProperty" /> after each layout pass.
    /// </summary>
    /// <param name="window">The window that draws its own title bar.</param>
    /// <returns><see langword="true" /> if the window updates the margin; otherwise, <see langword="false" />.</returns>
    /// <remarks>The styles of the library set the value to <see langword="true" /> on every window that extends its client area.</remarks>
    [GeneratedAttachedProperty]
    public static partial bool GetIsCaptionButtonsMarginTracked(Window window);

    private static void OnIsCaptionButtonsMarginTrackedChanged(Window window, AvaloniaPropertyChangedEventArgs<bool> change)
    {
        if (change.NewValue.GetValueOrDefault())
        {
            window.LayoutUpdated += OnWindowLayoutUpdated;
            UpdateCaptionButtonsMargin(window);
            return;
        }

        window.LayoutUpdated -= OnWindowLayoutUpdated;
        window.ClearValue(CaptionButtonsMarginProperty);
    }

    /// <remarks>
    ///     The decorations are siblings of the window in the visual tree.
    ///     Their layout pass raises <see cref="global::Avalonia.Layout.Layoutable.LayoutUpdated" /> on the window too.
    /// </remarks>
    private static void OnWindowLayoutUpdated(object? sender, EventArgs eventArgs)
    {
        if (sender is Window window)
        {
            UpdateCaptionButtonsMargin(window);
        }
    }

    /// <summary>
    ///     Measures the visible caption buttons of the decoration layers and assigns their width at each edge of the window.
    /// </summary>
    /// <remarks>
    ///     The method finds the buttons by <see cref="WindowDecorationProperties.ElementRoleProperty" />.
    ///     Every decorations theme sets the role on its caption buttons.
    ///     A button in the left half of the window counts toward the left edge.
    ///     Any other button counts toward the right edge.
    /// </remarks>
    private static void UpdateCaptionButtonsMargin(Window window)
    {
        if (window.GetVisualParent() is not { } host)
        {
            window.ClearValue(CaptionButtonsMarginProperty);
            return;
        }

        var windowWidth = window.Bounds.Width;
        var left = 0d;
        var right = 0d;

        foreach (var layer in host.GetVisualChildren())
        {
            if (layer == window)
            {
                continue;
            }

            foreach (var visual in layer.GetVisualDescendants())
            {
                if (!IsCaptionButton(visual) || !visual.IsEffectivelyVisible || visual.Bounds.Width <= 0 || visual.TranslatePoint(default, window) is not { } origin)
                {
                    continue;
                }

                var bounds = new Rect(origin, visual.Bounds.Size);
                if (bounds.Center.X < windowWidth / 2)
                {
                    left = Math.Max(left, bounds.Right);
                }
                else
                {
                    right = Math.Max(right, windowWidth - bounds.X);
                }
            }
        }

        window.SetValue(CaptionButtonsMarginProperty, new Thickness(left, 0, right, 0));
    }

    private static bool IsCaptionButton(Visual visual) => WindowDecorationProperties.GetElementRole(visual) is WindowDecorationsElementRole.MinimizeButton
        or WindowDecorationsElementRole.MaximizeButton
        or WindowDecorationsElementRole.FullScreenButton
        or WindowDecorationsElementRole.CloseButton;
}
