using Avalonia.Automation;
using Avalonia.Automation.Peers;

namespace LookupFoundation.UI.Avalonia.Controls;

/// <summary>
///     Represents the automation peer that exposes a <see cref="KeyVisual" /> to UI automation as the name of its key.
/// </summary>
/// <remarks>
///     The name of a key with a symbol is the name in words, for example <c>Left arrow</c>.
///     A theme resource sets each of these names, for example <c>KeyVisualLeftArrowName</c>.
///     A name set through <see cref="AutomationProperties.NameProperty" /> takes precedence over the name of the key.
/// </remarks>
[PublicAPI]
public class KeyVisualAutomationPeer : ContentControlAutomationPeer
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="KeyVisualAutomationPeer" /> class.
    /// </summary>
    /// <param name="owner">The key the peer exposes.</param>
    public KeyVisualAutomationPeer(KeyVisual owner) : base(owner)
    {
    }

    /// <summary>
    ///     Gets the key the peer exposes.
    /// </summary>
    public new KeyVisual Owner => (KeyVisual)base.Owner;

    /// <inheritdoc />
    protected override AutomationControlType GetAutomationControlTypeCore()
    {
        return AutomationControlType.Text;
    }

    /// <inheritdoc />
    protected override string GetClassNameCore()
    {
        return nameof(KeyVisual);
    }

    /// <inheritdoc />
    protected override IReadOnlyList<AutomationPeer>? GetChildrenCore()
    {
        return null;
    }

    /// <inheritdoc />
    protected override bool IsContentElementCore()
    {
        return true;
    }

    /// <inheritdoc />
    protected override bool IsControlElementCore()
    {
        return true;
    }
}
