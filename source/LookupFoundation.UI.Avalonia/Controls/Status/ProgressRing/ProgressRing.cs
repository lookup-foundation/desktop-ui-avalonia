using Avalonia;
using Avalonia.Animation;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Shapes;
using Avalonia.Styling;
using Avalonia.VisualTree;

namespace LookupFoundation.UI.Avalonia.Controls;

/// <summary>
///     Represents a control that shows the progress of an operation as a ring: a filled arc for a known amount of work, or a spinning arc for an unknown amount.
/// </summary>
/// <remarks>
///     <para>
///         The ring is 32 pixels wide and high by default (the size of the WinUI 3 progress ring).
///         It scales its stroke with its size.
///         The theme draws the arc with <see cref="TemplatedControl.Foreground" /> and the track under it with <see cref="TemplatedControl.Background" /> (transparent by default).
///     </para>
///     <para>
///         A determinate ring fills the arc clockwise from the top in proportion to <see cref="RangeBase.Value" /> between <see cref="RangeBase.Minimum" /> and <see cref="RangeBase.Maximum" />.
///         An increase of the value animates the arc at the speed of two seconds for the whole ring.
///         A decrease shows the new value at once.
///     </para>
///     <para>
///         An inactive ring takes its size in the layout and draws nothing.
///     </para>
/// </remarks>
[TemplatePart(DeterminateArcPartName, typeof(Arc))]
[PseudoClasses(ActivePseudoClass, IndeterminatePseudoClass)]
[PublicAPI]
public partial class ProgressRing : RangeBase
{
    /// <summary>
    ///     The name of the template part that draws the arc of a determinate ring.
    /// </summary>
    private const string DeterminateArcPartName = "PART_DeterminateArc";

    /// <summary>
    ///     The pseudo-class that a ring takes when it is active.
    /// </summary>
    private const string ActivePseudoClass = ":active";

    /// <summary>
    ///     The pseudo-class that a ring takes when it is indeterminate.
    /// </summary>
    private const string IndeterminatePseudoClass = ":indeterminate";

    /// <summary>
    ///     The sweep angle of the whole ring, in degrees.
    /// </summary>
    private const double FullRingDegrees = 360;

    /// <summary>
    ///     The time that the arc takes to sweep the whole ring.
    /// </summary>
    private static readonly TimeSpan FullRingDuration = TimeSpan.FromSeconds(2);

    /// <summary>
    ///     The arc of a determinate ring, or <see langword="null" /> until the template applies.
    /// </summary>
    private Arc? _determinateArc;

    /// <summary>
    ///     The cancellation of the running arc animation, or <see langword="null" /> when none runs.
    /// </summary>
    private CancellationTokenSource? _sweepAnimationCancellation;

    /// <summary>
    ///     Initializes a new instance of the <see cref="ProgressRing" /> class.
    /// </summary>
    public ProgressRing()
    {
        UpdatePseudoClasses();
    }

    /// <summary>
    ///     Gets or sets a value indicating whether the ring shows progress.
    /// </summary>
    /// <value>Defaults to <see langword="true" />.</value>
    [GeneratedStyledProperty(DefaultValue = true)]
    public partial bool IsActive { get; set; }

    /// <summary>
    ///     Gets or sets a value indicating whether the ring spins without showing <see cref="RangeBase.Value" />.
    /// </summary>
    /// <value>Defaults to <see langword="true" />.</value>
    [GeneratedStyledProperty(DefaultValue = true)]
    public partial bool IsIndeterminate { get; set; }

    /// <summary>
    ///     Gets the share of the range that <see cref="RangeBase.Value" /> covers.
    /// </summary>
    /// <value>A percentage from 0 to 100, or 0 when <see cref="RangeBase.Minimum" /> equals <see cref="RangeBase.Maximum" />.</value>
    [GeneratedDirectProperty]
    public partial double Percentage { get; private set; }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(ProgressRing);

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs eventArgs)
    {
        base.OnApplyTemplate(eventArgs);

        CancelSweepAnimation();
        _determinateArc = eventArgs.NameScope.Find<Arc>(DeterminateArcPartName);
        _determinateArc?.SweepAngle = ToSweepAngle(Percentage);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (IsRangeProperty(change.Property))
        {
            Percentage = CalculatePercentage();
        }
        else if (change.Property == PercentageProperty)
        {
            UpdateDeterminateArc(change.GetNewValue<double>());
        }
        else if (change.Property == IsActiveProperty || change.Property == IsIndeterminateProperty)
        {
            UpdatePseudoClasses();
        }
    }

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer()
    {
        return new ProgressRingAutomationPeer(this);
    }

    private double CalculatePercentage()
    {
        var range = Maximum - Minimum;
        if (range <= 0)
        {
            return 0;
        }

        return (Value - Minimum) / range * 100;
    }

    private void UpdatePseudoClasses()
    {
        PseudoClasses.Set(ActivePseudoClass, IsActive);
        PseudoClasses.Set(IndeterminatePseudoClass, IsIndeterminate);
    }

    private void UpdateDeterminateArc(double percentage)
    {
        if (_determinateArc is null)
        {
            return;
        }

        var currentSweepAngle = _determinateArc.SweepAngle;
        var targetSweepAngle = ToSweepAngle(percentage);

        CancelSweepAnimation();
        _determinateArc.SweepAngle = targetSweepAngle;

        if (targetSweepAngle <= currentSweepAngle)
        {
            return;
        }

        if (!IsSweepAnimationVisible())
        {
            return;
        }

        _sweepAnimationCancellation = new CancellationTokenSource();
        var animation = CreateSweepAnimation(currentSweepAngle, targetSweepAngle);
        _ = animation.RunAsync(_determinateArc, _sweepAnimationCancellation.Token);
    }

    private bool IsSweepAnimationVisible()
    {
        return IsActive && !IsIndeterminate && this.IsAttachedToVisualTree();
    }

    private void CancelSweepAnimation()
    {
        _sweepAnimationCancellation?.Cancel();
        _sweepAnimationCancellation?.Dispose();
        _sweepAnimationCancellation = null;
    }

    private static Animation CreateSweepAnimation(double fromSweepAngle, double toSweepAngle)
    {
        return new Animation
        {
            Duration = FullRingDuration * ((toSweepAngle - fromSweepAngle) / FullRingDegrees),
            Children =
            {
                new KeyFrame
                {
                    Cue = new Cue(0),
                    Setters = { new Setter(Arc.SweepAngleProperty, fromSweepAngle) }
                },
                new KeyFrame
                {
                    Cue = new Cue(1),
                    Setters = { new Setter(Arc.SweepAngleProperty, toSweepAngle) }
                }
            }
        };
    }

    private static double ToSweepAngle(double percentage)
    {
        return FullRingDegrees * percentage / 100;
    }

    private static bool IsRangeProperty(AvaloniaProperty property)
    {
        return property == ValueProperty || property == MinimumProperty || property == MaximumProperty;
    }
}
