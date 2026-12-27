namespace LookupFoundation.UI.Avalonia.Inspection;

/// <summary>
///     Represents the exception that reading a value threw.
/// </summary>
/// <param name="Type">The name of the exception type.</param>
/// <param name="Message">The message of the exception.</param>
[PublicAPI]
public sealed record ErrorValue(string Type, string Message) : FormattedValue
{
    /// <inheritdoc />
    public override string Text => $"{Type}: {Message}";
}
