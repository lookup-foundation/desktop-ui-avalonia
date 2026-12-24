using Avalonia.Animation;
using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Controls.Templates;
using Avalonia.Headless;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;
using LookupFoundation.UI.Avalonia.Controls;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Controls;

[TestExecutor<HeadlessTestExecutor>]
public sealed class ProgressRingTests
{
    private const double RingSize = 160;

    [Test]
    [Arguments(0d, 0d)]
    [Arguments(40d, 0.4d)]
    [Arguments(100d, 1d)]
    public async Task Value_DeterminateRing_FillsTheShareOfTheRing(double value, double expectedShare)
    {
        // Arrange
        var ring = CreateDeterminateRing(value);
        using var window = ControlWindow.Show(ring);

        // Act
        var filledShare = MeasureFilledShare(window);

        // Assert
        await Assert.That(filledShare).IsEqualTo(expectedShare).Within(0.04)
            .Because("the round caps extend the arc by half its stroke at each end");
    }

    [Test]
    public async Task Value_RangeFrom50To150_FillsTheShareOfTheRange()
    {
        // Arrange
        var ring = CreateDeterminateRing(90);
        ring.Minimum = 50;
        ring.Maximum = 150;

        // Act
        using var window = ControlWindow.Show(ring);
        var filledShare = MeasureFilledShare(window);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(ring.Percentage).IsEqualTo(40d);
            await Assert.That(filledShare).IsEqualTo(0.4).Within(0.04);
        }
    }

    [Test]
    [Arguments(150d, 100d)]
    [Arguments(-10d, 0d)]
    public async Task Value_OutsideTheRange_IsClampedToTheRange(double value, double expectedValue)
    {
        // Arrange
        var ring = CreateDeterminateRing(50);

        // Act
        ring.Value = value;

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(ring.Value).IsEqualTo(expectedValue);
            await Assert.That(ring.Percentage).IsEqualTo(expectedValue);
        }
    }

    [Test]
    public async Task Value_IncreaseWhileShown_AnimatesTheArcFromThePreviousValue()
    {
        // Arrange
        var ring = CreateDeterminateRing(40);
        using var window = ControlWindow.Show(ring);
        var arc = FindArc(ring, "PART_DeterminateArc");

        // Act
        ring.Value = 80;
        RenderFrame(ring);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(arc.SweepAngle).IsGreaterThanOrEqualTo(144d).And.IsLessThan(288d).Because("the animation starts from the arc of the previous value and advances by the time between two frames");
            await Assert.That(arc.GetBaseValue(Arc.SweepAngleProperty)).IsEqualTo(288d);
        }
    }

    [Test]
    public async Task Value_DecreaseDuringTheIncreaseAnimation_DrawsTheSmallerArcAtOnce()
    {
        // Arrange
        var ring = CreateDeterminateRing(40);
        using var window = ControlWindow.Show(ring);
        var arc = FindArc(ring, "PART_DeterminateArc");
        ring.Value = 80;
        RenderFrame(ring);

        // Act
        ring.Value = 20;
        RenderFrame(ring);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(arc.SweepAngle).IsEqualTo(72d).Because("a decrease stops the running animation and draws no animation of its own");
            await Assert.That(MeasureFilledShare(window)).IsEqualTo(0.2).Within(0.04);
        }
    }

    [Test]
    public async Task Percentage_EqualMinimumAndMaximum_IsZero()
    {
        // Arrange
        var ring = CreateDeterminateRing(10);

        // Act
        ring.Minimum = 10;
        ring.Maximum = 10;

        // Assert
        await Assert.That(ring.Percentage).IsEqualTo(0d);
    }

    [Test]
    public async Task IsIndeterminate_Default_SpinsTheArc()
    {
        // Arrange
        var ring = new ProgressRing();
        var easing = new ControlledEasing();
        using var window = ControlWindow.Show(ring);
        var arc = FindArc(ring, "IndeterminateArc");
        var startAngle = arc.StartAngle;

        FindAnimation(ring).Easing = easing;

        // Act
        easing.RenderFrame(ring, progress: 0.25);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(ring.IsIndeterminate).IsTrue();
            await Assert.That(arc.IsEffectivelyVisible).IsTrue();
            await Assert.That(FindArc(ring, "PART_DeterminateArc").IsEffectivelyVisible).IsFalse();
            await Assert.That(arc.StartAngle).IsNotEqualTo(startAngle).Because("the indeterminate arc turns while the ring is active");
        }
    }

    [Test]
    public async Task IsActive_False_DrawsNothingAndKeepsTheSize()
    {
        // Arrange
        var ring = CreateDeterminateRing(100);
        ring.IsActive = false;

        // Act
        using var window = ControlWindow.Show(ring);
        var filledShare = MeasureFilledShare(window);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(filledShare).IsEqualTo(0d);
            await Assert.That(ring.Bounds.Width).IsEqualTo(RingSize);
        }
    }

    [Test]
    public async Task Width_ThemeDefault_Is32()
    {
        // Arrange
        var ring = new ProgressRing();

        // Act
        using var window = ControlWindow.Show(ring);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(ring.Bounds.Width).IsEqualTo(32d);
            await Assert.That(ring.Bounds.Height).IsEqualTo(32d);
        }
    }

    [Test]
    public async Task AutomationPeer_DeterminateRing_ProvidesTheRangeValue()
    {
        // Arrange
        var ring = CreateDeterminateRing(40);
        using var window = ControlWindow.Show(ring);

        // Act
        var peer = ControlAutomationPeer.CreatePeerForElement(ring);
        var rangeValue = peer.GetProvider<IRangeValueProvider>();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(peer.GetAutomationControlType()).IsEqualTo(AutomationControlType.ProgressBar);
            await Assert.That(rangeValue).IsNotNull();
            await Assert.That(rangeValue!.Value).IsEqualTo(40d);
            await Assert.That(rangeValue.IsReadOnly).IsTrue();
        }
    }

    [Test]
    public async Task AutomationPeer_IndeterminateRing_ReportsBusyWithoutRangeValue()
    {
        // Arrange
        var ring = new ProgressRing();
        using var window = ControlWindow.Show(ring);

        // Act
        var peer = ControlAutomationPeer.CreatePeerForElement(ring);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(peer.GetProvider<IRangeValueProvider>()).IsNull();
            await Assert.That(peer.GetName()).IsEqualTo("Busy");
        }
    }

    private static ProgressRing CreateDeterminateRing(double value)
    {
        return new ProgressRing
        {
            IsIndeterminate = false,
            Value = value,
            Width = RingSize,
            Height = RingSize,
            Foreground = Brushes.Black
        };
    }

    private static Arc FindArc(ProgressRing ring, string name)
    {
        return ring.GetTemplateDescendants().OfType<Arc>().Single(arc => arc.Name == name);
    }

    /// <summary>
    ///     Finds the animation that the theme of the ring runs on the indeterminate arc.
    /// </summary>
    private static Animation FindAnimation(ProgressRing ring)
    {
        var theme = (ControlTheme)ring.FindResource(typeof(ProgressRing))!;

        return EnumerateStyles(theme)
            .OfType<StyleBase>()
            .SelectMany(style => style.Animations)
            .OfType<Animation>()
            .Single();

        static IEnumerable<IStyle> EnumerateStyles(IStyle style)
        {
            return style.Children.SelectMany(EnumerateStyles).Prepend(style);
        }
    }

    /// <summary>
    ///     Renders one frame of the window of the ring and advances its animations by the wall time since the last frame.
    /// </summary>
    private static void RenderFrame(ProgressRing ring)
    {
        AvaloniaHeadlessPlatform.ForceRenderTimerTick();
        TopLevel.GetTopLevel(ring)!.RequestAnimationFrame(static _ => { });
        Dispatcher.UIThread.RunJobs();
    }

    /// <summary>
    ///     Samples the ring along its center line at one point per degree and returns the share of dark points.
    /// </summary>
    private static double MeasureFilledShare(ControlWindow window)
    {
        const double centerLineRadius = RingSize * 0.4425;

        var (pixels, stride) = window.Capture();
        var filledPoints = 0;

        for (var degree = 0; degree < 360; degree++)
        {
            var angle = degree * Math.PI / 180;
            var column = (int)Math.Round(RingSize / 2 + centerLineRadius * Math.Cos(angle));
            var row = (int)Math.Round(RingSize / 2 + centerLineRadius * Math.Sin(angle));
            var green = pixels[row * stride + column * 4 + 1];

            if (green < 128)
            {
                filledPoints++;
            }
        }

        return filledPoints / 360d;
    }
}
