using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Interactivity;

namespace LookupFoundation.UI.Avalonia.Controls;

/// <summary>
///     Shows the complete text of a trimmed <see cref="TextBlock" /> in a tooltip.
/// </summary>
/// <remarks>
///     <para>
///         The tooltip opens only if <see cref="TextBlock.TextTrimming" /> replaces a part of the text with an ellipsis.
///         It shows <see cref="TextBlock.Text" />.
///     </para>
///     <para>
///         If an application sets <see cref="ToolTip.TipProperty" /> of the text block, the tooltip shows that value.
///         A text block with <see cref="TextBlock.Inlines" /> has a tooltip only with that value.
///     </para>
/// </remarks>
/// <example>
///     <code lang="xml">
///         &lt;TextBlock Text="{Binding Name}" TextTrimming="CharacterEllipsis" ui:TrimmedText.HasToolTip="True" /&gt;
///     </code>
/// </example>
[PublicAPI]
public static partial class TrimmedText
{
    static TrimmedText()
    {
        HasToolTipProperty.Changed.AddClassHandler<TextBlock, bool>(OnHasToolTipChanged);
    }

    /// <summary>
    ///     Gets a value indicating whether the specified text block has a tooltip while its text is trimmed.
    /// </summary>
    /// <param name="textBlock">The text block.</param>
    /// <returns><see langword="true" /> if the trimmed text has a tooltip; otherwise, <see langword="false" />.</returns>
    [GeneratedAttachedProperty]
    public static partial bool GetHasToolTip(TextBlock textBlock);

    /// <summary>
    ///     Gets the binding of the tooltip to the text, or <see langword="null" /> if the text block has no tooltip.
    /// </summary>
    [GeneratedAttachedProperty]
    private static partial IDisposable? GetTipBinding(TextBlock textBlock);

    private static void OnHasToolTipChanged(TextBlock textBlock, AvaloniaPropertyChangedEventArgs<bool> change)
    {
        if (change.NewValue.GetValueOrDefault())
        {
            // A value that the application sets has a higher priority than a style
            SetTipBinding(textBlock, textBlock.Bind(ToolTip.TipProperty, textBlock.GetObservable(TextBlock.TextProperty), BindingPriority.Style));
            textBlock.AddHandler(ToolTip.ToolTipOpeningEvent, OnToolTipOpening);
        }
        else
        {
            GetTipBinding(textBlock)?.Dispose();
            textBlock.ClearValue(TipBindingProperty);
            textBlock.RemoveHandler(ToolTip.ToolTipOpeningEvent, OnToolTipOpening);
        }
    }

    private static void OnToolTipOpening(object? sender, CancelRoutedEventArgs eventArgs)
    {
        if (sender is TextBlock textBlock && !textBlock.TextLayout.TextLines.Any(static line => line.HasCollapsed))
        {
            eventArgs.Cancel = true;
        }
    }
}
