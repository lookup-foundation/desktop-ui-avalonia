using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using LookupFoundation.UI.Avalonia.Playground.Markup;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Media;

/// <summary>
///     Represents the view model of the image icon page: the options of each example and the XAML they produce.
/// </summary>
[UsedImplicitly]
public sealed partial class ImageIconViewModel : ObservableObject
{
    /// <summary>
    ///     The address of the picture both examples draw: the product icon in the resources of the playground, a square of 256 pixels.
    /// </summary>
    public const string IconPath = "/Assets/Images/ProductIcon.png";

    /// <summary>
    ///     The default width and height of an image icon.
    /// </summary>
    /// <remarks>The XAML omits the default size.</remarks>
    private const double DefaultSize = 20;

    /// <summary>
    ///     The label of the button of the button example.
    /// </summary>
    private const string ButtonLabel = "Open the product";

    /// <summary>
    ///     Gets the sizes the first example offers, in pixels: the design sizes of the icon set.
    /// </summary>
    public IReadOnlyList<double> Sizes { get; } = [16, DefaultSize, 24, 32, 48];

    /// <summary>
    ///     Gets or sets the width and the height of the image icon of the first example, in pixels.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IconXaml))]
    public partial double Size { get; set; } = 32;

    /// <summary>
    ///     Gets or sets a value indicating whether the button of the button example has the accent class.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ButtonXaml))]
    public partial bool IsButtonAccent { get; set; }

    /// <summary>
    ///     Gets the XAML of the first example with the current size.
    /// </summary>
    /// <remarks>The XAML omits the default size.</remarks>
    public string IconXaml
    {
        get
        {
            var size = Size.Equals(DefaultSize) ? null : Size.ToString(CultureInfo.InvariantCulture);

            return XamlSnippet.WriteElement("ui:ImageIcon", [("Width", size), ("Height", size), ("Source", IconPath)]);
        }
    }

    /// <summary>
    ///     Gets the XAML of the button example with the current class of the button.
    /// </summary>
    public string ButtonXaml
    {
        get
        {
            var icon = XamlSnippet.WriteElement("ui:ImageIcon", [("Source", IconPath)]);
            var label = XamlSnippet.WriteElement("TextBlock", [("Text", ButtonLabel)]);
            var panel = XamlSnippet.WriteElement("StackPanel", [("Orientation", "Horizontal"), ("Spacing", "8")], $"{icon}\n{label}");

            return XamlSnippet.WriteElement("Button", [("Classes", IsButtonAccent ? "accent" : null)], panel);
        }
    }
}
