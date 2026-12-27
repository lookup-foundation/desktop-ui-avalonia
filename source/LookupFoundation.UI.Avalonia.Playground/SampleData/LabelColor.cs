using Avalonia.Media;

namespace LookupFoundation.UI.Avalonia.Playground.SampleData;

/// <summary>
///     Represents a label of a calendar with its color.
/// </summary>
[PublicAPI]
public sealed record LabelColor
{
    /// <summary>
    ///     Gets or initializes the name of the label.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    ///     Gets or initializes the color of the label.
    /// </summary>
    /// <value><see langword="null" /> for a label without a color.</value>
    public Color? Color { get; init; }
}
