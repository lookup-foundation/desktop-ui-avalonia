using System.Windows.Input;

namespace LookupFoundation.UI.Avalonia.Inspection;

/// <summary>
///     Represents an object that opens on a click.
/// </summary>
/// <param name="Name">The name of the object.</param>
/// <param name="Detail">The secondary text after the name, for example the type of the object, or <see langword="null" /> for no text.</param>
/// <param name="Command">The command that opens the object.</param>
[PublicAPI]
public sealed record LinkValue(string Name, string? Detail, ICommand Command) : FormattedValue
{
    /// <inheritdoc />
    /// <remarks>The text is the name of the object.</remarks>
    public override string Text => Name;
}
