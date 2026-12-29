using Avalonia.Media;

namespace LookupFoundation.UI.Avalonia.Inspection;

/// <summary>
///     Represents a layer of a <see cref="MaterialLayersView" />.
/// </summary>
/// <param name="Thickness">The thickness in the units of the application. Every layer of a picture has the same units.</param>
/// <param name="Color">The color of the material, or <see langword="null" /> for a layer without a fill.</param>
[PublicAPI]
public sealed record MaterialLayer(double Thickness, Color? Color);
