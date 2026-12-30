using System.Globalization;
using Avalonia;
using CommunityToolkit.Mvvm.ComponentModel;
using LookupFoundation.UI.Avalonia.Playground.Markup;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Media;

/// <summary>
///     Represents the view model of the point view page: the coordinates of the example, their texts, and the XAML.
/// </summary>
[UsedImplicitly]
public sealed partial class PointViewViewModel : ObservableObject
{
    /// <summary>
    ///     The largest coordinate of the point in the example.
    /// </summary>
    /// <remarks>Beside a coordinate of 30,000, a coordinate of 100 is too short for the scale of the picture.</remarks>
    public const double MaximumCoordinate = 30_000;

    /// <summary>
    ///     The smallest width of the example in pixels.
    /// </summary>
    /// <remarks>At this width, each label has its space.</remarks>
    public const double MinimumWidth = 140;

    /// <summary>
    ///     The largest width of the example in pixels.
    /// </summary>
    /// <remarks>At this width, the longest label has its space, and the origin is in the center for each point.</remarks>
    public const double MaximumWidth = 300;

    /// <summary>
    ///     Gets or sets the X coordinate of the point in the example in millimeters.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Point), nameof(XText), nameof(Xaml))]
    public partial double X { get; set; } = 12_500;

    /// <summary>
    ///     Gets or sets the Y coordinate of the point in the example in millimeters.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Point), nameof(YText), nameof(Xaml))]
    public partial double Y { get; set; } = 7_000;

    /// <summary>
    ///     Gets or sets the Z coordinate of the point in the example in millimeters.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Point), nameof(ZText), nameof(Xaml))]
    public partial double Z { get; set; } = 3_500;

    /// <summary>
    ///     Gets or sets a value indicating whether the example has the texts of its coordinates.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(XText), nameof(YText), nameof(ZText), nameof(Xaml))]
    public partial bool HasTexts { get; set; } = true;

    /// <summary>
    ///     Gets or sets the width of the example in pixels.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    public partial double Width { get; set; } = MaximumWidth;

    /// <summary>
    ///     Gets the point of the example in millimeters.
    /// </summary>
    public Vector3D Point => new(X, Y, Z);

    /// <summary>
    ///     Gets the text of the X coordinate in the example.
    /// </summary>
    public string? XText => FormatCoordinate(X);

    /// <summary>
    ///     Gets the text of the Y coordinate in the example.
    /// </summary>
    public string? YText => FormatCoordinate(Y);

    /// <summary>
    ///     Gets the text of the Z coordinate in the example.
    /// </summary>
    public string? ZText => FormatCoordinate(Z);

    /// <summary>
    ///     Gets the XAML of the example with the current options.
    /// </summary>
    public string Xaml => WriteView(Point, Width, XText, YText, ZText);

    private string? FormatCoordinate(double coordinate)
    {
        return HasTexts ? string.Create(CultureInfo.InvariantCulture, $"{coordinate} mm") : null;
    }

    private static string WriteView(Vector3D point, double width, string? xText, string? yText, string? zText)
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
