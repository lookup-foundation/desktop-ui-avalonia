using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;

namespace LookupFoundation.UI.Avalonia.Inspection;

/// <summary>
///     Represents the dictionary with the template of each view of a value.
/// </summary>
internal sealed class ValueViews : ResourceDictionary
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
    ///     Initializes a new instance of the <see cref="ValueViews" /> class.
    /// </summary>
    public ValueViews()
    {
        AvaloniaXamlLoader.Load(this);
    }

    /// <summary>
    ///     Finds the key of the view that shows the specified value.
    /// </summary>
    /// <param name="value">The value to show.</param>
    /// <returns>The key of the view, or <see langword="null" /> for a type that an application derives.</returns>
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
            TextValue { HasMoreLines: true } => LinesKey,
            TextValue => TextKey,
            PathValue => PathKey,
            ColorValue => ColorKey,
            StateValue => StateKey,
            _ => null
        };
    }

    /// <summary>
    ///     Creates the view with the specified key.
    /// </summary>
    /// <param name="key">The key that <see cref="FindKey" /> returned.</param>
    /// <returns>The root control of the view. Its data context is the value.</returns>
    public Control CreateView(string key)
    {
        var template = (IDataTemplate)this[key]!;
        var view = template.Build(param: null)!;

        if (key is QuantityKey or VectorKey)
        {
            view.AddHandler(ToolTip.ToolTipOpeningEvent, OnToolTipOpening);
        }

        return view;
    }

    private static void OnToolTipOpening(object? sender, CancelRoutedEventArgs eventArgs)
    {
        // The tooltip of a complete number would repeat the visible text
        eventArgs.Cancel = !((TextBlock)sender!).TextLayout.TextLines.Any(static line => line.HasCollapsed);
    }
}
