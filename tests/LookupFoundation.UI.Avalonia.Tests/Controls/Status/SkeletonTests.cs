using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;
using LookupFoundation.UI.Avalonia.Controls;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Controls;

[TestExecutor<HeadlessTestExecutor>]
public sealed class SkeletonTests
{
    /// <summary>
    ///     The time between the skeleton and its bar in milliseconds.
    /// </summary>
    private const double Delay = 300;

    /// <summary>
    ///     The duration of a pulse in milliseconds.
    /// </summary>
    private const double Pulse = 1000;

    [Test]
    [Arguments("Light", 1d)]
    [Arguments("Light", 1.5)]
    [Arguments("Light", 2d)]
    [Arguments("Dark", 1d)]
    [Arguments("Dark", 1.5)]
    [Arguments("Dark", 2d)]
    public async Task Bar_BeforeAndAfterTheDelay_AppearsAfterTheDelay(string variantName, double scaling)
    {
        // Arrange
        var clock = CompositionClock.Stop();
        var skeleton = new Skeleton { Width = 160 };
        using var window = Show(skeleton, variantName, scaling);

        // Act
        var atStart = ReadBarOpacity(window, skeleton, scaling);
        clock.MoveTo(Delay - 1);
        var beforeDelay = ReadBarOpacity(window, skeleton, scaling);
        clock.MoveTo(Delay + 2);
        var afterDelay = ReadBarOpacity(window, skeleton, scaling);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(atStart).IsEqualTo(0);
            await Assert.That(beforeDelay).IsEqualTo(0);
            await Assert.That(afterDelay).IsEqualTo(1).Within(0.1);
        }
    }

    [Test]
    public async Task Bar_AfterTheDelay_PulsesWithoutAnEnd()
    {
        // Arrange
        var clock = CompositionClock.Stop();
        var skeleton = new Skeleton { Width = 160 };
        using var window = Show(skeleton);

        // Act
        double[] progresses = [0.25, 0.5, 0.75, 0.99, 1.5, 100.5, 100.99];
        var opacities = progresses.Select(progress =>
        {
            clock.MoveTo(Delay + Pulse * progress);

            return ReadBarOpacity(window, skeleton);
        }).ToList();

        // Assert
        double[] expectedOpacities = [0.7, 0.4, 0.7, 1, 0.4, 0.4, 1];
        using (Assert.Multiple())
        {
            foreach (var (opacity, expectedOpacity) in opacities.Zip(expectedOpacities))
            {
                await Assert.That(opacity).IsEqualTo(expectedOpacity).Within(0.1);
            }
        }
    }

    [Test]
    public async Task Bar_ReplacedDelayResource_AppearsAfterTheReplacedDelay()
    {
        // Arrange
        var clock = CompositionClock.Stop();
        var skeleton = new Skeleton { Width = 160, Resources = { ["SkeletonDelay"] = TimeSpan.FromMilliseconds(Delay * 2) } };
        using var window = Show(skeleton);

        // Act
        clock.MoveTo(Delay + 2);
        var afterDefaultDelay = ReadBarOpacity(window, skeleton);
        clock.MoveTo(Delay * 2 + 2);
        var afterReplacedDelay = ReadBarOpacity(window, skeleton);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(afterDefaultDelay).IsEqualTo(0);
            await Assert.That(afterReplacedDelay).IsEqualTo(1).Within(0.1);
        }
    }

    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task IsVisible_SkeletonOrContainerIsHidden_StopsThePulseUntilItIsShown(bool hidesContainer)
    {
        // Arrange
        var clock = CompositionClock.Stop();
        var skeleton = new Skeleton { Width = 160 };
        var container = new Panel { Children = { skeleton } };
        Control target = hidesContainer ? container : skeleton;
        using var window = Show(container);
        clock.MoveTo(Delay * 2);
        window.Capture();
        var isAnimatingWhenShown = clock.HasRunningAnimation;

        // Act
        target.IsVisible = false;
        window.Capture();
        var isAnimatingWhenHidden = clock.HasRunningAnimation;

        clock.MoveTo(Delay * 3);
        target.IsVisible = true;
        var atSecondStart = ReadBarOpacity(window, skeleton);
        clock.MoveTo(Delay * 4 + 2);
        var afterSecondDelay = ReadBarOpacity(window, skeleton);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(isAnimatingWhenShown).IsTrue();
            await Assert.That(isAnimatingWhenHidden).IsFalse();
            await Assert.That(atSecondStart).IsEqualTo(0);
            await Assert.That(afterSecondDelay).IsEqualTo(1).Within(0.1);
        }
    }

    [Test]
    public async Task Children_SkeletonIsRemovedAndAdded_StopsAndRestartsThePulse()
    {
        // Arrange
        var clock = CompositionClock.Stop();
        var skeleton = new Skeleton { Width = 160 };
        var container = new Panel { Children = { skeleton } };
        using var window = Show(container);
        clock.MoveTo(Delay * 2);
        window.Capture();

        // Act
        container.Children.Clear();
        window.Capture();
        var isAnimatingWhenRemoved = clock.HasRunningAnimation;

        clock.MoveTo(Delay * 3);
        container.Children.Add(skeleton);
        var atSecondStart = ReadBarOpacity(window, skeleton);
        clock.MoveTo(Delay * 4 + 2);
        var afterSecondDelay = ReadBarOpacity(window, skeleton);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(isAnimatingWhenRemoved).IsFalse();
            await Assert.That(atSecondStart).IsEqualTo(0);
            await Assert.That(afterSecondDelay).IsEqualTo(1).Within(0.1);
        }
    }

    [Test]
    public async Task Children_PulsingSkeletonIsRemoved_ReleasesTheSkeleton()
    {
        // Arrange
        var clock = CompositionClock.Stop();
        var container = new Panel();
        using var window = Show(container);
        var skeleton = AddSkeleton(container);
        clock.MoveTo(Delay * 2);
        window.Capture();

        // Act
        container.Children.Clear();
        window.Capture();
        window.Capture();
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();

        // Assert
        await Assert.That(skeleton.IsAlive).IsFalse();
        return;

        [MethodImpl(MethodImplOptions.NoInlining)]
        static WeakReference AddSkeleton(Panel container)
        {
            var skeleton = new Skeleton { Width = 160 };
            container.Children.Add(skeleton);

            return new WeakReference(skeleton);
        }
    }

    [Test]
    public async Task RequestedThemeVariant_ChangesDuringThePulse_RedrawsTheBar()
    {
        // Arrange
        var clock = CompositionClock.Stop();
        var skeleton = new Skeleton { Width = 160 };
        using var window = Show(skeleton);
        clock.MoveTo(Delay + Pulse / 2);
        window.Capture();

        // Act
        window.Window.RequestedThemeVariant = ThemeVariant.Dark;
        window.Window.Background = Brushes.Black;
        var opacity = ReadBarOpacity(window, skeleton);

        // Assert
        await Assert.That(opacity).IsEqualTo(0.4).Within(0.1);
    }

    [Test]
    public async Task Width_NotSet_FillsTheContainer()
    {
        // Arrange
        var skeleton = new Skeleton();
        var container = new Panel { Width = 200, Children = { skeleton } };

        // Act
        using var window = Show(container);

        // Assert
        await Assert.That(skeleton.Bounds.Size).IsEqualTo(new Size(width: 200, height: 12));
    }

    [Test]
    public async Task Width_SmallerThanTheContainer_PlacesTheBarOnTheLeft()
    {
        // Arrange
        var skeleton = new Skeleton { Width = 160 };
        var container = new Panel { Width = 200, Height = 32, Children = { skeleton } };

        // Act
        using var window = Show(container);

        // Assert
        await Assert.That(skeleton.Bounds).IsEqualTo(new Rect(x: 0, y: 10, width: 160, height: 12));
    }

    [Test]
    public async Task Width_NotSetInAnUnlimitedContainer_IsZero()
    {
        // Arrange
        var skeleton = new Skeleton();
        var container = new StackPanel { Orientation = Orientation.Horizontal, Children = { skeleton } };

        // Act
        using var window = Show(container);

        // Assert
        await Assert.That(skeleton.Bounds.Width).IsEqualTo(0);
    }

    [Test]
    public async Task AutomationPeer_Skeleton_IsNoElementOfAScreenReader()
    {
        // Arrange
        var skeleton = new Skeleton();
        using var window = Show(skeleton);

        // Act
        var peer = ControlAutomationPeer.CreatePeerForElement(skeleton);

        // Assert
        AutomationPeer[] peers = [peer, .. peer.GetChildren()];
        await Assert.That(peers).All().Satisfy(element => element.IsControlElement() || element.IsContentElement(), isElement => isElement.IsFalse());
    }

    private static ControlWindow Show(Control content, string variantName = "Light", double scaling = 1)
    {
        var window = ControlWindow.Show(content);
        window.Window.Background = variantName == "Dark" ? Brushes.Black : Brushes.White;
        window.Window.RequestedThemeVariant = variantName == "Dark" ? ThemeVariant.Dark : ThemeVariant.Light;
        window.Window.SetRenderScaling(scaling);
        Dispatcher.UIThread.RunJobs();

        return window;
    }

    /// <summary>
    ///     Renders the window and compares the center of the bar with the color of its background.
    /// </summary>
    /// <returns>The opacity of the bar, from 0 to 1.</returns>
    private static double ReadBarOpacity(ControlWindow window, Skeleton skeleton, double scaling = 1)
    {
        var (pixels, stride) = window.Capture();
        var center = skeleton.TranslatePoint(skeleton.Bounds.WithX(0).WithY(0).Center, window.Window)!.Value;
        var pixel = pixels[(int)(center.Y * scaling) * stride + (int)(center.X * scaling) * 4];

        var page = ((ISolidColorBrush)window.Window.Background!).Color.B;
        var bar = ((ISolidColorBrush)skeleton.Background!).Color;
        var visibleDifference = Math.Abs(bar.B - page) * (bar.A / 255d);

        return Math.Abs(pixel - page) / visibleDifference;
    }
}
