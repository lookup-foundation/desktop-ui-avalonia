// Portions of this file derive from the Windows Community Toolkit (https://github.com/CommunityToolkit/Windows), copyright .NET Foundation and Contributors, licensed under the MIT license.
// See THIRD-PARTY-NOTICES.md in the repository root.

namespace LookupFoundation.UI.Avalonia.Controls;

/// <summary>
///     Determines where a <see cref="SettingsCard" /> places its content.
/// </summary>
[PublicAPI]
public enum SettingsCardContentAlignment
{
    /// <summary>
    ///     Places the content to the right of the header and the description, and below them when the card is narrower than <see cref="SettingsCard.WrapThreshold" /> or <see cref="SettingsCard.WrapNoIconThreshold" />.
    /// </summary>
    Right,

    /// <summary>
    ///     Places the content on the left and hides the header icon, the header, and the description.
    /// </summary>
    Left,

    /// <summary>
    ///     Places the content below the header and the description.
    /// </summary>
    Vertical
}
