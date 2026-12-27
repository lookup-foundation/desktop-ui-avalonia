using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Media.TextFormatting;
using Avalonia.VisualTree;

namespace LookupFoundation.UI.Avalonia.Tests;

/// <summary>
///     Calculates the position of the text that a control shows.
/// </summary>
internal static class TextBaseline
{
    /// <summary>
    ///     Gets the vertical position of the baseline of the first text of a control.
    /// </summary>
    /// <param name="control">The control that shows the text.</param>
    /// <param name="ancestor">The visual whose top edge is the origin of the position.</param>
    /// <returns>The distance from the top edge of the ancestor to the baseline.</returns>
    public static double Find(Control control, Visual ancestor)
    {
        var (text, layout, topPadding) = control.GetVisualDescendants()
            .Where(visual => visual.IsEffectivelyVisible)
            .Select(FindTextLayout)
            .First(candidate => candidate.Layout is not null);

        return text.TranslatePoint(new Point(x: 0, topPadding + layout!.TextLines[0].Baseline), ancestor)!.Value.Y;
    }

    private static (Visual Visual, TextLayout? Layout, double TopPadding) FindTextLayout(Visual visual)
    {
        return visual switch
        {
            TextPresenter { Text.Length: > 0 } presenter => (visual, presenter.TextLayout, 0),
            TextBlock { Text.Length: > 0 } textBlock when textBlock.FontFamily.ToString() == HeadlessApplication.TestFontFamilyName => (visual, textBlock.TextLayout, textBlock.Padding.Top),
            _ => (visual, null, 0)
        };
    }
}
