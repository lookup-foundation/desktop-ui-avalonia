using System.Globalization;
using Avalonia;
using CommunityToolkit.Mvvm.ComponentModel;
using LookupFoundation.UI.Avalonia.Playground.Markup;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Media;

/// <summary>
///     Represents the view model of the sheet view page: the viewports of the example, its code, and the viewports of the tab with the states.
/// </summary>
[UsedImplicitly]
public sealed partial class SheetViewViewModel : ObservableObject
{
    /// <summary>
    ///     The largest number of viewports in the example.
    /// </summary>
    /// <remarks>This number of viewports fills the sheet.</remarks>
    public const double MaximumViewportCount = 6;

    /// <summary>
    ///     The largest width of the example in pixels.
    /// </summary>
    /// <remarks>In a wider picture, the height limits the scale.</remarks>
    public const double MaximumWidth = 270;

    /// <summary>
    ///     The number of viewports beside each other in the example.
    /// </summary>
    private const int ColumnCount = 3;

    /// <summary>
    ///     The space around a viewport in millimeters.
    /// </summary>
    private const double Margin = 20;

    /// <summary>
    ///     The A1 paper size of ISO 216 in millimeters.
    /// </summary>
    private static readonly Size PaperSize = new(841, 594);

    /// <summary>
    ///     Gets the viewports of a landscape sheet.
    /// </summary>
    public static IReadOnlyList<Rect> LandscapeViewports { get; } = [.. Enumerable.Range(start: 0, count: 4).Select(CreateViewport)];

    /// <summary>
    ///     Gets the viewports of a portrait sheet.
    /// </summary>
    public static IReadOnlyList<Rect> PortraitViewports { get; } = [new(20, 20, 554, 300), new(20, 340, 554, 481)];

    /// <summary>
    ///     Gets the viewports of a long sheet.
    /// </summary>
    public static IReadOnlyList<Rect> LongSheetViewports { get; } = [new(20, 20, 1200, 257), new(1300, 100, 60, 60)];

    /// <summary>
    ///     Gets the viewports that cross the border of a sheet.
    /// </summary>
    public static IReadOnlyList<Rect> CrossingViewports { get; } = [new(-100, 200, 400, 200), new(500, 300, 441, 394)];

    /// <summary>
    ///     Gets or sets the number of viewports in the example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Viewports), nameof(Code))]
    public partial int ViewportCount { get; set; } = 4;

    /// <summary>
    ///     Gets or sets the width of the example in pixels.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    public partial double Width { get; set; } = MaximumWidth;

    /// <summary>
    ///     Gets the size of the sheet in the example in millimeters.
    /// </summary>
    public Size SheetSize { get; } = PaperSize;

    /// <summary>
    ///     Gets the places of the viewports in the example in millimeters.
    /// </summary>
    public IReadOnlyList<Rect> Viewports => [.. Enumerable.Range(start: 0, ViewportCount).Select(CreateViewport)];

    /// <summary>
    ///     Gets the XAML of the example with the current options.
    /// </summary>
    public string Xaml => XamlSnippet.WriteElement("inspection:SheetView",
    [
        XamlSnippet.Attribute("Width", Width, double.NaN),
        XamlSnippet.Attribute("Height", PictureOptions.ShapeHeight, double.NaN),
        ("SheetSize", "{Binding SheetSize}"),
        ("Viewports", "{Binding Viewports}")
    ]);

    /// <summary>
    ///     Gets the C# that creates the sheet of the example.
    /// </summary>
    public string Code => string.Create(CultureInfo.InvariantCulture, $"SheetSize = new Size({SheetSize.Width}, {SheetSize.Height});\nViewports =\n[\n{string.Join(",\n", Viewports.Select(WriteViewport))}\n];");

    private static Rect CreateViewport(int index)
    {
        const int rowCount = (int)MaximumViewportCount / ColumnCount;
        var (row, column) = Math.DivRem(index, ColumnCount);
        var width = Math.Floor((PaperSize.Width - Margin) / ColumnCount);
        var height = Math.Floor((PaperSize.Height - Margin) / rowCount);

        return new Rect(Margin + column * width, Margin + row * height, width - Margin, height - Margin);
    }

    private static string WriteViewport(Rect viewport)
    {
        return string.Create(CultureInfo.InvariantCulture, $"    new Rect({viewport.X}, {viewport.Y}, {viewport.Width}, {viewport.Height})");
    }
}
