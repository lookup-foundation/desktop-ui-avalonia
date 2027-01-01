namespace LookupFoundation.UI.Avalonia.Inspection;

/// <summary>
///     Represents a point or a direction in space.
/// </summary>
[PublicAPI]
public sealed record VectorValue : FormattedValue
{
    /// <summary>
    ///     Gets or initializes the formatted coordinate on the X axis.
    /// </summary>
    public required string X { get; init; }

    /// <summary>
    ///     Gets or initializes the formatted coordinate on the Y axis.
    /// </summary>
    public required string Y { get; init; }

    /// <summary>
    ///     Gets or initializes the formatted coordinate on the Z axis.
    /// </summary>
    public required string Z { get; init; }

    /// <inheritdoc />
    /// <example>The text of the direction of the Z axis is <c>0, 0, 1</c>.</example>
    public override string Text => $"{X}, {Y}, {Z}";
}
