using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Media;
using Avalonia.Media.Immutable;

namespace LookupFoundation.UI.Avalonia.Playground.Controls;

/// <summary>
///     Represents a swatch of the colors page: the color, the brush, or the shadow that a resource key names in the current theme, the key, and its value.
/// </summary>
/// <remarks>
///     <para>
///         The swatch looks the key up from its own place in the tree: it shows the resource of the current theme variant and updates when the variant or the resources change.
///         A <see cref="Color" /> resource draws as a solid brush of the color.
///     </para>
///     <para>
///         A swatch with <see cref="IsTextPreview" /> has the <c>:text</c> pseudo-class and draws text in the brush in place of a fill.
///         The swatch draws the text example on the fill that <see cref="FillResourceKey" /> names.
///         A swatch of a <see cref="BoxShadows" /> resource has the <c>:shadow</c> pseudo-class and draws a surface with the shadows.
///     </para>
/// </remarks>
[PseudoClasses(TextPseudoClass, ShadowPseudoClass)]
public sealed partial class BrushSwatch : TemplatedControl
{
    /// <summary>
    ///     The pseudo-class of a swatch that draws text in the brush in place of a fill.
    /// </summary>
    private const string TextPseudoClass = ":text";

    /// <summary>
    ///     The pseudo-class of a swatch whose resource is a set of shadows.
    /// </summary>
    private const string ShadowPseudoClass = ":shadow";

    /// <summary>
    ///     Initializes a new instance of the <see cref="BrushSwatch" /> class.
    /// </summary>
    public BrushSwatch()
    {
        ResourcesChanged += OnResourcesChanged;
        ActualThemeVariantChanged += OnActualThemeVariantChanged;
    }

    /// <summary>
    ///     Gets or sets the key of the color, the brush, or the shadow resource the swatch shows.
    /// </summary>
    [GeneratedStyledProperty]
    public partial string? ResourceKey { get; set; }

    /// <summary>
    ///     Gets or sets a value indicating whether the swatch draws text in the brush in place of a fill.
    /// </summary>
    [GeneratedStyledProperty]
    public partial bool IsTextPreview { get; set; }

    /// <summary>
    ///     Gets or sets the key of the color or the brush resource under the text example.
    /// </summary>
    /// <value><see langword="null" /> to draw the text example on the background of the swatch.</value>
    [GeneratedStyledProperty]
    public partial string? FillResourceKey { get; set; }

    /// <summary>
    ///     Gets the brush that the resource key names in the current theme, or a solid brush of the color it names.
    /// </summary>
    /// <value><see langword="null" /> when no color or brush resource has the key.</value>
    [GeneratedDirectProperty]
    public partial IBrush? Brush { get; private set; }

    /// <summary>
    ///     Gets the brush under the text example in the current theme.
    /// </summary>
    /// <value><see langword="null" /> when no color or brush resource has the key of <see cref="FillResourceKey" />.</value>
    [GeneratedDirectProperty]
    public partial IBrush? Fill { get; private set; }

    /// <summary>
    ///     Gets the shadows that the resource key names in the current theme.
    /// </summary>
    /// <value>No shadow when the resource isn't a set of shadows.</value>
    [GeneratedDirectProperty]
    public partial BoxShadows BoxShadow { get; private set; }

    /// <summary>
    ///     Gets the value of the resource as text.
    /// </summary>
    /// <value>
    ///     The color as hexadecimal RGB, with its opacity when the color is translucent.
    ///     The colors of the stops for a gradient brush, the shadows in their XAML form for a set of shadows, such as <c>0 8 16 0 #24000000</c>, and the name of the type for another brush.
    ///     <see langword="null" /> when no color, brush, or shadow resource has the key.
    /// </value>
    [GeneratedDirectProperty]
    public partial string? ColorText { get; private set; }

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs eventArgs)
    {
        base.OnAttachedToVisualTree(eventArgs);

        UpdateResources();
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == ResourceKeyProperty || change.Property == FillResourceKeyProperty)
        {
            UpdateResources();
        }
        else if (change.Property == IsTextPreviewProperty)
        {
            PseudoClasses.Set(TextPseudoClass, IsTextPreview);
        }
    }

    private void OnActualThemeVariantChanged(object? sender, EventArgs eventArgs)
    {
        UpdateResources();
    }

    private void OnResourcesChanged(object? sender, ResourcesChangedEventArgs eventArgs)
    {
        UpdateResources();
    }

    private void UpdateResources()
    {
        var resource = FindResource(ResourceKey);
        var brush = ToBrush(resource);

        Brush = brush;
        Fill = ToBrush(FindResource(FillResourceKey));
        BoxShadow = resource is BoxShadows shadows ? shadows : default;
        PseudoClasses.Set(ShadowPseudoClass, resource is BoxShadows);
        ColorText = resource switch
        {
            BoxShadows boxShadows => FormatShadows(boxShadows),
            _ => brush switch
            {
                ISolidColorBrush solidBrush => solidBrush.FormatColor(),
                IGradientBrush gradientBrush => FormatGradient(gradientBrush),
                not null => brush.GetType().Name,
                null => null
            }
        };
    }

    private object? FindResource(string? key)
    {
        if (key is null)
        {
            return null;
        }

        return this.TryFindResource(key, ActualThemeVariant, out var resource) ? resource : null;
    }

    private static IBrush? ToBrush(object? resource)
    {
        return resource switch
        {
            IBrush brush => brush,
            Color color => new ImmutableSolidColorBrush(color),
            _ => null
        };
    }

    private static string FormatGradient(IGradientBrush brush)
    {
        return string.Join(" to ", brush.GradientStops.Select(stop => new ImmutableSolidColorBrush(stop.Color, brush.Opacity).FormatColor()));
    }

    private static string FormatShadows(BoxShadows shadows)
    {
        return string.Join(", ", Enumerable.Range(start: 0, shadows.Count).Select(index => FormatShadow(shadows[index])));
    }

    private static string FormatShadow(BoxShadow shadow)
    {
        var color = shadow.Color;
        var inset = shadow.IsInset ? "inset " : string.Empty;

        return string.Create(CultureInfo.InvariantCulture, $"{inset}{shadow.OffsetX} {shadow.OffsetY} {shadow.Blur} {shadow.Spread} #{color.A:X2}{color.R:X2}{color.G:X2}{color.B:X2}");
    }
}
