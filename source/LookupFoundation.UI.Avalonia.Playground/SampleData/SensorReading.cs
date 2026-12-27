using LookupFoundation.UI.Avalonia.Inspection;

namespace LookupFoundation.UI.Avalonia.Playground.SampleData;

/// <summary>
///     Represents a row of a long list that creates its value on the first read.
/// </summary>
/// <param name="number">The number of the row, starting at 1.</param>
/// <param name="createValue">Creates the value of the row with the specified number.</param>
[PublicAPI]
public sealed class SensorReading(int number, Func<int, FormattedValue> createValue)
{
    /// <summary>
    ///     Gets the name of the row.
    /// </summary>
    public string Name => $"Reading {number:N0}";

    /// <summary>
    ///     Gets the value of the row.
    /// </summary>
    /// <remarks>The first read creates the value. Every further read returns the same value.</remarks>
    public FormattedValue Value => field ??= createValue(number);
}
