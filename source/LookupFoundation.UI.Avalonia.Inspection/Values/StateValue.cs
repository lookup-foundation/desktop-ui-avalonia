namespace LookupFoundation.UI.Avalonia.Inspection;

/// <summary>
///     Represents the state of a member without a value, for example <c>Not evaluated</c>.
/// </summary>
[PublicAPI]
public sealed record StateValue : FormattedValue
{
    /// <summary>
    ///     Gets or initializes the name of the state.
    /// </summary>
    public required string State { get; init; }

    /// <summary>
    ///     Gets or initializes the explanation of the state in its tooltip, or <see langword="null" /> for no tooltip.
    /// </summary>
    public string? Reason { get; init; }

    /// <inheritdoc />
    public override string Text => State;
}
