using System.Windows.Input;
using Avalonia;
using Avalonia.Controls.Primitives;
using AvaloniaButton = Avalonia.Controls.Button;

namespace LookupFoundation.UI.Avalonia.Navigation;

/// <summary>
///     Represents a labeled, command-bindable anchor used as a navigation entry.
/// </summary>
[PublicAPI]
public sealed partial class NavigationAnchor : TemplatedControl
{
    /// <summary>
    ///     Gets or sets the text displayed for this navigation entry.
    /// </summary>
    [GeneratedStyledProperty]
    public partial string? Label { get; set; }

    /// <summary>
    ///     Gets or sets the command to invoke when the item is pressed.
    /// </summary>
    [GeneratedStyledProperty(AddOwnerFrom = typeof(AvaloniaButton))]
    public partial ICommand? Command { get; set; }

    /// <summary>
    ///     Gets or sets the parameter to pass to the <see cref="Command" /> property.
    /// </summary>
    [GeneratedStyledProperty(AddOwnerFrom = typeof(AvaloniaButton))]
    public partial object? CommandParameter { get; set; }
}
