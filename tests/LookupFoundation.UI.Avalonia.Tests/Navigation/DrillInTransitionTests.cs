using System.Diagnostics.CodeAnalysis;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;
using LookupFoundation.UI.Avalonia.Navigation;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Navigation;

[TestExecutor<HeadlessTestExecutor>]
internal sealed class DrillInTransitionTests
{
    [Test]
    [Arguments(true, 0.94)]
    [Arguments(false, 1.06)]
    public async Task Start_FirstFrame_ShowsThePageThatAppearsTransparentAtTheScaleOfTheDirection(bool forward, double appearingScale)
    {
        // Arrange
        var host = new TransitionHost();
        using var window = ControlWindow.Show(host.Panel);
        var transition = new DrillInTransition();

        // Act
        _ = transition.Start(host.FromPage, host.ToPage, forward, CancellationToken.None);
        using var fromValues = PageValues.Record(host.FromPage);
        using var toValues = PageValues.Record(host.ToPage);
        PageTransitionFrame.Render(host.Panel);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(fromValues.First).IsEqualTo((1d, 1d, 1d)).Because("the page that disappears starts at its size and full opacity");
            await Assert.That(toValues.First).IsEqualTo((appearingScale, appearingScale, 0d));
            await Assert.That(host.ToPage.IsVisible).IsTrue();
        }

        host.CompleteAnimations();
    }

    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task Start_Completed_HidesThePageThatDisappearsAndResetsBothPages(bool forward)
    {
        // Arrange
        var host = new TransitionHost();
        using var window = ControlWindow.Show(host.Panel);
        var transition = new DrillInTransition();

        var drillIn = transition.Start(host.FromPage, host.ToPage, forward, CancellationToken.None);
        PageTransitionFrame.Render(host.Panel);

        // Act
        host.CompleteAnimations();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(drillIn.IsCompletedSuccessfully).IsTrue();
            await Assert.That(host.FromPage.IsVisible).IsFalse();
            await Assert.That(host.ToPage.IsVisible).IsTrue();
            await Assert.That(host.FromPage.Opacity).IsEqualTo(1d).Because("the host shows the page again in a later transition");
            await Assert.That(host.ToPage.Opacity).IsEqualTo(1d);
            await Assert.That(host.FromPage.RenderTransform).IsNull();
            await Assert.That(host.ToPage.RenderTransform).IsNull();
        }
    }

    [Test]
    [Arguments(true)]
    [Arguments(false)]
    [SuppressMessage("ReSharper", "MethodHasAsyncOverload", Justification = "A navigation page cancels its transition on the UI thread. CancelAsync runs the registrations on the thread pool.")]
    public async Task Start_CancelledDuringTheTransition_ResetsBothPagesAtOnce(bool forward)
    {
        // Arrange
        var host = new TransitionHost();
        using var window = ControlWindow.Show(host.Panel);
        using var cancellation = new CancellationTokenSource();
        var transition = new DrillInTransition();

        var drillIn = transition.Start(host.FromPage, host.ToPage, forward, cancellation.Token);
        PageTransitionFrame.Render(host.Panel);

        // Act
        cancellation.Cancel();
        var pagesAtTheCancellation = (host.FromPage.Opacity, host.ToPage.Opacity, host.FromPage.RenderTransform, host.ToPage.RenderTransform);
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(pagesAtTheCancellation).IsEqualTo((1d, 1d, null, null)).Because("the host starts its next transition on the same pages right after the cancellation");
            await Assert.That(drillIn.IsCompletedSuccessfully).IsTrue();
            await Assert.That(host.FromPage.IsVisible).IsTrue().Because("a canceled transition hides no page");
            await Assert.That(host.ToPage.IsVisible).IsTrue();
            await Assert.That(host.FromPage.Opacity).IsEqualTo(1d);
            await Assert.That(host.ToPage.Opacity).IsEqualTo(1d);
            await Assert.That(host.FromPage.RenderTransform).IsNull();
            await Assert.That(host.ToPage.RenderTransform).IsNull();
        }
    }

    [Test]
    public async Task Start_CancelledToken_DoesNotChangeThePages()
    {
        // Arrange
        var host = new TransitionHost();
        using var window = ControlWindow.Show(host.Panel);
        var transition = new DrillInTransition();

        // Act
        var drillIn = transition.Start(host.FromPage, host.ToPage, forward: true, new CancellationToken(canceled: true));

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(drillIn.IsCompletedSuccessfully).IsTrue();
            await Assert.That(host.ToPage.IsVisible).IsFalse();
            await Assert.That(host.FromPage.RenderTransform).IsNull();
            await Assert.That(host.ToPage.RenderTransform).IsNull();
        }
    }

    /// <summary>
    ///     Represents a panel with the two pages of a transition: the visible page and a hidden page on top of it.
    /// </summary>
    private sealed class TransitionHost
    {
        public TransitionHost()
        {
            FromPage = new Border { Background = Brushes.Red };
            ToPage = new Border { Background = Brushes.Blue, IsVisible = false };
            Panel = new Panel
            {
                Width = 200,
                Height = 150,
                Children = { FromPage, ToPage }
            };
        }

        public Panel Panel { get; }

        public Border FromPage { get; }

        public Border ToPage { get; }

        /// <summary>
        ///     Completes the animations of the pages and runs the continuation of the transition.
        /// </summary>
        /// <remarks>
        ///     Avalonia completes an animation when its visual leaves the visual tree.
        ///     The test removes the pages from the panel and doesn't wait for the duration of the transition.
        /// </remarks>
        public void CompleteAnimations()
        {
            Panel.Children.Clear();
            Dispatcher.UIThread.RunJobs();
        }
    }

    /// <summary>
    ///     Represents the scale and the opacity that the frames of a transition give a page, in the order of the frames.
    /// </summary>
    /// <remarks>The record starts after the transition starts: the first values are the values of the first frame.</remarks>
    private sealed class PageValues : IDisposable
    {
        private readonly Visual _page;
        private readonly ScaleTransform _scale;
        private readonly List<double> _opacities = [];
        private readonly List<double> _scalesX = [];
        private readonly List<double> _scalesY = [];

        private PageValues(Visual page, ScaleTransform scale)
        {
            _page = page;
            _scale = scale;
            _page.PropertyChanged += OnPagePropertyChanged;
            _scale.PropertyChanged += OnScalePropertyChanged;
        }

        /// <summary>
        ///     Gets the scale along each axis and the opacity of the first frame.
        /// </summary>
        public (double ScaleX, double ScaleY, double Opacity) First => (_scalesX[0], _scalesY[0], _opacities[0]);

        public void Dispose()
        {
            _page.PropertyChanged -= OnPagePropertyChanged;
            _scale.PropertyChanged -= OnScalePropertyChanged;
        }

        /// <summary>
        ///     Starts the record of a page that a transition animates.
        /// </summary>
        /// <param name="page">A page with the scale transform of the transition.</param>
        /// <returns>The record of the page.</returns>
        public static PageValues Record(Visual page)
        {
            return new PageValues(page, (ScaleTransform)page.RenderTransform!);
        }

        private void OnPagePropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs eventArgs)
        {
            if (eventArgs.Property == Visual.OpacityProperty)
            {
                _opacities.Add((double)eventArgs.NewValue!);
            }
        }

        private void OnScalePropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs eventArgs)
        {
            if (eventArgs.Property == ScaleTransform.ScaleXProperty)
            {
                _scalesX.Add((double)eventArgs.NewValue!);
            }
            else if (eventArgs.Property == ScaleTransform.ScaleYProperty)
            {
                _scalesY.Add((double)eventArgs.NewValue!);
            }
        }
    }
}
