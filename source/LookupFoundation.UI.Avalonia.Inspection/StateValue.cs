namespace LookupFoundation.UI.Avalonia.Inspection;

/// <summary>
///     Represents the state of a member without a value, for example <c>Not evaluated</c>.
/// </summary>
/// <param name="State">The name of the state.</param>
/// <param name="Reason">The explanation of the state in its tooltip, or <see langword="null" /> for no tooltip.</param>
[PublicAPI]
public sealed record StateValue(string State, string? Reason = null) : FormattedValue
{
    /// <inheritdoc />
    public override string Text => State;
}
