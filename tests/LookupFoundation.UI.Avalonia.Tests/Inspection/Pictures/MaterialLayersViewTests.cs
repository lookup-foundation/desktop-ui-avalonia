using Avalonia;
using Avalonia.Controls.Documents;
using Avalonia.Media;
using LookupFoundation.UI.Avalonia.Inspection;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Inspection;

[TestExecutor<HeadlessTestExecutor>]
internal sealed class MaterialLayersViewTests
{
    private const string ShortThickness = "124 mm";
    private const string LongThickness = "1234.56789012345 mm";
    private const double Tolerance = 0.1;

    private static readonly PixelSize NarrowSize = new(width: 180, height: 160);
    private static readonly PixelSize WideSize = new(width: 400, height: 160);

    [Test]
    [Arguments(ShortThickness)]
    [Arguments(LongThickness)]
    public async Task CreateLabels_NarrowPicture_HasSpaceBetweenLabels(string thickness)
    {
        // Act
        var places = CreateLabels(CreateView(thickness), NarrowSize.ToSize(1)).Select(static label => label.Bounds).ToArray();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(places).Count().IsEqualTo(3);
            await Assert.That(places[2].X - places[0].Right).IsGreaterThan(PictureLabel.Spacing - Tolerance);
            await Assert.That(places[1].Y > places[0].Y || places[1].X - places[0].Right > PictureLabel.Spacing - Tolerance && places[2].X - places[1].Right > PictureLabel.Spacing - Tolerance).IsTrue().Because("the thickness has its own line or the space between the other labels");
            await Assert.That(places[0].X).IsGreaterThan(0);
            await Assert.That(places[2].Right).IsLessThan(NarrowSize.Width);
        }
    }

    [Test]
    [Arguments(180, ShortThickness)]
    [Arguments(180, LongThickness)]
    [Arguments(136, ShortThickness)]
    public async Task CreateLabels_NarrowPicture_ShowsCompleteThickness(double width, string thickness)
    {
        // Arrange
        var view = CreateView(thickness);

        // Act
        var narrowWidth = CreateLabels(view, new Size(width, NarrowSize.Height))[1].Text.Width;
        var completeWidth = CreateLabels(view, WideSize.ToSize(1))[1].Text.Width;

        // Assert
        await Assert.That(narrowWidth).IsEqualTo(completeWidth).Within(Tolerance);
    }

    [Test]
    public async Task Render_Labels_DrawsThemAtTheirPlaces()
    {
        // Arrange
        var view = CreateView(ShortThickness);

        // Act
        var pixels = view.ReadPixels(NarrowSize);
        var labels = CreateLabels(view, NarrowSize.ToSize(1));

        // Assert
        var points = Enumerable.Range(0, pixels.Length).Where(index => pixels[index].A > 0).Select(static index => new Point(index % NarrowSize.Width + 0.5, index / NarrowSize.Width + 0.5)).ToArray();

        using (Assert.Multiple())
        {
            await Assert.That(labels).All(label => points.Any(label.Bounds.Contains));
            await Assert.That(points).All(point => labels.Any(label => label.Bounds.Inflate(PictureLabel.Spacing / 2).Contains(point)));
        }
    }

    [Test]
    [Arguments(1)]
    [Arguments(3)]
    [Arguments(8)]
    public async Task Render_Layers_HasColorOfEachLayer(int count)
    {
        // Arrange
        var layers = Enumerable.Range(1, count).Select(static number => new MaterialLayer(number == 1 ? 0.1 : 100, Color.FromRgb((byte)(number * 30), 0, 0))).ToArray();
        var view = new MaterialLayersView { Layers = layers };

        // Act
        var colors = view.ReadPixels(WideSize).Where(static pixel => pixel.A == byte.MaxValue).Distinct();

        // Assert
        await Assert.That(layers.Select(static layer => layer.Color.GetValueOrDefault())).All(color => colors.Contains(color));
    }

    [Test]
    public async Task CreateLabels_NoTotalText_ShowsSumOfThicknesses()
    {
        // Arrange
        MaterialLayer[] layers = [new(Thickness: 12, Colors.Gainsboro), new(Thickness: 88, Color: null)];
        var view = new MaterialLayersView { Layers = layers, LabelBrush = Brushes.Red };
        var expectedView = new MaterialLayersView { Layers = layers, LabelBrush = Brushes.Red, TotalText = "100" };

        // Act
        var pixels = view.ReadPixels(WideSize);

        // Assert
        await Assert.That(pixels.SequenceEqual(expectedView.ReadPixels(WideSize))).IsTrue();
    }

    private static IReadOnlyList<PictureLabel> CreateLabels(MaterialLayersView view, Size size)
    {
        return view.CreateLabels(view.Layers!, size);
    }

    // Without a color of the layer and a brush for its border, only the labels are visible
    private static MaterialLayersView CreateView(string thickness)
    {
        return new MaterialLayersView
        {
            Layers = [new MaterialLayer(Thickness: 124, Color: null)],
            StartText = "Exterior",
            EndText = "Interior",
            TotalText = thickness,
            LabelBrush = Brushes.Red,
            [TextElement.FontFamilyProperty] = new FontFamily(HeadlessApplication.TestFontFamilyName)
        };
    }
}
