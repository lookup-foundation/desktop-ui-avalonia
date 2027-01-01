using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

namespace LookupFoundation.UI.Avalonia.Controls;

/// <summary>
///     Represents a decorator whose child moves down together with the visible area of a scroll viewer, for example the heading of a long section.
/// </summary>
/// <remarks>
///     <para>
///         The child is at the top of the decorator and has its desired height.
///         While the top of the decorator is above the visible area, the child is at the top of the visible area.
///         <see cref="Decorator.Padding" /> is the distance between them.
///     </para>
///     <para>
///         The child moves only inside the decorator: the heading of a section scrolls away together with the end of the section.
///         The decorator requires the height of the complete section.
///     </para>
///     <para>
///         The decorator sets <see cref="Visual.RenderTransform" /> of its child.
///     </para>
/// </remarks>
/// <example>
///     The following heading is visible beside its rows until the last row scrolls away:
///     <code lang="xml">
///         &lt;Grid ColumnDefinitions="120,*"&gt;
///             &lt;ui:StickyDecorator&gt;
///                 &lt;TextBlock Text="{Binding Name}" /&gt;
///             &lt;/ui:StickyDecorator&gt;
///             &lt;ItemsControl Grid.Column="1" ItemsSource="{Binding Rows}" /&gt;
///         &lt;/Grid&gt;
///     </code>
/// </example>
[PublicAPI]
public sealed class StickyDecorator : Decorator
{
    private readonly TranslateTransform _translation = new();

    /// <summary>
    ///     The distance from the top of the decorator to the top of the visible area, negative if the visible area starts above the decorator.
    /// </summary>
    private double _visibleTop;

    /// <summary>
    ///     Initializes a new instance of the <see cref="StickyDecorator" /> class.
    /// </summary>
    public StickyDecorator()
    {
        EffectiveViewportChanged += OnEffectiveViewportChanged;
    }

    /// <inheritdoc />
    protected override Size ArrangeOverride(Size finalSize)
    {
        if (Child is { } child)
        {
            var contentBounds = new Rect(finalSize).Deflate(Padding);

            child.Arrange(contentBounds.WithHeight(Math.Min(child.DesiredSize.Height, contentBounds.Height)));
            UpdateTranslation(child, contentBounds.Height);
        }

        return finalSize;
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == ChildProperty)
        {
            var (oldChild, newChild) = change.GetOldAndNewValue<Control?>();

            oldChild?.ClearValue(RenderTransformProperty);
            newChild?.RenderTransform = _translation;
        }
    }

    private void OnEffectiveViewportChanged(object? sender, EffectiveViewportChangedEventArgs eventArgs)
    {
        _visibleTop = eventArgs.EffectiveViewport.Top;

        if (Child is { } child)
        {
            UpdateTranslation(child, Bounds.Height - Padding.Top - Padding.Bottom);
        }
    }

    /// <summary>
    ///     Moves the child to the top of the visible area.
    /// </summary>
    /// <param name="child">The child.</param>
    /// <param name="height">The height of the decorator without the padding.</param>
    private void UpdateTranslation(Control child, double height)
    {
        _translation.Y = Math.Clamp(_visibleTop, min: 0, Math.Max(height - child.DesiredSize.Height, val2: 0));
    }
}
