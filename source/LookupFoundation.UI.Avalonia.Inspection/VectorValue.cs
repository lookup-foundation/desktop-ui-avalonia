namespace LookupFoundation.UI.Avalonia.Inspection;

/// <summary>
///     Represents a point or a direction in space.
/// </summary>
/// <param name="X">The formatted coordinate on the X axis.</param>
/// <param name="Y">The formatted coordinate on the Y axis.</param>
/// <param name="Z">The formatted coordinate on the Z axis.</param>
[PublicAPI]
public sealed record VectorValue(string X, string Y, string Z) : FormattedValue
{
    /// <inheritdoc />
    /// <example>The text of the direction of the Z axis is <c>0, 0, 1</c>.</example>
    public override string Text => $"{X}, {Y}, {Z}";
}
