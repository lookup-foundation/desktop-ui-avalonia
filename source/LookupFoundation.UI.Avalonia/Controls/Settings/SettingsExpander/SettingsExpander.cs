// Portions of this file derive from the Windows Community Toolkit (https://github.com/CommunityToolkit/Windows), copyright .NET Foundation and Contributors, licensed under the MIT license.
// See THIRD-PARTY-NOTICES.md in the repository root.

using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Presenters;
using Avalonia.Data;
using Avalonia.Metadata;

namespace LookupFoundation.UI.Avalonia.Controls;

/// <summary>
///     Represents a settings card that expands to show a group of nested settings cards.
/// </summary>
/// <remarks>
///     <para>
///         The header row shows <see cref="HeaderIcon" />, <see cref="Header" />, <see cref="Description" />, and <see cref="Content" /> as a <see cref="SettingsCard" /> does, with a chevron button that expands the group.
///         The expanded group shows <see cref="ItemsHeader" />, the items, and <see cref="ItemsFooter" />.
///     </para>
///     <para>
///         A <see cref="SettingsCard" /> item is its own container.
///         An item template that builds a <see cref="SettingsCard" /> receives the same style.
///         The nested style is <see cref="ItemsControl.ItemContainerTheme" />: a card without corners, with a separator above it, indented under the header text.
///     </para>
/// </remarks>
/// <example>
///     <code lang="xml">
///         &lt;controls:SettingsExpander Header="Sound" Description="Volume and output device"&gt;
///             &lt;ToggleSwitch /&gt;
///             &lt;controls:SettingsExpander.Items&gt;
///                 &lt;controls:SettingsCard Header="Output device"&gt;
///                     &lt;ComboBox /&gt;
///                 &lt;/controls:SettingsCard&gt;
///             &lt;/controls:SettingsExpander.Items&gt;
///         &lt;/controls:SettingsExpander&gt;
///     </code>
/// </example>
[PseudoClasses(SettingsGroup.GroupedPseudoClass)]
[PublicAPI]
public partial class SettingsExpander : ItemsControl
{
    /// <summary>
    ///     Gets or sets the header of the expander.
    /// </summary>
    /// <value>Defaults to <see langword="null" />: the expander shows no header.</value>
    [GeneratedStyledProperty]
    public partial object? Header { get; set; }

    /// <summary>
    ///     Gets or sets the text under the header that describes the group of settings.
    /// </summary>
    /// <value>Defaults to <see langword="null" />: the expander shows no description.</value>
    [GeneratedStyledProperty]
    public partial object? Description { get; set; }

    /// <summary>
    ///     Gets or sets the icon to the left of the header.
    /// </summary>
    /// <value>Defaults to <see langword="null" />: the expander shows no icon.</value>
    [GeneratedStyledProperty]
    public partial IconElement? HeaderIcon { get; set; }

    /// <summary>
    ///     Gets or sets the control on the right of the header row.
    /// </summary>
    /// <value>Defaults to <see langword="null" />: the expander shows no control.</value>
    [Content]
    [GeneratedStyledProperty]
    public partial object? Content { get; set; }

    /// <summary>
    ///     Gets or sets the element above the items of the expanded group.
    /// </summary>
    [GeneratedStyledProperty]
    public partial Control? ItemsHeader { get; set; }

    /// <summary>
    ///     Gets or sets the element below the items of the expanded group.
    /// </summary>
    [GeneratedStyledProperty]
    public partial Control? ItemsFooter { get; set; }

    /// <summary>
    ///     Gets or sets a value indicating whether the group of nested settings shows.
    /// </summary>
    /// <value>Defaults to <see langword="false" />.</value>
    [GeneratedStyledProperty(DefaultBindingMode = BindingMode.TwoWay)]
    public partial bool IsExpanded { get; set; }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(SettingsExpander);

    /// <summary>
    ///     An event that is raised when the expander shows its group of nested settings.
    /// </summary>
    public event EventHandler? Expanded;

    /// <summary>
    ///     An event that is raised when the expander hides its group of nested settings.
    /// </summary>
    public event EventHandler? Collapsed;

    /// <inheritdoc />
    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey)
    {
        return NeedsContainer<SettingsCard>(item, out recycleKey);
    }

    /// <inheritdoc />
    /// <remarks>
    ///     An item that isn't a <see cref="SettingsCard" /> shows in a <see cref="ContentPresenter" />.
    ///     When the item template builds a <see cref="SettingsCard" />, the card takes <see cref="ItemsControl.ItemContainerTheme" />.
    /// </remarks>
    protected override void PrepareContainerForItemOverride(Control container, object? item, int index)
    {
        base.PrepareContainerForItemOverride(container, item, index);

        if (container is ContentPresenter presenter)
        {
            presenter.PropertyChanged -= OnItemPresenterPropertyChanged;
            presenter.PropertyChanged += OnItemPresenterPropertyChanged;
            ApplyItemTheme(presenter.Child);
        }
    }

    /// <inheritdoc />
    protected override void ClearContainerForItemOverride(Control container)
    {
        base.ClearContainerForItemOverride(container);

        if (container is ContentPresenter presenter)
        {
            presenter.PropertyChanged -= OnItemPresenterPropertyChanged;
        }
    }

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer()
    {
        return new SettingsExpanderAutomationPeer(this);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == IsExpandedProperty)
        {
            (IsExpanded ? Expanded : Collapsed)?.Invoke(this, EventArgs.Empty);
        }
    }

    /// <remarks>
    ///     A content presenter builds the child of its item template during the layout, after the container is prepared.
    /// </remarks>
    private void OnItemPresenterPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs eventArgs)
    {
        if (eventArgs.Property == ContentPresenter.ChildProperty)
        {
            ApplyItemTheme(((ContentPresenter)sender!).Child);
        }
    }

    private void ApplyItemTheme(Control? child)
    {
        if (child is not SettingsCard card || card.IsSet(ThemeProperty))
        {
            return;
        }

        if (ItemContainerTheme is { } theme)
        {
            card.SetCurrentValue(ThemeProperty, theme);
        }
    }
}
