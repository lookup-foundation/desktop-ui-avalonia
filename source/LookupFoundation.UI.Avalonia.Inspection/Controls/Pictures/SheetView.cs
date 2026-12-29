using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Media;

namespace LookupFoundation.UI.Avalonia.Inspection;

/// <summary>
///     Represents a picture of a sheet with the places of its viewports.
/// </summary>
[PublicAPI]
public sealed partial class SheetView : Control
{
    private const double Padding = 20;
    private const double FillOpacity = 0.5;
    private const double SheetOpacity = 0.4;

    static SheetView()
    {
        AffectsRender<SheetView>(SheetSizeProperty, ViewportsProperty, AccentBrushProperty, LineBrushProperty);
    }

    /// <summary>
    ///     Gets or sets the size of the sheet.
    /// </summary>
    /// <value>Defaults to a size of 0: the control draws nothing.</value>
    [GeneratedStyledProperty]
    public partial Size SheetSize { get; set; }

    /// <summary>
    ///     Gets or sets the places of the viewports in the units of <see cref="SheetSize" />.
    /// </summary>
    /// <remarks>
    ///     The origin is the bottom left corner of the sheet, and the vertical axis points up.
    ///     The position of a rectangle is the bottom left corner of its viewport.
    ///     The picture contains only the part of a viewport that is inside the sheet.
    /// </remarks>
    [GeneratedStyledProperty]
    public partial IReadOnlyList<Rect>? Viewports { get; set; }

    /// <summary>
    ///     Gets or sets the brush of the viewports.
    /// </summary>
    [GeneratedStyledProperty]
    public partial IBrush? AccentBrush { get; set; }

    /// <summary>
    ///     Gets or sets the brush of the border of the sheet.
    /// </summary>
    [GeneratedStyledProperty]
    public partial IBrush? LineBrush { get; set; }

    /// <inheritdoc />
    public override void Render(DrawingContext context)
    {
        if (SheetSize is not { Width: > 0, Height: > 0 } sheet)
        {
            return;
        }

        var area = new Rect(Padding, Padding, Math.Max(Bounds.Width - 2 * Padding, 0), Math.Max(Bounds.Height - 2 * Padding, 0));
        var scale = Math.Min(area.Width / sheet.Width, area.Height / sheet.Height);
        var frame = area.CenterRect(new Rect(0, 0, sheet.Width * scale, sheet.Height * scale));

        using (context.PushOpacity(SheetOpacity))
        {
            context.DrawRectangle(new Pen(LineBrush), frame);
        }

        using (context.PushClip(frame))
        {
            foreach (var viewport in Viewports ?? [])
            {
                var top = frame.Bottom - (viewport.Y + viewport.Height) * scale;
                DrawViewport(context, new Rect(frame.X + viewport.X * scale, top, viewport.Width * scale, viewport.Height * scale));
            }
        }
    }

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer()
    {
        return new PictureAutomationPeer(this);
    }

    private void DrawViewport(DrawingContext context, Rect bounds)
    {
        using (context.PushOpacity(FillOpacity))
        {
            context.DrawRectangle(AccentBrush, pen: null, bounds);
        }

        context.DrawRectangle(new Pen(AccentBrush), bounds);
    }
}
