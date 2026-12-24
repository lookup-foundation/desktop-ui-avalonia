using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using LookupFoundation.UI.Avalonia.Playground.Markup;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Media;

/// <summary>
///     Represents the view model of the path icon page: the options of each example and the XAML they produce.
/// </summary>
[UsedImplicitly]
public sealed partial class PathIconViewModel : ObservableObject
{
    /// <summary>
    ///     Gets the path data of the hexagon mark of the first example, drawn on a grid of 24 by 24.
    /// </summary>
    public const string MarkData = "M12,2 L21,7 L21,17 L12,22 L3,17 L3,7 Z M12,6.5 L7.5,9.1 L7.5,14.9 L12,17.5 L16.5,14.9 L16.5,9.1 Z";

    /// <summary>
    ///     The resources of the resource example: the geometry of the leaf mark.
    /// </summary>
    private const string LeafMarkResources = """
                                             <UserControl.Resources>
                                                 <StreamGeometry x:Key="LeafMark">
                                                     M20,4 C11,4 4,8 4,16 C4,18 5,20 6,20 C8,12 12,9 17,7 C12,10 9,14 8,20 C16,20 20,13 20,4 Z
                                                 </StreamGeometry>
                                             </UserControl.Resources>
                                             """;

    /// <summary>
    ///     Gets the sizes the first example offers, in pixels: the design sizes of the icon set.
    /// </summary>
    public IReadOnlyList<int> Sizes { get; } = [16, 20, 24, 32, 48];

    /// <summary>
    ///     Gets or sets the width and the height of the path icon of the first example, in pixels.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(MarkXaml))]
    public partial int Size { get; set; } = 24;

    /// <summary>
    ///     Gets or sets a value indicating whether the button of the resource example has the accent class.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ResourceXaml))]
    public partial bool IsResourceAccent { get; set; }

    /// <summary>
    ///     Gets the XAML of the first example with the current size.
    /// </summary>
    public string MarkXaml => XamlSnippet.WriteElement("PathIcon",
    [
        ("Width", Size.ToString(CultureInfo.InvariantCulture)),
        ("Height", Size.ToString(CultureInfo.InvariantCulture)),
        ("Data", MarkData)
    ]);

    /// <summary>
    ///     Gets the XAML of the resource example with the current class of the button: the resource and the button that draws it.
    /// </summary>
    public string ResourceXaml
    {
        get
        {
            var icon = XamlSnippet.WriteElement("PathIcon", [("Data", "{StaticResource LeafMark}")]);
            var label = XamlSnippet.WriteElement("TextBlock", [("Text", "Garden")]);
            var panel = XamlSnippet.WriteElement("StackPanel", [("Orientation", "Horizontal"), ("Spacing", "8")], $"{icon}\n{label}");
            var button = XamlSnippet.WriteElement("Button", [("Classes", IsResourceAccent ? "accent" : null)], panel);

            return $"{LeafMarkResources}\n\n{button}";
        }
    }
}
