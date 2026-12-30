using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Media;

namespace LookupFoundation.UI.Avalonia.Inspection;

/// <summary>
///     Represents a text and its position in a picture.
/// </summary>
/// <param name="Text">The text with its size.</param>
/// <param name="Position">The top left corner of the text.</param>
internal readonly record struct PictureLabel(FormattedText Text, Point Position)
{
    /// <summary>
    ///     The space between two labels. It is wider than the space between two words of a label.
    /// </summary>
    public const double Spacing = 8;

    /// <summary>
    ///     The height of a line in relation to the font size.
    /// </summary>
    /// <remarks>The caption of the type ramp has a font size of 12 and a line height of 16.</remarks>
    private const double LineHeight = 4d / 3;

    /// <summary>
    ///     Gets the rectangle of the text.
    /// </summary>
    public Rect Bounds => new(Position, new Size(Text.Width, Text.Height));

    /// <summary>
    ///     Creates a text in the font of a control.
    /// </summary>
    /// <param name="control">The control that draws the text.</param>
    /// <param name="text">The text.</param>
    /// <param name="brush">The brush of the text.</param>
    /// <returns>The text with its size.</returns>
    public static FormattedText CreateText(Control control, string text, IBrush? brush)
    {
        return new FormattedText(text, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface(TextElement.GetFontFamily(control)), TextElement.GetFontSize(control), brush);
    }

    /// <summary>
    ///     Gets the height of a line of text.
    /// </summary>
    /// <param name="control">The control that draws the text.</param>
    /// <returns>The height.</returns>
    public static double GetHeight(Control control)
    {
        return TextElement.GetFontSize(control) * LineHeight;
    }

    /// <summary>
    ///     Limits the width of a text to one line with an ellipsis at its end.
    /// </summary>
    /// <param name="text">The text.</param>
    /// <param name="maxWidth">The largest width.</param>
    public static void Trim(FormattedText text, double maxWidth)
    {
        text.MaxTextWidth = Math.Max(maxWidth, 1);
        text.MaxLineCount = 1;
        text.Trimming = TextTrimming.CharacterEllipsis;
    }
}
