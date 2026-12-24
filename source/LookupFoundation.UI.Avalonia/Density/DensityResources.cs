using Avalonia.Controls;
using Avalonia.Styling;
using LookupFoundation.UI.Avalonia.Theme;

namespace LookupFoundation.UI.Avalonia.Density;

/// <summary>
///     Represents resources whose values follow the density of the Fluent 2 theme.
/// </summary>
/// <remarks>
///     <para>
///         <see cref="Fluent2Theme" /> switches only the keys of its compact dictionary.
///         A library outside the theme merges this provider into its resources: a key of <see cref="Compact" /> replaces the same key of <see cref="Normal" /> while <see cref="Fluent2Theme.DensityStyle" /> is <see cref="DensityStyle.Compact" />.
///     </para>
///     <para>
///         The provider finds the theme in the styles of its owner and of the styling parents of the owner and reads the density at each lookup.
///         The theme notifies the resource hosts when its density changes.
///         A dynamic resource then reads the value again.
///         A static resource has the value of the density at load time.
///     </para>
///     <para>
///         If the provider finds no Fluent 2 theme, it returns the values of <see cref="Normal" />.
///     </para>
/// </remarks>
/// <example>
///     <code lang="xml">
///         &lt;density:DensityResources&gt;
///             &lt;density:DensityResources.Normal&gt;
///                 &lt;ResourceDictionary&gt;
///                     &lt;x:Double x:Key="ToolbarHeight"&gt;40&lt;/x:Double&gt;
///                 &lt;/ResourceDictionary&gt;
///             &lt;/density:DensityResources.Normal&gt;
///             &lt;density:DensityResources.Compact&gt;
///                 &lt;ResourceDictionary&gt;
///                     &lt;x:Double x:Key="ToolbarHeight"&gt;32&lt;/x:Double&gt;
///                 &lt;/ResourceDictionary&gt;
///             &lt;/density:DensityResources.Compact&gt;
///         &lt;/density:DensityResources&gt;
///     </code>
/// </example>
[PublicAPI]
public sealed class DensityResources : ResourceProvider
{
    /// <summary>
    ///     The theme whose density the provider reads, found at the first lookup after the owner changes.
    /// </summary>
    private Fluent2Theme? _theme;

    /// <summary>
    ///     Gets or sets the values of the normal density.
    /// </summary>
    /// <exception cref="ArgumentNullException">The assigned value is <see langword="null" />.</exception>
    public ResourceDictionary Normal
    {
        get;
        set => field = ReplaceDictionary(field, value);
    } = new();

    /// <summary>
    ///     Gets or sets the values that replace the values of <see cref="Normal" /> in the compact density.
    /// </summary>
    /// <exception cref="ArgumentNullException">The assigned value is <see langword="null" />.</exception>
    /// <remarks>The provider replaces only the keys that this dictionary declares itself, not the keys of its merged or theme dictionaries.</remarks>
    public ResourceDictionary Compact
    {
        get;
        set => field = ReplaceDictionary(field, value);
    } = new();

    /// <inheritdoc />
    public override bool HasResources => Normal.HasResources || Compact.HasResources;

    /// <inheritdoc />
    public override bool TryGetResource(object key, ThemeVariant? theme, out object? value)
    {
        if (IsCompactKey(key) && Compact.TryGetResource(key, theme, out value))
        {
            return true;
        }

        return Normal.TryGetResource(key, theme, out value);
    }

    /// <inheritdoc />
    protected override void OnAddOwner(IResourceHost owner)
    {
        _theme = null;
        ((IResourceProvider)Normal).AddOwner(owner);
        ((IResourceProvider)Compact).AddOwner(owner);
    }

    /// <inheritdoc />
    protected override void OnRemoveOwner(IResourceHost owner)
    {
        _theme = null;
        ((IResourceProvider)Normal).RemoveOwner(owner);
        ((IResourceProvider)Compact).RemoveOwner(owner);
    }

    private ResourceDictionary ReplaceDictionary(ResourceDictionary? current, ResourceDictionary replacement)
    {
        ArgumentNullException.ThrowIfNull(replacement);

        if (Owner is { } owner)
        {
            ((IResourceProvider?)current)?.RemoveOwner(owner);
            ((IResourceProvider)replacement).AddOwner(owner);
        }

        return replacement;
    }

    /// <summary>
    ///     Gets a value indicating whether the compact value of the key applies.
    /// </summary>
    private bool IsCompactKey(object key)
    {
        return Compact.ContainsKey(key) && IsCompact();
    }

    private bool IsCompact()
    {
        _theme ??= FindTheme();

        return _theme?.DensityStyle == DensityStyle.Compact;
    }

    /// <remarks>
    ///     The owner of a provider merged into the resources of a style is the application or the control that hosts the style.
    /// </remarks>
    private Fluent2Theme? FindTheme()
    {
        for (var host = Owner as IStyleHost; host is not null; host = host.StylingParent)
        {
            if (host.IsStylesInitialized && host.Styles.Select(FindTheme).FirstOrDefault(candidate => candidate is not null) is { } theme)
            {
                return theme;
            }
        }

        return null;
    }

    private static Fluent2Theme? FindTheme(IStyle style)
    {
        return style as Fluent2Theme ?? style.Children.Select(FindTheme).FirstOrDefault(theme => theme is not null);
    }
}
