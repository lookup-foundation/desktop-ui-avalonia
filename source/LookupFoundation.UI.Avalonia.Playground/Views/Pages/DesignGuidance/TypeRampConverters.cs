using Avalonia.Data.Converters;
using Avalonia.Media;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.DesignGuidance;

/// <summary>
///     Provides the converters that describe a step of the type ramp on the typography page.
/// </summary>
public static class TypeRampConverters
{
    /// <summary>
    ///     Converts a font weight to its name in the type ramp and its numeric weight, such as <c>Regular 400</c>.
    /// </summary>
    /// <remarks>
    ///     The type ramp calls the weight 400 Regular and the weight 600 SemiBold.
    ///     Avalonia names the same weights Normal and DemiBold.
    /// </remarks>
    public static readonly IValueConverter WeightName = new FuncValueConverter<FontWeight, string>(static weight =>
    {
        var name = weight switch
        {
            FontWeight.Normal => "Regular",
            FontWeight.SemiBold => "SemiBold",
            _ => weight.ToString()
        };

        return $"{name} {(int)weight}";
    });
}
