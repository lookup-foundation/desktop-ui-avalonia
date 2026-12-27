namespace LookupFoundation.UI.Avalonia.Inspection;

/// <summary>
///     Represents a missing value.
/// </summary>
/// <param name="Kind">The kind of the value that is missing.</param>
[PublicAPI]
public sealed record NullValue(NullValueKind Kind = NullValueKind.Object) : FormattedValue
{
    /// <inheritdoc />
    /// <remarks>The text is <c>null</c>.</remarks>
    public override string Text => "null";
}
