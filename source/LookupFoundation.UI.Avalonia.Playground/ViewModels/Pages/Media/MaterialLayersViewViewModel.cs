using System.Globalization;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using LookupFoundation.UI.Avalonia.Inspection;
using LookupFoundation.UI.Avalonia.Playground.Markup;
using LookupFoundation.UI.Avalonia.Playground.SampleData;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Media;

/// <summary>
///     Represents the view model of the material layers view page: the layers of the first example, the layers beside each other, and the code of the examples.
/// </summary>
[UsedImplicitly]
public sealed partial class MaterialLayersViewViewModel : ObservableObject
{
    /// <summary>
    ///     The largest number of layers in the first example.
    /// </summary>
    /// <remarks>At the smallest width of the picture, each of these layers has at least the smallest visible width.</remarks>
    public const double MaximumLayerCount = 16;

    /// <summary>
    ///     The largest thickness of the first layer in the first example.
    /// </summary>
    /// <remarks>With this thickness, the first layer is thicker than the other layers of the start picture together.</remarks>
    public const double MaximumThickness = 500;

    /// <summary>
    ///     The smallest width of the first example in pixels.
    /// </summary>
    /// <remarks>At this width, each label has its space.</remarks>
    public const double MinimumWidth = 140;

    /// <summary>
    ///     The largest width of the first example in pixels.
    /// </summary>
    /// <remarks>The narrowest window has space for a picture with this width.</remarks>
    public const double MaximumWidth = 440;

    /// <summary>
    ///     The layers that the first example repeats: insulation, brick, a membrane without a color, and concrete.
    /// </summary>
    private static readonly MaterialLayer[] Materials =
    [
        new(100, Color.Parse("#FFE4B5")),
        new(120, Color.Parse("#B0503C")),
        new(1, null),
        new(200, Color.Parse("#C0C0C0"))
    ];

    /// <summary>
    ///     Gets the layers beside each other: one layer, many layers, a thin layer beside a thick one, and layers without a thickness.
    /// </summary>
    public IReadOnlyList<MaterialLayersPicture> Structures { get; } =
    [
        new("One layer", [Materials[3]]),
        new("Many layers", CreateLayers((int)MaximumLayerCount)),
        new("Thin beside thick", [Materials[1] with { Thickness = 0.5 }, Materials[3] with { Thickness = 30000 }]),
        new("Without a thickness", [.. Materials.Select(static layer => layer with { Thickness = 0 })])
    ];

    /// <summary>
    ///     Gets or sets the position of the layer slider in the first example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(RoundedLayerCount), nameof(Layers), nameof(TotalText), nameof(Xaml), nameof(Code))]
    public partial double LayerCount { get; set; } = 4;

    /// <summary>
    ///     Gets the number of layers in the first example.
    /// </summary>
    public int RoundedLayerCount => (int)Math.Round(LayerCount);

    /// <summary>
    ///     Gets or sets the position of the thickness slider in the first example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(RoundedThickness), nameof(Layers), nameof(TotalText), nameof(Xaml), nameof(Code))]
    public partial double Thickness { get; set; } = 100;

    /// <summary>
    ///     Gets the thickness of the first layer in the first example in whole millimeters.
    /// </summary>
    public double RoundedThickness => Math.Round(Thickness);

    /// <summary>
    ///     Gets or sets the position of the width slider in the first example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(RoundedWidth), nameof(Xaml))]
    public partial double Width { get; set; } = MaximumWidth;

    /// <summary>
    ///     Gets the width of the first example in whole pixels.
    /// </summary>
    public double RoundedWidth => Math.Round(Width);

    /// <summary>
    ///     Gets the layers of the first example.
    /// </summary>
    public IReadOnlyList<MaterialLayer> Layers => [Materials[0] with { Thickness = RoundedThickness }, .. CreateLayers(RoundedLayerCount).Skip(1)];

    /// <summary>
    ///     Gets the text of the thickness of all layers in the first example.
    /// </summary>
    public string TotalText => string.Create(CultureInfo.InvariantCulture, $"{Layers.Sum(static layer => layer.Thickness)} mm");

    /// <summary>
    ///     Gets the XAML of the first example with the current options.
    /// </summary>
    public string Xaml => XamlSnippet.WriteElement("inspection:MaterialLayersView",
    [
        XamlSnippet.Attribute("Width", RoundedWidth, double.NaN),
        XamlSnippet.Attribute("Height", PictureOptions.LowHeight, double.NaN),
        ("Layers", "{Binding Layers}"),
        ("StartText", "Outside"),
        ("EndText", "Inside"),
        ("TotalText", TotalText)
    ]);

    /// <summary>
    ///     Gets the C# that creates the layers of the first example.
    /// </summary>
    public string Code => $"Layers =\n[\n{string.Join(",\n", Layers.Select(WriteLayer))}\n];";

    /// <summary>
    ///     Gets the XAML of the layers beside each other.
    /// </summary>
    public string StructuresXaml { get; } = XamlSnippet.WriteElement("inspection:MaterialLayersView", [XamlSnippet.Attribute("Height", PictureOptions.LowHeight, double.NaN), ("Layers", "{Binding Layers}")]);

    private static MaterialLayer[] CreateLayers(int count)
    {
        return [.. Enumerable.Range(start: 0, count).Select(static index => Materials[index % Materials.Length])];
    }

    private static string WriteLayer(MaterialLayer layer)
    {
        return string.Create(CultureInfo.InvariantCulture, $"    new MaterialLayer({layer.Thickness}, {(layer.Color is { } color ? $"Color.Parse(\"#{color.R:X2}{color.G:X2}{color.B:X2}\")" : "null")})");
    }
}
