using System.Globalization;
using Avalonia;
using CommunityToolkit.Mvvm.ComponentModel;
using LookupFoundation.UI.Avalonia.Playground.Markup;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Media;

/// <summary>
///     Represents the view model of the direction view page: the coordinates of the example and its XAML.
/// </summary>
[UsedImplicitly]
public sealed partial class DirectionViewViewModel : ObservableObject
{
    /// <summary>
    ///     The largest coordinate of the direction in the example.
    /// </summary>
    /// <remarks>A direction with the length 1 has no larger coordinate.</remarks>
    public const double MaximumCoordinate = 1;

    /// <summary>
    ///     The largest width of the example in pixels.
    /// </summary>
    /// <remarks>In a wider picture, the height limits the length of the axes.</remarks>
    public const double MaximumWidth = 150;

    /// <summary>
    ///     Gets or sets the X coordinate of the direction in the example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Direction), nameof(Xaml))]
    public partial double X { get; set; }

    /// <summary>
    ///     Gets or sets the Y coordinate of the direction in the example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Direction), nameof(Xaml))]
    public partial double Y { get; set; } = 0.6;

    /// <summary>
    ///     Gets or sets the Z coordinate of the direction in the example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Direction), nameof(Xaml))]
    public partial double Z { get; set; } = 0.8;

    /// <summary>
    ///     Gets or sets the width of the example in pixels.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    public partial double Width { get; set; } = MaximumWidth;

    /// <summary>
    ///     Gets the direction of the example.
    /// </summary>
    public Vector3D Direction => new(X, Y, Z);

    /// <summary>
    ///     Gets the XAML of the example with the current options.
    /// </summary>
    public string Xaml => WriteView(Direction, Width);

    private static string WriteView(Vector3D direction, double width)
    {
        return XamlSnippet.WriteElement("inspection:DirectionView",
        [
            XamlSnippet.Attribute("Width", width, double.NaN),
            XamlSnippet.Attribute("Height", PictureOptions.LowHeight, double.NaN),
            ("Direction", string.Create(CultureInfo.InvariantCulture, $"{direction.X}, {direction.Y}, {direction.Z}"))
        ]);
    }
}
