using Avalonia;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace LookupFoundation.UI.Avalonia.Controls;

/// <summary>
///     Represents the automation peer that exposes an <see cref="EmptyState" /> to UI automation as a group named after its header and its description.
/// </summary>
/// <remarks>
///     The group is a live region with a polite announcement.
///     The peer announces the name after the state appears and after its header or its description changes, once for the changes made together.
///     A hidden state announces nothing.
///     A name set through <see cref="AutomationProperties.NameProperty" /> takes precedence over the header and the description.
/// </remarks>
[PublicAPI]
public class EmptyStateAutomationPeer : ControlAutomationPeer
{
    /// <summary>
    ///     The visuals that contain the empty state and hide it with their own visibility.
    /// </summary>
    private readonly List<Visual> _ancestors = [];

    private bool _isAnnouncementPending;

    /// <summary>
    ///     Initializes a new instance of the <see cref="EmptyStateAutomationPeer" /> class.
    /// </summary>
    /// <param name="owner">The empty state the peer exposes.</param>
    public EmptyStateAutomationPeer(EmptyState owner) : base(owner)
    {
        owner.PropertyChanged += OnOwnerPropertyChanged;
        owner.AttachedToVisualTree += OnOwnerAttachedToVisualTree;
        owner.DetachedFromVisualTree += OnOwnerDetachedFromVisualTree;

        if (owner.IsAttachedToVisualTree())
        {
            ObserveAncestors(owner);
        }
    }

    /// <summary>
    ///     Gets the empty state the peer exposes.
    /// </summary>
    public new EmptyState Owner => (EmptyState)base.Owner;

    /// <inheritdoc />
    protected override AutomationControlType GetAutomationControlTypeCore()
    {
        return AutomationControlType.Group;
    }

    /// <inheritdoc />
    protected override string GetClassNameCore()
    {
        return nameof(EmptyState);
    }

    /// <inheritdoc />
    protected override string GetNameCore()
    {
        var name = AutomationProperties.GetName(Owner);
        if (!string.IsNullOrEmpty(name))
        {
            return name;
        }

        var parts = new[] { Owner.Header, Owner.Description };

        return string.Join(separator: ' ', parts.Where(part => !string.IsNullOrEmpty(part)));
    }

    /// <inheritdoc />
    protected override AutomationLiveSetting GetLiveSettingCore()
    {
        return AutomationLiveSetting.Polite;
    }

    private void OnOwnerPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs change)
    {
        if (change.Property == EmptyState.HeaderProperty || change.Property == EmptyState.DescriptionProperty || change.Property == Visual.IsVisibleProperty)
        {
            RequestAnnouncement();
        }
    }

    private void OnOwnerAttachedToVisualTree(object? sender, VisualTreeAttachmentEventArgs eventArgs)
    {
        ObserveAncestors(Owner);
        RequestAnnouncement();
    }

    private void OnOwnerDetachedFromVisualTree(object? sender, VisualTreeAttachmentEventArgs eventArgs)
    {
        foreach (var ancestor in _ancestors)
        {
            ancestor.PropertyChanged -= OnAncestorPropertyChanged;
        }

        _ancestors.Clear();
    }

    private void OnAncestorPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs change)
    {
        if (change.Property == Visual.IsVisibleProperty)
        {
            RequestAnnouncement();
        }
    }

    /// <summary>
    ///     Subscribes to the visibility of each visual that contains the empty state.
    /// </summary>
    /// <param name="owner">The empty state the peer exposes.</param>
    /// <remarks>Avalonia has no public event for a change of <see cref="Visual.IsEffectivelyVisible" />.</remarks>
    private void ObserveAncestors(EmptyState owner)
    {
        foreach (var ancestor in owner.GetVisualAncestors())
        {
            ancestor.PropertyChanged += OnAncestorPropertyChanged;
            _ancestors.Add(ancestor);
        }
    }

    private void RequestAnnouncement()
    {
        if (_isAnnouncementPending)
        {
            return;
        }

        // A page changes the text and the visibility one after another: an announcement in between reads a text that the page is about to replace or hide
        _isAnnouncementPending = true;
        Dispatcher.UIThread.Post(AnnounceName);
    }

    private void AnnounceName()
    {
        _isAnnouncementPending = false;

        // A live region announces its name when the name changes
        if (Owner.IsEffectivelyVisible && Owner.IsAttachedToVisualTree())
        {
            RaisePropertyChangedEvent(AutomationElementIdentifiers.NameProperty, oldValue: null, GetName());
        }
    }
}
