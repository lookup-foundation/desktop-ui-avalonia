using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Input.Platform;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Logging;
using Avalonia.VisualTree;

namespace LookupFoundation.UI.Avalonia.Controls;

/// <summary>
///     Represents a key with its value in a <see cref="KeyValueList" />.
/// </summary>
/// <remarks>
///     A person can select the text of the value and copy it.
///     A long key and a long value continue on the next line.
/// </remarks>
[TemplatePart(LayoutPartName, typeof(Grid))]
[TemplatePart(KeyTextPartName, typeof(TextBlock))]
[TemplatePart(ValueTextPartName, typeof(SelectableTextBlock))]
[PseudoClasses(LoadingPseudoClass, StackedPseudoClass)]
[PublicAPI]
public sealed partial class KeyValueItem : TemplatedControl
{
    /// <summary>
    ///     The name of the template part whose first column contains the key.
    /// </summary>
    private const string LayoutPartName = "PART_Layout";

    /// <summary>
    ///     The name of the template part that shows the key.
    /// </summary>
    private const string KeyTextPartName = "PART_KeyText";

    /// <summary>
    ///     The name of the template part that shows the value.
    /// </summary>
    private const string ValueTextPartName = "PART_ValueText";

    /// <summary>
    ///     The pseudo-class that an item takes while its value loads.
    /// </summary>
    private const string LoadingPseudoClass = ":loading";

    /// <summary>
    ///     The pseudo-class that an item takes when its value is below its key.
    /// </summary>
    private const string StackedPseudoClass = ":stacked";

    private Grid? _layout;
    private TextBlock? _keyText;
    private SelectableTextBlock? _valueText;

    /// <summary>
    ///     Gets or sets the name of the value.
    /// </summary>
    [GeneratedStyledProperty]
    public partial string? Key { get; set; }

    /// <summary>
    ///     Gets or sets the text of the value.
    /// </summary>
    [GeneratedStyledProperty]
    public partial string? Value { get; set; }

    /// <summary>
    ///     Gets or sets a value indicating whether the value is loading.
    /// </summary>
    /// <remarks>The item shows a <see cref="Skeleton" /> with the height of one line of text while the value loads.</remarks>
    [GeneratedStyledProperty]
    public partial bool IsLoading { get; set; }

    /// <summary>
    ///     Gets or sets the text that the clipboard receives when a person copies the complete value.
    /// </summary>
    /// <value>Defaults to <see langword="null" />: the clipboard receives <see cref="Value" />.</value>
    /// <remarks>
    ///     Set the property if <see cref="Value" /> is shorter than the original value, for example a rounded number.
    ///     A copy of a part of the value contains only the selected text.
    /// </remarks>
    [GeneratedStyledProperty]
    public partial string? ClipboardText { get; set; }

    /// <summary>
    ///     Gets the distance between the key and the value.
    /// </summary>
    internal double ColumnSpacing => _layout?.ColumnSpacing ?? 0;

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs eventArgs)
    {
        base.OnApplyTemplate(eventArgs);

        _valueText?.CopyingToClipboard -= OnValueCopyingToClipboard;
        _layout = eventArgs.NameScope.Find<Grid>(LayoutPartName);
        _keyText = eventArgs.NameScope.Find<TextBlock>(KeyTextPartName);
        _valueText = eventArgs.NameScope.Find<SelectableTextBlock>(ValueTextPartName);
        _valueText?.CopyingToClipboard += OnValueCopyingToClipboard;
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == KeyProperty)
        {
            // A shorter key doesn't change the size of the item, but the column can become narrower
            (this.GetVisualParent() as Layoutable)?.InvalidateMeasure();
        }
        else if (change.Property == IsLoadingProperty)
        {
            PseudoClasses.Set(LoadingPseudoClass, IsLoading);
        }
    }

    /// <summary>
    ///     Measures the key on one line.
    /// </summary>
    /// <returns>The width of the key.</returns>
    internal double MeasureKey()
    {
        ApplyStyling();
        ApplyTemplate();
        _keyText?.Measure(Size.Infinity);

        return _keyText?.DesiredSize.Width ?? 0;
    }

    /// <summary>
    ///     Changes the width of the key and the position of the value.
    /// </summary>
    /// <param name="keyWidth">The width of the longest key in the list.</param>
    /// <param name="isStacked"><see langword="true" /> to show the value below the key; otherwise, <see langword="false" />.</param>
    internal void UpdateKeyWidth(double keyWidth, bool isStacked)
    {
        PseudoClasses.Set(StackedPseudoClass, isStacked);

        if (_layout?.ColumnDefinitions is [var keyColumn, ..])
        {
            keyColumn.MinWidth = isStacked ? 0 : keyWidth;
        }
    }

    private async void OnValueCopyingToClipboard(object? sender, RoutedEventArgs eventArgs)
    {
        try
        {
            if (ClipboardText is not { } text || _valueText is not { } valueText || valueText.SelectedText != valueText.Text)
            {
                return;
            }

            eventArgs.Handled = true;

            if (TopLevel.GetTopLevel(this)?.Clipboard is { } clipboard)
            {
                await clipboard.SetTextAsync(text);
            }
        }
        catch (Exception exception)
        {
            Logger.TryGet(LogEventLevel.Error, LogArea.Control)?.Log(this, "The value could not be copied to the clipboard: {Exception}", exception);
        }
    }
}
