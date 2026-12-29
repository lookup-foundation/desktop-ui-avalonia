using System.Globalization;
using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Media;
using Avalonia.Media.Immutable;

namespace LookupFoundation.UI.Avalonia.Inspection;

/// <summary>
///     Represents a picture of a cross section through layers of materials.
/// </summary>
/// <remarks>The width of a layer is proportional to its thickness. A layer that is too thin for the scale of the picture has a visible width.</remarks>
[PublicAPI]
public sealed partial class MaterialLayersView : Control
{
    private const double HorizontalPadding = 20;
    private const double TopPadding = 12;
    private const double LabelPadding = 6;
    private const double LineOpacity = 0.4;

    /// <summary>
    ///     The largest error of the calculated width of a label.
    /// </summary>
    private const double LayoutTolerance = 0.01;

    /// <summary>
    ///     The width of a layer that is too thin for the scale of the picture.
    /// </summary>
    private const double MinLayerWidth = 6;

    static MaterialLayersView()
    {
        AffectsRender<MaterialLayersView>(
            LayersProperty,
            StartTextProperty,
            EndTextProperty,
            TotalTextProperty,
            LineBrushProperty,
            LabelBrushProperty,
            TextElement.FontFamilyProperty,
            TextElement.FontSizeProperty);
    }

    /// <summary>
    ///     Gets or sets the layers from the left side to the right side.
    /// </summary>
    /// <value>Defaults to <see langword="null" />: the control draws nothing.</value>
    [GeneratedStyledProperty]
    public partial IReadOnlyList<MaterialLayer>? Layers { get; set; }

    /// <summary>
    ///     Gets or sets the text below the first layer, for example the name of its side.
    /// </summary>
    [GeneratedStyledProperty]
    public partial string? StartText { get; set; }

    /// <summary>
    ///     Gets or sets the text below the last layer, for example the name of its side.
    /// </summary>
    [GeneratedStyledProperty]
    public partial string? EndText { get; set; }

    /// <summary>
    ///     Gets or sets the text of the thickness of all layers, for example the number with its unit.
    /// </summary>
    /// <value>Defaults to <see langword="null" />: the picture shows the sum of the thicknesses in the format of the current culture.</value>
    [GeneratedStyledProperty]
    public partial string? TotalText { get; set; }

    /// <summary>
    ///     Gets or sets the brush of the border of each layer.
    /// </summary>
    [GeneratedStyledProperty]
    public partial IBrush? LineBrush { get; set; }

    /// <summary>
    ///     Gets or sets the brush of the texts.
    /// </summary>
    [GeneratedStyledProperty]
    public partial IBrush? LabelBrush { get; set; }

    /// <inheritdoc />
    public override void Render(DrawingContext context)
    {
        if (Layers is not { Count: > 0 } layers)
        {
            return;
        }

        var labels = CreateLabels(layers, Bounds.Size);
        var area = GetArea(Bounds.Size).WithHeight(Math.Max(labels.Min(static label => label.Position.Y) - LabelPadding - TopPadding, 0));
        var totalThickness = GetTotalThickness(layers);
        var widths = layers.Select(layer => totalThickness > 0 ? Math.Max(layer.Thickness / totalThickness * area.Width, MinLayerWidth) : MinLayerWidth).ToArray();
        var scale = area.Width / widths.Sum();
        var left = area.X;

        foreach (var (layer, width) in layers.Zip(widths))
        {
            DrawLayer(context, layer, new Rect(left, area.Y, width * scale, area.Height));
            left += width * scale;
        }

        foreach (var label in labels)
        {
            context.DrawText(label.Text, label.Position);
        }
    }

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer()
    {
        return new PictureAutomationPeer(this, GetValueText, LayersProperty, StartTextProperty, TotalTextProperty, EndTextProperty);
    }

    /// <summary>
    ///     Creates the labels below the layers.
    /// </summary>
    /// <param name="layers">The layers.</param>
    /// <param name="size">The size of the picture.</param>
    /// <returns>The label of the first side, the total thickness, and the label of the last side.</returns>
    internal IReadOnlyList<PictureLabel> CreateLabels(IReadOnlyList<MaterialLayer> layers, Size size)
    {
        var area = GetArea(size);
        var labelHeight = PictureLabel.GetHeight(this);
        var top = size.Height - labelHeight - LabelPadding;
        var start = PictureLabel.CreateText(this, StartText ?? string.Empty, LabelBrush);
        var total = PictureLabel.CreateText(this, GetTotalText(layers), LabelBrush);
        var end = PictureLabel.CreateText(this, EndText ?? string.Empty, LabelBrush);

        // In a narrow picture, the outer labels use the space beside the layers
        var missingWidth = start.Width + total.Width + end.Width + 2 * PictureLabel.Spacing - area.Width;
        var labels = area.Inflate(new Thickness(Math.Clamp(missingWidth / 2, 0, HorizontalPadding - LabelPadding), 0));
        var totalLeft = labels.X + start.Width + PictureLabel.Spacing;
        var totalRight = labels.Right - end.Width - PictureLabel.Spacing;
        var outerTop = top;

        // A thickness that is longer than the space between the outer labels has its own line below them
        if (total.Width > totalRight - totalLeft + LayoutTolerance)
        {
            outerTop -= labelHeight;
            totalLeft = labels.X;
            totalRight = labels.Right;
            PictureLabel.Trim(total, labels.Width);
        }

        return
        [
            new PictureLabel(start, new Point(labels.X, outerTop)),
            new PictureLabel(total, new Point(Math.Max(Math.Min(area.Center.X - total.Width / 2, totalRight - total.Width), totalLeft), top)),
            new PictureLabel(end, new Point(labels.Right - end.Width, outerTop))
        ];
    }

    private string? GetValueText()
    {
        return Layers is { Count: > 0 } layers ? string.Join(", ", new[] { StartText, GetTotalText(layers), EndText }.Where(static text => !string.IsNullOrEmpty(text))) : null;
    }

    private string GetTotalText(IReadOnlyList<MaterialLayer> layers)
    {
        return TotalText ?? GetTotalThickness(layers).ToString(CultureInfo.CurrentCulture);
    }

    private static double GetTotalThickness(IReadOnlyList<MaterialLayer> layers)
    {
        return layers.Sum(static layer => layer.Thickness);
    }

    private Rect GetArea(Size size)
    {
        return new Rect(HorizontalPadding, TopPadding, Math.Max(size.Width - 2 * HorizontalPadding, 0), Math.Max(size.Height - 2 * TopPadding - PictureLabel.GetHeight(this), 0));
    }

    private void DrawLayer(DrawingContext context, MaterialLayer layer, Rect bounds)
    {
        if (layer.Color is { } color)
        {
            context.FillRectangle(new ImmutableSolidColorBrush(color), bounds);
        }

        using (context.PushOpacity(LineOpacity))
        {
            context.DrawRectangle(new Pen(LineBrush), bounds);
        }
    }
}
