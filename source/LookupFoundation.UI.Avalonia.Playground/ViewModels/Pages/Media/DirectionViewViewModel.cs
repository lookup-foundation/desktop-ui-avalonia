using System.Globalization;
using Avalonia;
using CommunityToolkit.Mvvm.ComponentModel;
using LookupFoundation.UI.Avalonia.Playground.Markup;
using LookupFoundation.UI.Avalonia.Playground.SampleData;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Media;

/// <summary>
///     Represents the view model of the direction view page: the coordinates of the first example, the directions beside each other, and the XAML of each example.
/// </summary>
[UsedImplicitly]
public sealed partial class DirectionViewViewModel : ObservableObject
{
    /// <summary>
    ///     The largest coordinate of the direction in the first example.
    /// </summary>
    /// <remarks>A direction with the length 1 has no larger coordinate.</remarks>
    public const double MaximumCoordinate = 1;

    /// <summary>
    ///     The largest width of the first example in pixels.
    /// </summary>
    /// <remarks>In a wider picture, the height limits the length of the axes.</remarks>
    public const double MaximumWidth = 150;

    /// <summary>
    ///     Gets the directions beside each other: along an axis, below the plane, toward the viewer, away from the viewer, and the zero vector.
    /// </summary>
    public IReadOnlyList<DirectionPicture> Directions { get; } =
    [
        new("Along the X axis", new Vector3D(1, 0, 0)),
        new("Below the plane", new Vector3D(-0.6, 0, -0.8)),
        new("Toward you", new Vector3D(1, -1, 1)),
        new("Away from you", new Vector3D(-1, 1, -1)),
        new("Zero vector", new Vector3D(0, 0, 0))
    ];

    /// <summary>
    ///     Gets or sets the position of the X slider in the first example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Direction), nameof(Xaml))]
    public partial double X { get; set; }

    /// <summary>
    ///     Gets or sets the position of the Y slider in the first example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Direction), nameof(Xaml))]
    public partial double Y { get; set; } = 0.6;

    /// <summary>
    ///     Gets or sets the position of the Z slider in the first example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Direction), nameof(Xaml))]
    public partial double Z { get; set; } = 0.8;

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
    ///     Gets the direction of the first example with two decimals.
    /// </summary>
    public Vector3D Direction => new(RoundCoordinate(X), RoundCoordinate(Y), RoundCoordinate(Z));

    /// <summary>
    ///     Gets the XAML of the first example with the current options.
    /// </summary>
    public string Xaml => WriteView(Direction, RoundedWidth);

    /// <summary>
    ///     Gets the XAML of the directions beside each other.
    /// </summary>
    public string DirectionsXaml => string.Join(separator: '\n', Directions.Select(static picture => WriteView(picture.Direction)));

    private static double RoundCoordinate(double coordinate)
    {
        // The addition of zero turns a negative zero into zero
        return Math.Round(coordinate, digits: 2) + 0;
    }

    private static string WriteView(Vector3D direction, double width = double.NaN)
    {
        return XamlSnippet.WriteElement("inspection:DirectionView",
        [
            XamlSnippet.Attribute("Width", width, double.NaN),
            XamlSnippet.Attribute("Height", PictureOptions.LowHeight, double.NaN),
            ("Direction", string.Create(CultureInfo.InvariantCulture, $"{direction.X}, {direction.Y}, {direction.Z}"))
        ]);
    }
}
