using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Controls;

namespace LookupFoundation.UI.Avalonia.Controls;

/// <summary>
///     Represents the message that a page shows when it has no content, such as a search that matches nothing.
/// </summary>
/// <remarks>
///     <para>
///         The state centers an icon, a header, and a description.
///         The content is an optional action under the description, such as a button that opens a document.
///         A missing part takes no space.
///     </para>
///     <para>
///         The state doesn't take the focus.
///         A screen reader announces the header and the description when the state appears and when one of them changes.
///     </para>
/// </remarks>
[PublicAPI]
public partial class EmptyState : ContentControl
{
    /// <summary>
    ///     Gets or sets the icon over the header.
    /// </summary>
    /// <value>Defaults to <see langword="null" />: the state shows no icon.</value>
    /// <remarks>An icon without a set size is 32 by 32 pixels.</remarks>
    [GeneratedStyledProperty]
    public partial IconElement? Icon { get; set; }

    /// <summary>
    ///     Gets or sets the header that names the state.
    /// </summary>
    [GeneratedStyledProperty]
    public partial string? Header { get; set; }

    /// <summary>
    ///     Gets or sets the text under the header that names the next step.
    /// </summary>
    /// <value>Defaults to <see langword="null" />: the state shows no description.</value>
    [GeneratedStyledProperty]
    public partial string? Description { get; set; }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(EmptyState);

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == HeaderProperty || change.Property == DescriptionProperty || (change.Property == IsVisibleProperty && IsVisible))
        {
            (ControlAutomationPeer.FromElement(this) as EmptyStateAutomationPeer)?.AnnounceName();
        }
    }

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer()
    {
        return new EmptyStateAutomationPeer(this);
    }
}
