using Avalonia;
using Avalonia.Animation.Easings;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Rendering.Composition;
using Avalonia.Rendering.Composition.Animations;

namespace LookupFoundation.UI.Avalonia.Controls;

/// <summary>
///     Represents a gray bar that pulses while a value loads.
/// </summary>
/// <remarks>
///     <para>
///         The bar is 12 pixels high and as wide as the available space.
///         A container with an unlimited width, for example a horizontal <see cref="StackPanel" />, requires a <see cref="Layoutable.Width" />.
///     </para>
///     <para>
///         The bar appears 300 milliseconds after the skeleton: a value that loads faster shows no bar.
///         The resource <c>SkeletonDelay</c> changes this time.
///     </para>
///     <para>
///         The render thread runs the pulse: the bar moves also while the application works on the UI thread.
///         The pulse stops while the skeleton or a control that contains it is hidden.
///     </para>
///     <para>
///         A screen reader skips the skeleton.
///         The page that loads the values announces the load.
///     </para>
/// </remarks>
[TemplatePart(BarPartName, typeof(Control))]
[PublicAPI]
public class Skeleton : TemplatedControl
{
    /// <summary>
    ///     The name of the template part that pulses.
    /// </summary>
    private const string BarPartName = "PART_Bar";

    /// <summary>
    ///     The key of the resource with the time between the skeleton and its bar.
    /// </summary>
    private const string DelayResourceKey = "SkeletonDelay";

    /// <summary>
    ///     The opacity of the bar in the middle of a pulse.
    /// </summary>
    private const float PulseOpacity = 0.4f;

    /// <summary>
    ///     The duration of one pulse.
    /// </summary>
    private static readonly TimeSpan PulseDuration = TimeSpan.FromSeconds(1);

    /// <summary>
    ///     The easing of each half of the pulse.
    /// </summary>
    private static readonly Easing PulseEasing = new SineEaseInOut();

    /// <summary>
    ///     The bar, or <see langword="null" /> until the template applies.
    /// </summary>
    private Control? _bar;

    /// <summary>
    ///     The composition visual of the pulsing bar, or <see langword="null" /> when no pulse runs.
    /// </summary>
    private CompositionVisual? _pulsingVisual;

    /// <summary>
    ///     The subscription to the visibility of every visual, or <see langword="null" /> outside a visual tree.
    /// </summary>
    private IDisposable? _visibilitySubscription;

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(Skeleton);

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize)
    {
        var size = base.MeasureOverride(availableSize);

        return double.IsFinite(availableSize.Width) ? size.WithWidth(availableSize.Width) : size;
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs eventArgs)
    {
        base.OnApplyTemplate(eventArgs);

        _bar?.AttachedToVisualTree -= OnBarAttachedToVisualTree;
        _bar = eventArgs.NameScope.Find<Control>(BarPartName);
        _bar?.AttachedToVisualTree += OnBarAttachedToVisualTree;
        UpdatePulse();
    }

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs eventArgs)
    {
        base.OnAttachedToVisualTree(eventArgs);

        // Avalonia has no public event for a change of IsEffectivelyVisible.
        _visibilitySubscription = IsVisibleProperty.Changed.AddClassHandler<Visual, bool>((_, _) => UpdatePulse());
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs eventArgs)
    {
        base.OnDetachedFromVisualTree(eventArgs);

        _visibilitySubscription?.Dispose();
        _visibilitySubscription = null;

        // The compositor stops the animations of a visual outside the tree.
        _pulsingVisual = null;
    }

    private void OnBarAttachedToVisualTree(object? sender, VisualTreeAttachmentEventArgs eventArgs)
    {
        UpdatePulse();
    }

    private void UpdatePulse()
    {
        var visual = _bar is { IsEffectivelyVisible: true } ? ElementComposition.GetElementVisual(_bar) : null;
        if (ReferenceEquals(visual, _pulsingVisual))
        {
            return;
        }

        if (_pulsingVisual is not null)
        {
            StopPulse(_pulsingVisual);
        }

        if (visual is not null)
        {
            StartPulse(visual, GetDelay());
        }

        _pulsingVisual = visual;
    }

    private TimeSpan GetDelay()
    {
        return this.TryFindResource(DelayResourceKey, ActualThemeVariant, out var resource) && resource is TimeSpan delay ? delay : TimeSpan.Zero;
    }

    private static void StartPulse(CompositionVisual visual, TimeSpan delay)
    {
        // Avalonia copies the opacity of the bar to its visual at each change of the bar.
        // A copy of another value than the last one stops the animation.
        visual.Opacity = 1;
        visual.StartAnimation(nameof(CompositionVisual.Opacity), CreatePulseAnimation(visual.Compositor, delay));
        visual.StartAnimation(nameof(CompositionVisual.Scale), CreateShowAnimation(visual.Compositor, delay));
    }

    private static void StopPulse(CompositionVisual visual)
    {
        // A set value stops the animation on the render thread. StopAnimation changes the running animations from the UI thread.
        visual.Opacity = 0;
    }

    private static ScalarKeyFrameAnimation CreatePulseAnimation(Compositor compositor, TimeSpan delay)
    {
        var animation = compositor.CreateScalarKeyFrameAnimation();
        animation.DelayTime = delay;
        animation.DelayBehavior = AnimationDelayBehavior.SetInitialValueBeforeDelay;
        animation.Duration = PulseDuration;
        animation.IterationBehavior = AnimationIterationBehavior.Forever;
        animation.InsertKeyFrame(normalizedProgressKey: 0, value: 1, PulseEasing);
        animation.InsertKeyFrame(normalizedProgressKey: 0.5f, PulseOpacity, PulseEasing);
        animation.InsertKeyFrame(normalizedProgressKey: 1, value: 1, PulseEasing);

        return animation;
    }

    /// <summary>
    ///     Creates the animation that shows the bar at its full size after the delay.
    /// </summary>
    /// <remarks>The animation changes the scale because the pulse animates the opacity from the start.</remarks>
    private static Vector3DKeyFrameAnimation CreateShowAnimation(Compositor compositor, TimeSpan delay)
    {
        var animation = compositor.CreateVector3DKeyFrameAnimation();
        animation.DelayTime = delay;
        animation.DelayBehavior = AnimationDelayBehavior.SetInitialValueBeforeDelay;
        animation.InsertKeyFrame(normalizedProgressKey: 0, default);
        animation.InsertKeyFrame(normalizedProgressKey: 1, new Vector3D(X: 1, Y: 1, Z: 1));

        return animation;
    }
}
