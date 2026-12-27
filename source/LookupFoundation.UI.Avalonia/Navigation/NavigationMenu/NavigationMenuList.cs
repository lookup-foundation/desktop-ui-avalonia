using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;

namespace LookupFoundation.UI.Avalonia.Navigation;

/// <summary>
///     Represents a list of a <see cref="NavigationMenu" /> in which no key changes the selection.
/// </summary>
/// <remarks>The arrow keys of a <see cref="ListBox" /> select an entry, and the menu opens the page of a selected entry.</remarks>
internal sealed class NavigationMenuList : ListBox
{
    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(ListBox);

    /// <inheritdoc />
    protected override bool ShouldTriggerSelection(Visual selectable, KeyEventArgs eventArgs)
    {
        return false;
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs eventArgs)
    {
    }
}
