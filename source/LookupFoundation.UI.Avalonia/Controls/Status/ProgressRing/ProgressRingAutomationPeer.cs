using Avalonia;
using Avalonia.Automation;
using Avalonia.Automation.Provider;
using Avalonia.Controls;
using Avalonia.Controls.Automation.Peers;

namespace LookupFoundation.UI.Avalonia.Controls;

/// <summary>
///     Represents the automation peer that exposes a <see cref="ProgressRing" /> to UI automation as a read-only progress bar.
/// </summary>
/// <remarks>
///     A determinate ring reports its range and value through <see cref="IRangeValueProvider" />.
///     An indeterminate ring reports no range value.
///     Its name starts with the busy status of the theme resource <c>ProgressRingIndeterminateStatus</c>.
///     An inactive ring is neither a control nor a content element.
/// </remarks>
[PublicAPI]
public class ProgressRingAutomationPeer : ProgressBarAutomationPeer
{
    /// <summary>
    ///     The key of the resource whose text starts the name of an indeterminate ring.
    /// </summary>
    private const string IndeterminateStatusResourceKey = "ProgressRingIndeterminateStatus";

    /// <summary>
    ///     Initializes a new instance of the <see cref="ProgressRingAutomationPeer" /> class.
    /// </summary>
    /// <param name="owner">The progress ring the peer exposes.</param>
    public ProgressRingAutomationPeer(ProgressRing owner) : base(owner)
    {
    }

    /// <summary>
    ///     Gets the progress ring the peer exposes.
    /// </summary>
    public new ProgressRing Owner => (ProgressRing)base.Owner;

    /// <inheritdoc />
    protected override string GetClassNameCore()
    {
        return nameof(ProgressRing);
    }

    /// <inheritdoc />
    protected override string? GetNameCore()
    {
        var name = base.GetNameCore();
        if (!Owner.IsActive || !Owner.IsIndeterminate)
        {
            return name;
        }

        if (!Owner.TryFindResource(IndeterminateStatusResourceKey, out var status) || status is not string statusText)
        {
            return name;
        }

        return string.IsNullOrEmpty(name) ? statusText : $"{statusText} {name}";
    }

    /// <inheritdoc />
    protected override bool IsContentElementCore()
    {
        return Owner.IsActive;
    }

    /// <inheritdoc />
    protected override bool IsControlElementCore()
    {
        return Owner.IsActive;
    }

    /// <inheritdoc />
    protected override object? GetProviderCore(Type providerType)
    {
        if (providerType == typeof(IRangeValueProvider) && Owner.IsIndeterminate)
        {
            return null;
        }

        return base.GetProviderCore(providerType);
    }

    /// <inheritdoc />
    protected override void OwnerPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs eventArgs)
    {
        base.OwnerPropertyChanged(sender, eventArgs);

        if (eventArgs.Property == ProgressRing.IsActiveProperty || eventArgs.Property == ProgressRing.IsIndeterminateProperty)
        {
            RaisePropertyChangedEvent(AutomationElementIdentifiers.NameProperty, oldValue: null, GetName());
        }
    }
}
