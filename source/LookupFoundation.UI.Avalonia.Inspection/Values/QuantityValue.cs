namespace LookupFoundation.UI.Avalonia.Inspection;

/// <summary>
///     Represents a number with its unit.
/// </summary>
/// <param name="Number">The formatted number.</param>
/// <param name="Unit">The unit of the number, or an empty string for a number without a unit.</param>
[PublicAPI]
public sealed record QuantityValue(string Number, string Unit) : FormattedValue
{
    /// <inheritdoc />
    /// <example>The text of the number <c>5000</c> with the unit <c>mm</c> is <c>5000 mm</c>.</example>
    public override string Text => Unit.Length == 0 ? Number : $"{Number} {Unit}";
}
