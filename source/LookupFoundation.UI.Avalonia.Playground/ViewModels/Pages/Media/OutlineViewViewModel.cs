using System.Globalization;
using Avalonia;
using CommunityToolkit.Mvvm.ComponentModel;
using LookupFoundation.UI.Avalonia.Inspection;
using LookupFoundation.UI.Avalonia.Playground.Markup;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Media;

/// <summary>
///     Represents the view model of the outline view page: the contours of the example, its code, and the contours of the tab with the states.
/// </summary>
[UsedImplicitly]
public sealed partial class OutlineViewViewModel : ObservableObject
{
    /// <summary>
    ///     The smallest number of corners in the example.
    /// </summary>
    /// <remarks>These corners specify the scale and the center of the picture.</remarks>
    public const double MinimumCornerCount = 4;

    /// <summary>
    ///     The largest number of corners in the example.
    /// </summary>
    /// <remarks>In a picture with the largest width, most sides of a contour with this number of corners are too short for an arrow.</remarks>
    public const double MaximumCornerCount = 32;

    /// <summary>
    ///     The largest number of openings in the example.
    /// </summary>
    /// <remarks>A contour with four corners has space for this number of openings beside each other.</remarks>
    public const double MaximumOpeningCount = 3;

    /// <summary>
    ///     The largest width of the example in pixels.
    /// </summary>
    /// <remarks>In a wider picture, the height limits the scale.</remarks>
    public const double MaximumWidth = 330;

    /// <summary>
    ///     The distance from the center of a contour to its corners in millimeters.
    /// </summary>
    private const double Radius = 4_000;

    /// <summary>
    ///     The side of an opening in millimeters.
    /// </summary>
    private const double OpeningSize = 600;

    /// <summary>
    ///     The number of the points on an arc.
    /// </summary>
    private const int ArcPointCount = 17;

    /// <summary>
    ///     Gets a contour with two openings that have opposite directions.
    /// </summary>
    public static IReadOnlyList<OutlineLoop> Openings { get; } = [CreateRectangle(0, 0, 8000, 6000), CreateRectangle(1000, 1000, 2000, 4000), Reverse(CreateRectangle(5000, 1000, 2000, 4000))];

    /// <summary>
    ///     Gets a contour with an arc.
    /// </summary>
    public static IReadOnlyList<OutlineLoop> Arch { get; } = [CreateArch()];

    /// <summary>
    ///     Gets a contour whose sides are too short for an arrow.
    /// </summary>
    public static IReadOnlyList<OutlineLoop> ShortSides { get; } = [CreatePolygon((int)MaximumCornerCount)];

    /// <summary>
    ///     Gets two contours beside each other.
    /// </summary>
    public static IReadOnlyList<OutlineLoop> SeparateContours { get; } = [CreateRectangle(0, 0, 3000, 6000), CreateRectangle(5000, 0, 3000, 6000)];

    /// <summary>
    ///     Gets or sets the number of corners in the example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Loops), nameof(Code))]
    public partial int CornerCount { get; set; } = 8;

    /// <summary>
    ///     Gets or sets the number of openings in the example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Loops), nameof(Code))]
    public partial int OpeningCount { get; set; } = 1;

    /// <summary>
    ///     Gets or sets the width of the example in pixels.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    public partial double Width { get; set; } = MaximumWidth;

    /// <summary>
    ///     Gets the contours of the example: the border and its openings.
    /// </summary>
    public IReadOnlyList<OutlineLoop> Loops => [CreatePolygon(CornerCount), .. Enumerable.Range(start: 0, OpeningCount).Select(CreateOpening)];

    /// <summary>
    ///     Gets the XAML of the example with the current options.
    /// </summary>
    public string Xaml => XamlSnippet.WriteElement("inspection:OutlineView",
    [
        XamlSnippet.Attribute("Width", Width, double.NaN),
        XamlSnippet.Attribute("Height", PictureOptions.ShapeHeight, double.NaN),
        ("Loops", "{Binding Loops}")
    ]);

    /// <summary>
    ///     Gets the C# that creates the contours of the example.
    /// </summary>
    public string Code => $"Loops =\n[\n{string.Join(",\n", Loops.Select(WriteLoop))}\n];";

    private static OutlineLoop CreatePolygon(int cornerCount)
    {
        return Connect([.. Enumerable.Range(start: 0, cornerCount).Select(GetCornerAngle).Order().Select(CreateCorner)]);
    }

    // A new corner is in the middle between two other corners, and the other corners have constant places
    private static double GetCornerAngle(int index)
    {
        var angle = Math.PI / 4;

        for (var distance = Math.PI; index > 0; distance /= 2)
        {
            angle += index % 2 * distance;
            index /= 2;
        }

        return angle;
    }

    // The first opening is in the center of the border, and the others are beside it
    private static OutlineLoop CreateOpening(int index)
    {
        var center = index switch
        {
            0 => 0,
            1 => -2 * OpeningSize,
            _ => 2 * OpeningSize
        };

        return CreateRectangle(center - OpeningSize / 2, -OpeningSize / 2, OpeningSize, OpeningSize);
    }

    private static OutlineLoop CreateRectangle(double left, double bottom, double width, double height)
    {
        return Connect([new Vector3D(left, bottom, 0), new Vector3D(left + width, bottom, 0), new Vector3D(left + width, bottom + height, 0), new Vector3D(left, bottom + height, 0)]);
    }

    private static OutlineLoop CreateArch()
    {
        var arc = Enumerable.Range(start: 0, ArcPointCount).Select(static index => CreateCorner(index * Math.PI / (ArcPointCount - 1))).ToArray();
        var left = new Vector3D(-Radius, -Radius, 0);
        var right = new Vector3D(Radius, -Radius, 0);

        return new OutlineLoop([arc, [arc[^1], left], [left, right], [right, arc[0]]]);
    }

    private static Vector3D CreateCorner(double angle)
    {
        // The addition of zero turns a negative zero into zero
        return new Vector3D(Math.Round(Radius * Math.Cos(angle)) + 0, Math.Round(Radius * Math.Sin(angle)) + 0, 0);
    }

    private static OutlineLoop Connect(Vector3D[] corners)
    {
        return new OutlineLoop([.. corners.Select((corner, index) => new[] { corner, corners[(index + 1) % corners.Length] })]);
    }

    private static OutlineLoop Reverse(OutlineLoop loop)
    {
        return new OutlineLoop([.. loop.Segments.Reverse().Select(static segment => segment.Reverse().ToArray())]);
    }

    private static string WriteLoop(OutlineLoop loop)
    {
        return $"    new OutlineLoop(\n    [\n{string.Join(",\n", loop.Segments.Select(static segment => $"        [{string.Join(", ", segment.Select(WritePoint))}]"))}\n    ])";
    }

    private static string WritePoint(Vector3D point)
    {
        return string.Create(CultureInfo.InvariantCulture, $"new Vector3D({point.X}, {point.Y}, {point.Z})");
    }
}
