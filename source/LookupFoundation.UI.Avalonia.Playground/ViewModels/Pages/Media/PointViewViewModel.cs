using System.Globalization;
using Avalonia;
using CommunityToolkit.Mvvm.ComponentModel;
using LookupFoundation.UI.Avalonia.Playground.Markup;
using LookupFoundation.UI.Avalonia.Playground.SampleData;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Media;

/// <summary>
///     Represents the view model of the point view page: the coordinates of the first example, the points beside each other, and the XAML of each example.
/// </summary>
[UsedImplicitly]
public sealed partial class PointViewViewModel : ObservableObject
{
    /// <summary>
    ///     The largest coordinate of the point in the first example.
    /// </summary>
    /// <remarks>Beside a coordinate of 30,000, a coordinate of 100 is too short for the scale of the picture.</remarks>
    public const double MaximumCoordinate = 30_000;

    /// <summary>
    ///     The smallest width of the first example in pixels.
    /// </summary>
    /// <remarks>At this width, each label has its space.</remarks>
    public const double MinimumWidth = 140;

    /// <summary>
    ///     The largest width of the first example in pixels.
    /// </summary>
    /// <remarks>At this width, the longest label has its space, and the origin is in the center for each point.</remarks>
    public const double MaximumWidth = 300;

    /// <summary>
    ///     Gets the points beside each other: negative coordinates, a short coordinate beside a long one, a point in a plane, and the origin.
    /// </summary>
    public IReadOnlyList<PointPicture> Points { get; } =
    [
        new("Negative coordinates", new Vector3D(-12450, -7200, -3600)),
        new("Short beside long", new Vector3D(100, 30000, 100)),
        new("On the ground", new Vector3D(12450, -7200, 0)),
        new("Origin", new Vector3D(0, 0, 0))
    ];

    /// <summary>
    ///     Gets or sets the position of the X slider in the first example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Point), nameof(XText), nameof(Xaml))]
    public partial double X { get; set; } = 12_500;

    /// <summary>
    ///     Gets or sets the position of the Y slider in the first example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Point), nameof(YText), nameof(Xaml))]
    public partial double Y { get; set; } = 7_200;

    /// <summary>
    ///     Gets or sets the position of the Z slider in the first example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Point), nameof(ZText), nameof(Xaml))]
    public partial double Z { get; set; } = 3_600;

    /// <summary>
    ///     Gets or sets a value indicating whether the first example has the texts of its coordinates.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(XText), nameof(YText), nameof(ZText), nameof(Xaml))]
    public partial bool HasTexts { get; set; } = true;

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
    ///     Gets the point of the first example in whole millimeters.
    /// </summary>
    public Vector3D Point => new(RoundCoordinate(X), RoundCoordinate(Y), RoundCoordinate(Z));

    /// <summary>
    ///     Gets the text of the X coordinate in the first example.
    /// </summary>
    public string? XText => FormatCoordinate(Point.X);

    /// <summary>
    ///     Gets the text of the Y coordinate in the first example.
    /// </summary>
    public string? YText => FormatCoordinate(Point.Y);

    /// <summary>
    ///     Gets the text of the Z coordinate in the first example.
    /// </summary>
    public string? ZText => FormatCoordinate(Point.Z);

    /// <summary>
    ///     Gets the XAML of the first example with the current options.
    /// </summary>
    public string Xaml => WriteView(Point, RoundedWidth, XText, YText, ZText);

    /// <summary>
    ///     Gets the XAML of the points beside each other.
    /// </summary>
    public string PointsXaml => string.Join(separator: '\n', Points.Select(static picture => WriteView(picture.Point)));

    private string? FormatCoordinate(double coordinate)
    {
        return HasTexts ? string.Create(CultureInfo.InvariantCulture, $"{coordinate} mm") : null;
    }

    private static double RoundCoordinate(double coordinate)
    {
        // The addition of zero turns a negative zero into zero
        return Math.Round(coordinate) + 0;
    }

    private static string WriteView(Vector3D point, double width = double.NaN, string? xText = null, string? yText = null, string? zText = null)
    {
        return XamlSnippet.WriteElement("inspection:PointView",
        [
            XamlSnippet.Attribute("Width", width, double.NaN),
            XamlSnippet.Attribute("Height", PictureOptions.LowHeight, double.NaN),
            ("Point", string.Create(CultureInfo.InvariantCulture, $"{point.X}, {point.Y}, {point.Z}")),
            ("XText", xText),
            ("YText", yText),
            ("ZText", zText)
        ]);
    }
}
