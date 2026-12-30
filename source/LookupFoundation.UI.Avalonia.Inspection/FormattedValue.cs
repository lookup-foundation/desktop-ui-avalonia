namespace LookupFoundation.UI.Avalonia.Inspection;

/// <summary>
///     Represents a value of an inspected object.
/// </summary>
/// <remarks>
///     A value is immutable.
///     Two values of one type with equal members are equal.
///     <see cref="ValueTemplates" /> selects the data template of a value by its type.
/// </remarks>
[PublicAPI]
public abstract record FormattedValue
{
    /// <summary>
    ///     Gets the text of the value for the clipboard and for a search.
    /// </summary>
    public abstract string Text { get; }

    /// <inheritdoc />
    public sealed override string ToString()
    {
        return Text;
    }
}
