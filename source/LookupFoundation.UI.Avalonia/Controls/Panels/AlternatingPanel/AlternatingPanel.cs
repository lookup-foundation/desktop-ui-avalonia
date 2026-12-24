using System.Collections.Specialized;
using Avalonia;
using Avalonia.Controls;

namespace LookupFoundation.UI.Avalonia.Controls;

/// <summary>
///     Represents a <see cref="StackPanel" /> that gives its visible child panels alternating background brushes.
/// </summary>
public sealed partial class AlternatingPanel : StackPanel
{
    /// <summary>
    ///     Gets or sets the brushes that the visible child panels take in turn, in the order of the children.
    /// </summary>
    /// <value>Defaults to two brushes of the theme, of the <c>PanelAlternatingColorPrimary</c> and the <c>PanelAlternatingColorSecondary</c> colors.</value>
    /// <remarks>
    ///     The <c>PanelAlternatingColorPrimary</c> color is transparent.
    ///     If the value is <see langword="null" />, the panel applies no background.
    /// </remarks>
    [GeneratedStyledProperty]
    public partial BrushCollection? AlternationBrushes { get; set; }

    /// <inheritdoc />
    protected override void OnInitialized()
    {
        base.OnInitialized();
        Children.CollectionChanged += OnChildrenCollectionChanged;
        foreach (var child in Children)
        {
            if (child is Panel panel)
            {
                SubscribeToChildVisibilityChange(panel);
            }
        }

        UpdateChildBrushes();
    }

    private void OnChildrenCollectionChanged(object? sender, NotifyCollectionChangedEventArgs eventArgs)
    {
        if (eventArgs.NewItems is not null)
        {
            foreach (var item in eventArgs.NewItems)
            {
                if (item is Panel addedChild)
                {
                    SubscribeToChildVisibilityChange(addedChild);
                    OnChildAdded();
                }
            }
        }

        if (eventArgs.OldItems is not null)
        {
            foreach (var item in eventArgs.OldItems)
            {
                if (item is Panel removedChild)
                {
                    UnsubscribeFromChildVisibilityChange(removedChild);
                    OnChildRemoved();
                }
            }
        }
    }

    private void UnsubscribeFromChildVisibilityChange(Panel panel)
    {
        panel.PropertyChanged -= OnChildPropertyChanged;
    }

    private void SubscribeToChildVisibilityChange(Panel panel)
    {
        panel.PropertyChanged += OnChildPropertyChanged;
    }

    private void OnChildPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs eventArgs)
    {
        if (eventArgs.Property == IsVisibleProperty)
        {
            UpdateChildBrushes();
        }
    }

    private void OnChildAdded()
    {
        UpdateChildBrushes();
    }

    private void OnChildRemoved()
    {
        UpdateChildBrushes();
    }

    private void UpdateChildBrushes()
    {
        if (AlternationBrushes is { Count: > 0 })
        {
            var alternationCount = AlternationBrushes.Count;
            var visibleChildPanelIndex = 0;
            foreach (var child in Children)
            {
                if (child is Panel && child.IsVisible)
                {
                    var alternationIndex = visibleChildPanelIndex % alternationCount;
                    child.SetValue(BackgroundProperty, AlternationBrushes[alternationIndex]);
                    visibleChildPanelIndex++;
                }
            }
        }
    }
}
