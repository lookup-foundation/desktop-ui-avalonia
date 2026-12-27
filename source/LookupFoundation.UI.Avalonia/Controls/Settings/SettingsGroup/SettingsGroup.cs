using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Presenters;

namespace LookupFoundation.UI.Avalonia.Controls;

/// <summary>
///     Represents a group of related settings: a header, a description, and rows on one surface.
/// </summary>
/// <remarks>
///     <para>
///         A row is a <see cref="SettingsCard" /> or a <see cref="SettingsExpander" />, added to the group or built by <see cref="ItemsControl.ItemTemplate" />.
///         The row has no frame inside the group.
///         A line separates two visible rows.
///     </para>
///     <para>
///         The group stretches to the width of its parent, up to the resource <c>SettingsGroupMaxWidth</c>.
///     </para>
/// </remarks>
/// <example>
///     <code lang="xml">
///         &lt;controls:SettingsGroup Header="Window" Description="Applies to every window of the app"&gt;
///             &lt;controls:SettingsCard Header="Always on top"&gt;
///                 &lt;ToggleSwitch /&gt;
///             &lt;/controls:SettingsCard&gt;
///             &lt;controls:SettingsCard Header="Remember the size"&gt;
///                 &lt;ToggleSwitch /&gt;
///             &lt;/controls:SettingsCard&gt;
///         &lt;/controls:SettingsGroup&gt;
///     </code>
/// </example>
[PseudoClasses(HeaderPseudoClass, DescriptionPseudoClass, RowsPseudoClass)]
[PublicAPI]
public partial class SettingsGroup : ItemsControl
{
    /// <summary>
    ///     The pseudo-class that the group sets on a row to remove its frame.
    /// </summary>
    internal const string GroupedPseudoClass = ":grouped";

    /// <summary>
    ///     The pseudo-class that the group sets on the container of a row to draw the line above it.
    /// </summary>
    internal const string SeparatedPseudoClass = ":separated";

    /// <summary>
    ///     The pseudo-class that a group takes when it has a header.
    /// </summary>
    private const string HeaderPseudoClass = ":header";

    /// <summary>
    ///     The pseudo-class that a group takes when it has a description.
    /// </summary>
    private const string DescriptionPseudoClass = ":description";

    /// <summary>
    ///     The pseudo-class that a group takes when it has a visible row.
    /// </summary>
    private const string RowsPseudoClass = ":rows";

    /// <summary>
    ///     Gets or sets the header above the rows.
    /// </summary>
    /// <value>Defaults to <see langword="null" />: the group shows no header.</value>
    [GeneratedStyledProperty]
    public partial object? Header { get; set; }

    /// <summary>
    ///     Gets or sets the text under the header that describes the settings of the group.
    /// </summary>
    /// <value>Defaults to <see langword="null" />: the group shows no description.</value>
    [GeneratedStyledProperty]
    public partial object? Description { get; set; }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(SettingsGroup);

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer()
    {
        return new SettingsGroupAutomationPeer(this);
    }

    /// <inheritdoc />
    /// <remarks>Every item has a <see cref="ContentPresenter" /> as its container. The container draws the line above the row.</remarks>
    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey)
    {
        recycleKey = DefaultRecycleKey;

        return true;
    }

    /// <inheritdoc />
    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey)
    {
        var container = new ContentPresenter();
        container.PropertyChanged += OnContainerPropertyChanged;

        return container;
    }

    /// <inheritdoc />
    protected override void ContainerForItemPreparedOverride(Control container, object? item, int index)
    {
        base.ContainerForItemPreparedOverride(container, item, index);

        UpdateRows();
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == HeaderProperty)
        {
            PseudoClasses.Set(HeaderPseudoClass, Header is not (null or ""));
        }
        else if (change.Property == DescriptionProperty)
        {
            PseudoClasses.Set(DescriptionPseudoClass, Description is not (null or ""));
        }
    }

    // A container creates the row of an item template during the layout.
    // It removes the row when the group removes the item.
    private void OnContainerPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs eventArgs)
    {
        if (eventArgs.Property != ContentPresenter.ChildProperty)
        {
            return;
        }

        if (eventArgs.OldValue is Control oldRow)
        {
            oldRow.PropertyChanged -= OnRowPropertyChanged;
            ((IPseudoClasses)oldRow.Classes).Set(GroupedPseudoClass, value: false);
        }

        if (eventArgs.NewValue is Control newRow)
        {
            newRow.PropertyChanged += OnRowPropertyChanged;
            ((IPseudoClasses)newRow.Classes).Set(GroupedPseudoClass, value: true);
        }

        UpdateRows();
    }

    private void OnRowPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs eventArgs)
    {
        if (eventArgs.Property == IsVisibleProperty)
        {
            UpdateRows();
        }
    }

    private void UpdateRows()
    {
        var hasRowAbove = false;
        foreach (var container in GetRealizedContainers())
        {
            var isVisible = container is ContentPresenter { Child.IsVisible: true };
            ((IPseudoClasses)container.Classes).Set(SeparatedPseudoClass, isVisible && hasRowAbove);
            hasRowAbove |= isVisible;
        }

        PseudoClasses.Set(RowsPseudoClass, hasRowAbove);
    }
}
