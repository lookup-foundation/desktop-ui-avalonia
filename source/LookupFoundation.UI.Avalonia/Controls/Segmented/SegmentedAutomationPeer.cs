// Portions of this file derive from the Windows Community Toolkit (https://github.com/CommunityToolkit/Windows), copyright .NET Foundation and Contributors, licensed under the MIT license.
// See THIRD-PARTY-NOTICES.md in the repository root.

using Avalonia.Automation.Peers;

namespace LookupFoundation.UI.Avalonia.Controls;

/// <summary>
///     Represents the automation peer that exposes a <see cref="Segmented" /> to UI automation as a list with one selected segment.
/// </summary>
/// <remarks>The peer reports the selected segment through the selection pattern.</remarks>
[PublicAPI]
public class SegmentedAutomationPeer : SelectingItemsControlAutomationPeer
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="SegmentedAutomationPeer" /> class.
    /// </summary>
    /// <param name="owner">The segmented control the peer exposes.</param>
    public SegmentedAutomationPeer(Segmented owner) : base(owner)
    {
    }

    /// <summary>
    ///     Gets the segmented control the peer exposes.
    /// </summary>
    public new Segmented Owner => (Segmented)base.Owner;

    /// <inheritdoc />
    protected override string GetClassNameCore()
    {
        return nameof(Segmented);
    }
}
