using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Panels;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.Panels;

/// <summary>
///     Represents the page with the examples of the virtualizing wrap panel.
/// </summary>
public sealed partial class VirtualizingWrapPanelPage : UserControl
{
    /// <summary>
    ///     A value indicating whether the person has scrolled the long list, after which the example reports the created items.
    /// </summary>
    private bool _hasScrolled;

    /// <summary>
    ///     Initializes a new instance of the <see cref="VirtualizingWrapPanelPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public VirtualizingWrapPanelPage()
    {
        InitializeComponent();
        LongList.AddHandler(ScrollViewer.ScrollChangedEvent, OnLongListScrollChanged);
        LongList.LayoutUpdated += OnLongListLayoutUpdated;
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="VirtualizingWrapPanelPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public VirtualizingWrapPanelPage(VirtualizingWrapPanelViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }

    // The first layout changes the extent of the list without a scroll: only a change of the offset counts
    private void OnLongListScrollChanged(object? sender, ScrollChangedEventArgs eventArgs)
    {
        if (eventArgs.OffsetDelta != Vector.Zero)
        {
            _hasScrolled = true;
        }
    }

    // The realized range is a state of the panel in the visual tree: the view reports it in place of the view model
    private void OnLongListLayoutUpdated(object? sender, EventArgs eventArgs)
    {
        if (!_hasScrolled || LongList.ItemsPanelRoot is not VirtualizingWrapPanel { FirstRealizedIndex: >= 0 } panel)
        {
            return;
        }

        var output = string.Format(CultureInfo.CurrentCulture, "Created items: {0:N0} to {1:N0} of {2:N0}", panel.FirstRealizedIndex + 1, panel.LastRealizedIndex + 1, LongList.ItemCount);
        if (!Equals(LongListExample.Output, output))
        {
            LongListExample.Output = output;
        }
    }
}
