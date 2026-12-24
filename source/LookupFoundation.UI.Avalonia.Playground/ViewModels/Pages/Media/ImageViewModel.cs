using System.Globalization;
using Avalonia;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;
using LookupFoundation.UI.Avalonia.Playground.Markup;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Media;

/// <summary>
///     Represents the view model of the image page: the options of each example and the XAML they produce.
/// </summary>
[UsedImplicitly]
public sealed partial class ImageViewModel : ObservableObject
{
    /// <summary>
    ///     The address of the picture both examples show, a square photo of 256 pixels in the resources of the playground.
    /// </summary>
    public const string PicturePath = "/Assets/Images/Landscape.png";

    /// <summary>
    ///     The side of the frame of the frame example, in pixels.
    /// </summary>
    private const int FrameSize = 160;

    /// <summary>
    ///     Gets the stretch modes the first example offers.
    /// </summary>
    public IReadOnlyList<Stretch> Stretches { get; } = Enum.GetValues<Stretch>();

    /// <summary>
    ///     Gets the stretch directions the first example offers.
    /// </summary>
    public IReadOnlyList<StretchDirection> StretchDirections { get; } = Enum.GetValues<StretchDirection>();

    /// <summary>
    ///     Gets the blend modes the first example offers: the default mode and the modes that mix the picture with the background in a visible way.
    /// </summary>
    public IReadOnlyList<BitmapBlendingMode> BlendModes { get; } =
    [
        BitmapBlendingMode.Unspecified,
        BitmapBlendingMode.Multiply,
        BitmapBlendingMode.Screen,
        BitmapBlendingMode.Overlay,
        BitmapBlendingMode.Difference,
        BitmapBlendingMode.Luminosity
    ];

    /// <summary>
    ///     Gets the corner radii of the frame the frame example offers, in pixels, up to the radius of a circle.
    /// </summary>
    public IReadOnlyList<int> Radii { get; } = [0, 8, 24, FrameSize / 2];

    /// <summary>
    ///     Gets or sets how the first example scales the picture into its box.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ImageXaml))]
    public partial Stretch Stretch { get; set; } = Stretch.Uniform;

    /// <summary>
    ///     Gets or sets whether the first example may scale the picture up, down, or both.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ImageXaml))]
    public partial StretchDirection StretchDirection { get; set; } = StretchDirection.Both;

    /// <summary>
    ///     Gets or sets how the first example mixes the picture with the background behind it.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ImageXaml))]
    public partial BitmapBlendingMode BlendMode { get; set; } = BitmapBlendingMode.Unspecified;

    /// <summary>
    ///     Gets or sets the corner radius of the frame of the frame example, in pixels.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CornerRadius), nameof(FrameXaml))]
    public partial int Radius { get; set; } = 8;

    /// <summary>
    ///     Gets the corner radius of the frame of the frame example.
    /// </summary>
    public CornerRadius CornerRadius => new(Radius);

    /// <summary>
    ///     Gets the XAML of the first example with the current options.
    /// </summary>
    /// <remarks>The XAML omits the default stretch, stretch direction, and blend mode.</remarks>
    public string ImageXaml => XamlSnippet.WriteElement("Image",
    [
        ("Width", "320"),
        ("Height", "160"),
        ("Source", PicturePath),
        XamlSnippet.Attribute("Stretch", Stretch, Stretch.Uniform),
        XamlSnippet.Attribute("StretchDirection", StretchDirection, StretchDirection.Both),
        XamlSnippet.Attribute("BlendMode", BlendMode, BitmapBlendingMode.Unspecified)
    ]);

    /// <summary>
    ///     Gets the XAML of the frame example with the current corner radius.
    /// </summary>
    public string FrameXaml => XamlSnippet.WriteElement("Border",
        [
            ("Width", FrameSize.ToString(CultureInfo.InvariantCulture)),
            ("Height", FrameSize.ToString(CultureInfo.InvariantCulture)),
            ("CornerRadius", Radius.ToString(CultureInfo.InvariantCulture)),
            ("ClipToBounds", "True")
        ],
        XamlSnippet.WriteElement("Image", [("Source", PicturePath), ("Stretch", "UniformToFill")]));
}
