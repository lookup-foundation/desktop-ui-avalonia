using System.Globalization;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using LookupFoundation.UI.Avalonia.Inspection;
using LookupFoundation.UI.Avalonia.Playground.Markup;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Media;

/// <summary>
///     Represents the view model of the material layers view page: the layers of the example, its code, and the layers of the tab with the states.
/// </summary>
[UsedImplicitly]
public sealed partial class MaterialLayersViewViewModel : ObservableObject
{
    /// <summary>
    ///     The largest number of layers in the example.
    /// </summary>
    /// <remarks>At the smallest width of the picture, each of these layers has at least the smallest visible width.</remarks>
    public const double MaximumLayerCount = 16;

    /// <summary>
    ///     The largest thickness of the first layer in the example.
    /// </summary>
    /// <remarks>With this thickness, the first layer is thicker than the other layers of the start picture together.</remarks>
    public const double MaximumThickness = 500;

    /// <summary>
    ///     The smallest width of the example in pixels.
    /// </summary>
    /// <remarks>At this width, each label has its space.</remarks>
    public const double MinimumWidth = 140;

    /// <summary>
    ///     The largest width of the example in pixels.
    /// </summary>
    /// <remarks>The narrowest window has space for a picture with this width.</remarks>
    public const double MaximumWidth = 440;

    /// <summary>
    ///     The layers that the example repeats: insulation, brick, a membrane without a color, and concrete.
    /// </summary>
    private static readonly MaterialLayer[] Materials =
    [
        new(100, Color.Parse("#FFE4B5")),
        new(120, Color.Parse("#B0503C")),
        new(1, null),
        new(200, Color.Parse("#C0C0C0"))
    ];

    /// <summary>
    ///     Gets four layers.
    /// </summary>
    public static IReadOnlyList<MaterialLayer> FourLayers { get; } = CreateLayers(count: 4);

    /// <summary>
    ///     Gets one layer.
    /// </summary>
    public static IReadOnlyList<MaterialLayer> OneLayer { get; } = [Materials[3]];

    /// <summary>
    ///     Gets the largest number of layers.
    /// </summary>
    public static IReadOnlyList<MaterialLayer> ManyLayers { get; } = CreateLayers((int)MaximumLayerCount);

    /// <summary>
    ///     Gets a thin layer beside a thick layer.
    /// </summary>
    public static IReadOnlyList<MaterialLayer> ThinAndThickLayers { get; } = [Materials[1] with { Thickness = 0.5 }, Materials[3] with { Thickness = 30_000 }];

    /// <summary>
    ///     Gets layers without a thickness.
    /// </summary>
    public static IReadOnlyList<MaterialLayer> LayersWithoutThickness { get; } = [.. Materials.Select(static layer => layer with { Thickness = 0 })];

    /// <summary>
    ///     Gets or sets the number of layers in the example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Layers), nameof(TotalText), nameof(Xaml), nameof(Code))]
    public partial int LayerCount { get; set; } = 4;

    /// <summary>
    ///     Gets or sets the thickness of the first layer in the example in millimeters.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Layers), nameof(TotalText), nameof(Xaml), nameof(Code))]
    public partial double Thickness { get; set; } = 100;

    /// <summary>
    ///     Gets or sets the width of the example in pixels.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    public partial double Width { get; set; } = MaximumWidth;

    /// <summary>
    ///     Gets the layers of the example.
    /// </summary>
    public IReadOnlyList<MaterialLayer> Layers => [Materials[0] with { Thickness = Thickness }, .. CreateLayers(LayerCount).Skip(1)];

    /// <summary>
    ///     Gets the text of the thickness of all layers in the example.
    /// </summary>
    public string TotalText => string.Create(CultureInfo.InvariantCulture, $"{Layers.Sum(static layer => layer.Thickness)} mm");

    /// <summary>
    ///     Gets the XAML of the example with the current options.
    /// </summary>
    public string Xaml => XamlSnippet.WriteElement("inspection:MaterialLayersView",
    [
        XamlSnippet.Attribute("Width", Width, double.NaN),
        XamlSnippet.Attribute("Height", PictureOptions.LowHeight, double.NaN),
        ("Layers", "{Binding Layers}"),
        ("StartText", "Outside"),
        ("EndText", "Inside"),
        ("TotalText", TotalText)
    ]);

    /// <summary>
    ///     Gets the C# that creates the layers of the example.
    /// </summary>
    public string Code => $"Layers =\n[\n{string.Join(",\n", Layers.Select(WriteLayer))}\n];";

    private static MaterialLayer[] CreateLayers(int count)
    {
        return [.. Enumerable.Range(start: 0, count).Select(static index => Materials[index % Materials.Length])];
    }

    private static string WriteLayer(MaterialLayer layer)
    {
        return string.Create(CultureInfo.InvariantCulture, $"    new MaterialLayer({layer.Thickness}, {(layer.Color is { } color ? $"Color.Parse(\"#{color.R:X2}{color.G:X2}{color.B:X2}\")" : "null")})");
    }
}
