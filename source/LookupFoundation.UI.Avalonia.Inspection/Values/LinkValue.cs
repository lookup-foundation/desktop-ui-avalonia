using System.Windows.Input;

namespace LookupFoundation.UI.Avalonia.Inspection;

/// <summary>
///     Represents an object that opens on a click.
/// </summary>
[PublicAPI]
public sealed record LinkValue : FormattedValue
{
    /// <summary>
    ///     Gets or initializes the name of the object.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    ///     Gets or initializes the secondary text after the name, for example the type of the object, or <see langword="null" /> for no text.
    /// </summary>
    public string? Detail { get; init; }

    /// <summary>
    ///     Gets or initializes the command that opens the object.
    /// </summary>
    public required ICommand Command { get; init; }

    /// <inheritdoc />
    /// <remarks>The text is the name of the object.</remarks>
    public override string Text => Name;
}
