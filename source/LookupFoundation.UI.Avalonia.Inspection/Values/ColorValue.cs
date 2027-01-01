using Avalonia.Media;
using LookupFoundation.UI.Avalonia.Controls;

namespace LookupFoundation.UI.Avalonia.Inspection;

/// <summary>
///     Represents a color.
/// </summary>
/// <param name="Color">The color.</param>
[PublicAPI]
public sealed record ColorValue(Color Color) : FormattedValue
{
    /// <inheritdoc />
    /// <example>The text of an opaque blue is <c>#0000FF</c>. The text of a translucent blue is <c>#800000FF</c>.</example>
    public override string Text => Color.ToHexString();
}
