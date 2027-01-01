namespace LookupFoundation.UI.Avalonia.Inspection;

/// <summary>
///     Represents a text.
/// </summary>
/// <param name="Text">The whole text.</param>
[PublicAPI]
public sealed record TextValue(string Text) : FormattedValue
{
    /// <summary>
    ///     The largest number of characters in <see cref="Preview" />.
    /// </summary>
    /// <remarks>
    ///     The debugger of the IntelliJ platform has the same limit, <c>XValueNode.MAX_VALUE_LENGTH</c>.
    ///     The layout of a line of 10,000 characters takes 9 milliseconds.
    /// </remarks>
    private const int PreviewLength = 1000;

    /// <inheritdoc />
    public override string Text { get; } = Text;

    /// <summary>
    ///     Gets the first line of the text.
    /// </summary>
    public string FirstLine => FirstLineLength == Text.Length ? Text : Text[..FirstLineLength];

    /// <summary>
    ///     Gets the number of lines after the first line.
    /// </summary>
    public int HiddenLineCount
    {
        get
        {
            var count = 0;
            foreach (var _ in Text.AsSpan().EnumerateLines())
            {
                count++;
            }

            return Math.Max(count - 1, val2: 0);
        }
    }

    /// <summary>
    ///     Gets the first line for a cell of a list.
    /// </summary>
    /// <remarks>A line of more than 1000 characters is cut and ends with an ellipsis.</remarks>
    internal string Preview => FirstLineLength <= PreviewLength ? FirstLine : $"{Text.AsSpan(start: 0, char.IsHighSurrogate(Text[PreviewLength - 1]) ? PreviewLength - 1 : PreviewLength)}…";

    /// <summary>
    ///     Gets a value indicating whether the text has lines after the first line.
    /// </summary>
    internal bool HasHiddenLines => FirstLineLength < Text.Length;

    private int FirstLineLength
    {
        get
        {
            var lines = Text.AsSpan().EnumerateLines();

            return lines.MoveNext() ? lines.Current.Length : 0;
        }
    }
}
