namespace LookupFoundation.UI.Avalonia.Inspection;

/// <summary>
///     Represents a number with its unit.
/// </summary>
[PublicAPI]
public sealed record QuantityValue : FormattedValue
{
    /// <summary>
    ///     Gets or initializes the formatted number.
    /// </summary>
    public required string Number { get; init; }

    /// <summary>
    ///     Gets or initializes the unit of the number, or an empty string for a number without a unit.
    /// </summary>
    public required string Unit { get; init; }

    /// <inheritdoc />
    /// <example>The text of the number <c>5000</c> with the unit <c>mm</c> is <c>5000 mm</c>.</example>
    public override string Text => Unit.Length == 0 ? Number : $"{Number} {Unit}";
}
