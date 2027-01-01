using SkiaSharp;

namespace ProCharts.Skia;

/// <summary>
///     Draws a chart on a Skia canvas.
/// </summary>
public sealed partial class SkiaChartRenderer
{
    /// <summary>
    ///     The share of its slot that a column takes in the upstream renderer.
    /// </summary>
    private const float UpstreamItemRatio = 0.75f;

    /// <summary>
    ///     The largest share of the slot that the space between two columns takes.
    /// </summary>
    private const float MaximumSpacingRatio = 1f / 3;

    /// <summary>
    ///     The shortest column of a number other than zero.
    /// </summary>
    private const float MinimumItemLength = 2;

    /// <summary>
    ///     The typeface of the style that the thread renders or measures.
    /// </summary>
    [ThreadStatic]
    private static SKTypeface? _textTypeface;

    /// <summary>
    ///     Draws a column or a bar with a round data end.
    /// </summary>
    private static void DrawItem(SKCanvas canvas, SKRect rect, SKPaint paint, SkiaChartStyle style, int index, double length, bool isHorizontal)
    {
        if (length == 0)
        {
            return;
        }

        var bounds = GetItemBounds(rect, style, length > 0, isHorizontal);
        var seriesColor = paint.Color;
        if (index == style.ActiveItemIndex && seriesColor == style.ItemColor)
        {
            paint.Color = style.ActiveItemColor;
        }

        DrawItemShape(canvas, bounds, paint, style.ItemCornerRadius, length > 0, isHorizontal);
        paint.Color = seriesColor;
    }

    private static SKRect GetItemBounds(SKRect rect, SkiaChartStyle style, bool isPositive, bool isHorizontal)
    {
        var slot = (isHorizontal ? rect.Height : rect.Width) / UpstreamItemRatio;
        if (isHorizontal && style.BarThickness is { } thickness)
        {
            rect.Bottom = rect.MidY + slot / 2;
            rect.Top = rect.Bottom - thickness;
        }
        else if (style.ItemSpacing is { } spacing)
        {
            var growth = (slot * (1 - UpstreamItemRatio) - Math.Min(spacing, slot * MaximumSpacingRatio)) / 2;
            rect.Inflate(isHorizontal ? 0 : growth, isHorizontal ? growth : 0);
        }

        return (isHorizontal, isPositive) switch
        {
            (false, true) => rect with { Top = Math.Min(rect.Top, rect.Bottom - MinimumItemLength) },
            (false, false) => rect with { Bottom = Math.Max(rect.Bottom, rect.Top + MinimumItemLength) },
            (true, true) => rect with { Right = Math.Max(rect.Right, rect.Left + MinimumItemLength) },
            (true, false) => rect with { Left = Math.Min(rect.Left, rect.Right - MinimumItemLength) }
        };
    }

    private static void DrawItemShape(SKCanvas canvas, SKRect bounds, SKPaint paint, float cornerRadius, bool isPositive, bool isHorizontal)
    {
        var (thickness, length) = isHorizontal ? (bounds.Height, bounds.Width) : (bounds.Width, bounds.Height);
        var radius = Math.Min(cornerRadius, Math.Min(thickness / 2, length));
        if (radius <= 0)
        {
            canvas.DrawRect(bounds, paint);

            return;
        }

        var corner = new SKPoint(radius, radius);
        using var shape = new SKRoundRect();
        shape.SetRectRadii(bounds, (isHorizontal, isPositive) switch
        {
            (false, true) => [corner, corner, SKPoint.Empty, SKPoint.Empty],
            (false, false) => [SKPoint.Empty, SKPoint.Empty, corner, corner],
            (true, true) => [SKPoint.Empty, corner, corner, SKPoint.Empty],
            (true, false) => [corner, SKPoint.Empty, SKPoint.Empty, corner]
        });

        canvas.DrawRoundRect(shape, paint);
    }
}
