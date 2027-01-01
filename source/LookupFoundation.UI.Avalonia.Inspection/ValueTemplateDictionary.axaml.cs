using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Markup.Xaml;

namespace LookupFoundation.UI.Avalonia.Inspection;

/// <summary>
///     Represents the dictionary with the template of each view of a value.
/// </summary>
internal sealed class ValueTemplateDictionary : ResourceDictionary
{
    private const string QuantityKey = "Quantity";
    private const string VectorKey = "Vector";
    private const string NullKey = "Null";
    private const string NullObjectKey = "NullObject";
    private const string NullColorKey = "NullColor";
    private const string ErrorKey = "Error";
    private const string LinkKey = "Link";
    private const string TextKey = "Text";
    private const string EmptyTextKey = "EmptyText";
    private const string LinesKey = "Lines";
    private const string PathKey = "Path";
    private const string ColorKey = "Color";
    private const string StateKey = "State";

    /// <summary>
    ///     Initializes a new instance of the <see cref="ValueTemplateDictionary" /> class.
    /// </summary>
    public ValueTemplateDictionary()
    {
        AvaloniaXamlLoader.Load(this);
    }

    /// <summary>
    ///     Finds the key of the template that shows the specified value.
    /// </summary>
    /// <param name="value">The value to show.</param>
    /// <returns>The key of the template, or <see langword="null" /> for a type that an application derives.</returns>
    public static string? FindKey(FormattedValue value)
    {
        return value switch
        {
            QuantityValue => QuantityKey,
            VectorValue => VectorKey,
            NullValue { Kind: NullValueKind.Object } => NullObjectKey,
            NullValue { Kind: NullValueKind.Color } => NullColorKey,
            NullValue => NullKey,
            ErrorValue => ErrorKey,
            LinkValue => LinkKey,
            TextValue { Text.Length: 0 } => EmptyTextKey,
            TextValue { HasHiddenLines: true } => LinesKey,
            TextValue => TextKey,
            PathValue => PathKey,
            ColorValue => ColorKey,
            StateValue => StateKey,
            _ => null
        };
    }

    /// <summary>
    ///     Creates the view from the template with the specified key.
    /// </summary>
    /// <param name="key">The key that <see cref="FindKey" /> returned.</param>
    /// <returns>The root control of the view. Its data context is the value.</returns>
    public Control CreateView(string key)
    {
        var template = (IDataTemplate)this[key]!;

        return template.Build(param: null)!;
    }
}
