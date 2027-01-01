using System.Runtime.CompilerServices;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Theme;

/// <summary>
///     Tests the color that an empty window draws over the effect of the system.
/// </summary>
/// <remarks>A transparent pixel of the frame shows the effect.</remarks>
[TestExecutor<HeadlessTestExecutor>]
internal sealed class WindowThemeTests
{
    private static readonly Color Transparent = default;

    public static IEnumerable<WindowTransparencyLevel> GetEffects()
    {
        return [WindowTransparencyLevel.Blur, WindowTransparencyLevel.AcrylicBlur, WindowTransparencyLevel.Mica];
    }

    public static IEnumerable<WindowTransparencyLevel> GetLevelsWithoutEffect()
    {
        return [WindowTransparencyLevel.None, WindowTransparencyLevel.Transparent];
    }

    [Test]
    [MethodDataSource(nameof(GetEffects))]
    public async Task Background_SystemDrawsEffect_IsTransparent(WindowTransparencyLevel effect)
    {
        // Arrange
        using var window = ShowWindow();

        // Act
        ReportTransparencyLevel(window, effect);

        // Assert
        await Assert.That(window.Capture().GetPixel(column: 0, row: 0)).IsEqualTo(Transparent);
    }

    [Test]
    [MethodDataSource(nameof(GetLevelsWithoutEffect))]
    public async Task Background_SystemDrawsNoEffect_IsSolid(WindowTransparencyLevel level)
    {
        // Arrange
        using var window = ShowWindow();
        var color = window.Capture().GetPixel(column: 0, row: 0);
        ReportTransparencyLevel(window, WindowTransparencyLevel.Mica);

        // Act
        ReportTransparencyLevel(window, level);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(window.Capture().GetPixel(column: 0, row: 0)).IsEqualTo(color);
            await Assert.That(color.A).IsEqualTo(byte.MaxValue);
        }
    }

    [Test]
    public async Task Background_StyleOfApplication_IsTransparentOnlyWithEffect()
    {
        // Arrange
        using var window = ShowWindow();
        window.Window.Styles.Add(new Style(static selector => selector.OfType<Window>())
        {
            Setters = { new Setter(TemplatedControl.BackgroundProperty, Brushes.Red) }
        });

        Dispatcher.UIThread.RunJobs();
        var color = window.Capture().GetPixel(column: 0, row: 0);

        // Act
        ReportTransparencyLevel(window, WindowTransparencyLevel.Mica);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(color).IsEqualTo(Colors.Red);
            await Assert.That(window.Capture().GetPixel(column: 0, row: 0)).IsEqualTo(Transparent);
        }
    }

    [Test]
    public async Task Background_LocalValue_IsTheSameWithEffect()
    {
        // Arrange
        using var window = ShowWindow();
        window.Window.Background = Brushes.Red;

        // Act
        ReportTransparencyLevel(window, WindowTransparencyLevel.Mica);

        // Assert
        await Assert.That(window.Capture().GetPixel(column: 0, row: 0)).IsEqualTo(Colors.Red);
    }

    [Test]
    public async Task Background_TransparentWindow_IsTransparentWithoutEffect()
    {
        // Arrange
        using var window = ShowWindow();
        window.Window.TransparencyLevelHint = [WindowTransparencyLevel.Transparent];

        // Act
        window.Window.Background = Brushes.Transparent;
        ReportTransparencyLevel(window, WindowTransparencyLevel.Transparent);

        // Assert
        await Assert.That(window.Capture().GetPixel(column: 0, row: 0)).IsEqualTo(Transparent);
    }

    private static ControlWindow ShowWindow()
    {
        var window = ControlWindow.Show(new Panel());
        window.Window.ClearValue(TemplatedControl.BackgroundProperty);
        Dispatcher.UIThread.RunJobs();

        return window;
    }

    /// <summary>
    ///     Reports the applied transparency level to a window, as the platform of a desktop system does.
    /// </summary>
    /// <param name="window">The window.</param>
    /// <param name="level">The applied level.</param>
    /// <remarks>The headless platform reports only <see cref="WindowTransparencyLevel.None" /> and <see cref="WindowTransparencyLevel.Transparent" />.</remarks>
    private static void ReportTransparencyLevel(ControlWindow window, WindowTransparencyLevel level)
    {
        HandleTransparencyLevelChanged(window.Window, level);
        Dispatcher.UIThread.RunJobs();
    }

    [UnsafeAccessor(UnsafeAccessorKind.Method)]
    private static extern void HandleTransparencyLevelChanged(TopLevel window, WindowTransparencyLevel level);
}
