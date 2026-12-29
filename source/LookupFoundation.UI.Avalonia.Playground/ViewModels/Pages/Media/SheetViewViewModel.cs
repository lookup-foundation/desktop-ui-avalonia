using System.Globalization;
using Avalonia;
using CommunityToolkit.Mvvm.ComponentModel;
using LookupFoundation.UI.Avalonia.Playground.Markup;
using LookupFoundation.UI.Avalonia.Playground.SampleData;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Media;

/// <summary>
///     Represents the view model of the sheet view page: the viewports of the first example, the sheets beside each other, and the code of the examples.
/// </summary>
[UsedImplicitly]
public sealed partial class SheetViewViewModel : ObservableObject
{
    /// <summary>
    ///     The largest number of viewports in the first example.
    /// </summary>
    /// <remarks>This number of viewports fills the sheet.</remarks>
    public const double MaximumViewportCount = 6;

    /// <summary>
    ///     The largest width of the first example in pixels.
    /// </summary>
    /// <remarks>In a wider picture, the height limits the scale.</remarks>
    public const double MaximumWidth = 270;

    /// <summary>
    ///     The number of viewports beside each other in the first example.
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
    ///     Gets the sheets beside each other: a portrait sheet, a sheet without viewports, a viewport over the border, and a long sheet.
    /// </summary>
    public IReadOnlyList<SheetPicture> Sheets { get; } =
    [
        new("Portrait", new Size(594, 841), [new Rect(20, 20, 554, 300), new Rect(20, 340, 554, 481)]),
        new("Without viewports", PaperSize, []),
        new("Over the border", PaperSize, [new Rect(-100, 200, 400, 200), new Rect(500, 300, 441, 394)]),
        new("Long sheet", new Size(2523, 297), [new Rect(20, 20, 1200, 257), new Rect(1300, 100, 60, 60)])
    ];

    /// <summary>
    ///     Gets or sets the position of the viewport slider in the first example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(RoundedViewportCount), nameof(Viewports), nameof(Code))]
    public partial double ViewportCount { get; set; } = 4;

    /// <summary>
    ///     Gets the number of viewports in the first example.
    /// </summary>
    public int RoundedViewportCount => (int)Math.Round(ViewportCount);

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
    ///     Gets the size of the sheet in the first example in millimeters.
    /// </summary>
    public Size SheetSize { get; } = PaperSize;

    /// <summary>
    ///     Gets the places of the viewports in the first example in millimeters.
    /// </summary>
    public IReadOnlyList<Rect> Viewports => [.. Enumerable.Range(start: 0, RoundedViewportCount).Select(CreateViewport)];

    /// <summary>
    ///     Gets the XAML of the first example with the current options.
    /// </summary>
    public string Xaml => XamlSnippet.WriteElement("inspection:SheetView",
    [
        XamlSnippet.Attribute("Width", RoundedWidth, double.NaN),
        XamlSnippet.Attribute("Height", PictureOptions.ShapeHeight, double.NaN),
        ("SheetSize", "{Binding SheetSize}"),
        ("Viewports", "{Binding Viewports}")
    ]);

    /// <summary>
    ///     Gets the C# that creates the sheet of the first example.
    /// </summary>
    public string Code => string.Create(CultureInfo.InvariantCulture, $"SheetSize = new Size({SheetSize.Width}, {SheetSize.Height});\nViewports =\n[\n{string.Join(",\n", Viewports.Select(WriteViewport))}\n];");

    /// <summary>
    ///     Gets the XAML of the sheets beside each other.
    /// </summary>
    public string SheetsXaml { get; } = XamlSnippet.WriteElement("inspection:SheetView",
    [
        XamlSnippet.Attribute("Height", PictureOptions.ShapeHeight, double.NaN),
        ("SheetSize", "{Binding SheetSize}"),
        ("Viewports", "{Binding Viewports}")
    ]);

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
