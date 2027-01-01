namespace LookupFoundation.UI.Avalonia.Inspection;

/// <summary>
///     Represents the exception that reading a value threw.
/// </summary>
[PublicAPI]
public sealed record ErrorValue : FormattedValue
{
    /// <summary>
    ///     Gets or initializes the name of the exception type.
    /// </summary>
    public required string Type { get; init; }

    /// <summary>
    ///     Gets or initializes the message of the exception.
    /// </summary>
    public required string Message { get; init; }

    /// <inheritdoc />
    public override string Text => $"{Type}: {Message}";
}
