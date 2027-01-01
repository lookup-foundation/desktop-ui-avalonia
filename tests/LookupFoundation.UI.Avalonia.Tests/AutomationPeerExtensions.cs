using Avalonia.Automation.Peers;

namespace LookupFoundation.UI.Avalonia.Tests;

/// <summary>
///     Contains extension members for <see cref="AutomationPeer" />.
/// </summary>
internal static class AutomationPeerExtensions
{
    /// <summary>
    ///     Defines extensions for <see cref="AutomationPeer" />.
    /// </summary>
    /// <param name="peer">The peer.</param>
    extension(AutomationPeer peer)
    {
        /// <summary>
        ///     Gets the peers below this one at every level.
        /// </summary>
        /// <returns>The peers, each one before its children.</returns>
        public IEnumerable<AutomationPeer> GetDescendants()
        {
            return peer.GetChildren().SelectMany(child => child.GetDescendants().Prepend(child));
        }
    }
}
