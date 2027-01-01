// Portions of this file derive from PowerToys (https://github.com/microsoft/PowerToys), copyright Microsoft Corporation, licensed under the MIT license.
// See THIRD-PARTY-NOTICES.md in the repository root.

using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Controls;

namespace LookupFoundation.UI.Avalonia.Controls;

/// <summary>
///     Represents a key of a shortcut, drawn as the key of a keyboard.
/// </summary>
/// <remarks>
///     <para>
///         The content is the name of one key, for example <c>Ctrl</c> or <c>F7</c>.
///         A shortcut with several keys has one <see cref="KeyVisual" /> for each key.
///     </para>
///     <para>
///         Every key is 28 pixels high.
///         A key with one character or with a symbol is a square.
///     </para>
/// </remarks>
[PublicAPI]
public partial class KeyVisual : ContentControl
{
    /// <summary>
    ///     Gets or sets a value indicating whether the key shows a symbol in place of its name.
    /// </summary>
    /// <value>Defaults to <see langword="false" />: the key shows its name.</value>
    /// <remarks>
    ///     <para>The names of the keys with a symbol are:</para>
    ///     <list type="bullet">
    ///         <item>
    ///             <description><c>Left</c>, <c>Right</c>, <c>Up</c>, and <c>Down</c>, or the same name with <c>Arrow</c>, for example <c>Left Arrow</c>.</description>
    ///         </item>
    ///         <item>
    ///             <description><c>Enter</c> or <c>Return</c>.</description>
    ///         </item>
    ///         <item>
    ///             <description><c>Backspace</c>, <c>Shift</c>, and <c>Win</c>.</description>
    ///         </item>
    ///     </list>
    ///     <para>A key with another name shows the name.</para>
    /// </remarks>
    [GeneratedStyledProperty]
    public partial bool RenderKeyAsGlyph { get; set; }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(KeyVisual);

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer()
    {
        return new KeyVisualAutomationPeer(this);
    }
}
