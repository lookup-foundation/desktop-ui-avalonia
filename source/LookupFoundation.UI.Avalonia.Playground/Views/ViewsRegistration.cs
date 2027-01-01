using LookupFoundation.UI.Avalonia.Playground.Views.Pages;
using LookupFoundation.UI.Avalonia.Playground.Views.Pages.BasicInput;
using LookupFoundation.UI.Avalonia.Playground.Views.Pages.Collections;
using LookupFoundation.UI.Avalonia.Playground.Views.Pages.DateAndTime;
using LookupFoundation.UI.Avalonia.Playground.Views.Pages.DesignGuidance;
using LookupFoundation.UI.Avalonia.Playground.Views.Pages.DialogsAndFlyouts;
using LookupFoundation.UI.Avalonia.Playground.Views.Pages.Layout;
using LookupFoundation.UI.Avalonia.Playground.Views.Pages.Media;
using LookupFoundation.UI.Avalonia.Playground.Views.Pages.MenusAndToolbars;
using LookupFoundation.UI.Avalonia.Playground.Views.Pages.Navigation;
using LookupFoundation.UI.Avalonia.Playground.Views.Pages.Panels;
using LookupFoundation.UI.Avalonia.Playground.Views.Pages.Scrolling;
using LookupFoundation.UI.Avalonia.Playground.Views.Pages.StatusAndInfo;
using LookupFoundation.UI.Avalonia.Playground.Views.Pages.Text;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;

namespace LookupFoundation.UI.Avalonia.Playground.Views;

/// <summary>
///     Provides extension methods for <see cref="IHostApplicationBuilder" /> to add the playground views.
/// </summary>
internal static class ViewsRegistration
{
    /// <summary>
    ///     Defines extensions for <typeparamref name="TBuilder" />.
    /// </summary>
    /// <typeparam name="TBuilder">The host application builder type.</typeparam>
    /// <param name="builder">The host application builder.</param>
    extension<TBuilder>(TBuilder builder) where TBuilder : IHostApplicationBuilder
    {
        /// <summary>
        ///     Adds the default playground views to the specified <see cref="IHostApplicationBuilder" />.
        /// </summary>
        /// <returns>The <typeparamref name="TBuilder" /> for chaining.</returns>
        public TBuilder AddPlaygroundViews()
        {
            builder.Services.TryAddScoped<PageViewer>();
            builder.Services.TryAddScoped<ButtonPage>();
            builder.Services.TryAddScoped<CheckBoxPage>();
            builder.Services.TryAddScoped<ColorPickerPage>();
            builder.Services.TryAddScoped<ComboBoxPage>();
            builder.Services.TryAddScoped<DropDownButtonPage>();
            builder.Services.TryAddScoped<HyperlinkButtonPage>();
            builder.Services.TryAddScoped<RadioButtonPage>();
            builder.Services.TryAddScoped<SegmentedPage>();
            builder.Services.TryAddScoped<SliderPage>();
            builder.Services.TryAddScoped<SplitButtonPage>();
            builder.Services.TryAddScoped<ToggleButtonPage>();
            builder.Services.TryAddScoped<ToggleSwitchPage>();
            builder.Services.TryAddScoped<DataGridPage>();
            builder.Services.TryAddScoped<KeyValueListPage>();
            builder.Services.TryAddScoped<ListBoxPage>();
            builder.Services.TryAddScoped<ProChartViewPage>();
            builder.Services.TryAddScoped<TableViewPage>();
            builder.Services.TryAddScoped<TreeDataGridPage>();
            builder.Services.TryAddScoped<StickyRowsPage>();
            builder.Services.TryAddScoped<TreeViewPage>();
            builder.Services.TryAddScoped<VirtualizingItemsControlPage>();
            builder.Services.TryAddScoped<DashboardPage>();
            builder.Services.TryAddTransient<CategoryPage>();
            builder.Services.TryAddScoped<ColorsPage>();
            builder.Services.TryAddScoped<IconsPage>();
            builder.Services.TryAddScoped<TypographyPage>();
            builder.Services.TryAddScoped<ContentDialogPage>();
            builder.Services.TryAddScoped<FlyoutPage>();
            builder.Services.TryAddScoped<MenuFlyoutPage>();
            builder.Services.TryAddScoped<NotificationCardPage>();
            builder.Services.TryAddScoped<CardPage>();
            builder.Services.TryAddScoped<SeparatorPage>();
            builder.Services.TryAddScoped<SettingsCardPage>();
            builder.Services.TryAddScoped<SettingsExpanderPage>();
            builder.Services.TryAddScoped<SettingsGroupPage>();
            builder.Services.TryAddScoped<BorderPage>();
            builder.Services.TryAddScoped<ExpanderPage>();
            builder.Services.TryAddScoped<GridSplitterPage>();
            builder.Services.TryAddScoped<GroupBoxPage>();
            builder.Services.TryAddScoped<PropertySizerPage>();
            builder.Services.TryAddScoped<SplitViewPage>();
            builder.Services.TryAddScoped<StickyDecoratorPage>();
            builder.Services.TryAddScoped<ViewboxPage>();
            builder.Services.TryAddScoped<WindowPage>();
            builder.Services.TryAddScoped<AdaptiveGridPage>();
            builder.Services.TryAddScoped<AlternatingPanelPage>();
            builder.Services.TryAddScoped<CanvasPage>();
            builder.Services.TryAddScoped<DockPanelPage>();
            builder.Services.TryAddScoped<EqualPanelPage>();
            builder.Services.TryAddScoped<GridPage>();
            builder.Services.TryAddScoped<ItemsStackPanelPage>();
            builder.Services.TryAddScoped<RelativePanelPage>();
            builder.Services.TryAddScoped<StackPanelPage>();
            builder.Services.TryAddScoped<UniformGridPage>();
            builder.Services.TryAddScoped<VirtualizingWrapPanelPage>();
            builder.Services.TryAddScoped<WrapPanelPage>();
            builder.Services.TryAddScoped<PipsPagerPage>();
            // With a reused page, the visualizer pushes the list down on every visit until AvaloniaUI/Avalonia#23032 is fixed.
            builder.Services.TryAddTransient<RefreshContainerPage>();
            builder.Services.TryAddScoped<ScrollViewerPage>();
            builder.Services.TryAddScoped<BreadcrumbBarPage>();
            builder.Services.TryAddScoped<MenuPage>();
            builder.Services.TryAddScoped<SearchToolbarPage>();
            builder.Services.TryAddScoped<NavigationAnchorPage>();
            builder.Services.TryAddScoped<NavigationMenuPage>();
            builder.Services.TryAddScoped<TabControlPage>();
            builder.Services.TryAddScoped<CarouselPage>();
            builder.Services.TryAddScoped<CarouselPagePage>();
            builder.Services.TryAddScoped<ContentPagePage>();
            builder.Services.TryAddScoped<DrawerPagePage>();
            builder.Services.TryAddScoped<NavigationPagePage>();
            builder.Services.TryAddScoped<TabbedPagePage>();
            builder.Services.TryAddScoped<TabStripPage>();
            builder.Services.TryAddScoped<TransitioningContentControlPage>();
            builder.Services.TryAddScoped<BadgePage>();
            builder.Services.TryAddScoped<ColorSwatchPage>();
            builder.Services.TryAddScoped<EmptyStatePage>();
            builder.Services.TryAddScoped<InfoBadgePage>();
            builder.Services.TryAddScoped<InfoBarPage>();
            builder.Services.TryAddScoped<ProgressBarPage>();
            builder.Services.TryAddScoped<ProgressRingPage>();
            builder.Services.TryAddScoped<SkeletonPage>();
            builder.Services.TryAddScoped<KeyVisualPage>();
            builder.Services.TryAddScoped<LabelPage>();
            builder.Services.TryAddScoped<MarkdownViewPage>();
            builder.Services.TryAddScoped<NumericUpDownPage>();
            builder.Services.TryAddScoped<PasswordBoxPage>();
            builder.Services.TryAddScoped<TextBlockPage>();
            builder.Services.TryAddScoped<TextBoxPage>();
            builder.Services.TryAddScoped<AutoCompleteBoxPage>();
            builder.Services.TryAddScoped<ButtonSpinnerPage>();
            builder.Services.TryAddScoped<CalendarPage>();
            builder.Services.TryAddScoped<CalendarDatePickerPage>();
            builder.Services.TryAddScoped<DatePickerPage>();
            builder.Services.TryAddScoped<TimePickerPage>();
            builder.Services.TryAddScoped<CommandBarPage>();
            builder.Services.TryAddScoped<ContextMenuPage>();
            builder.Services.TryAddScoped<ImagePage>();
            builder.Services.TryAddScoped<PathIconPage>();
            builder.Services.TryAddScoped<ToolTipPage>();
            builder.Services.TryAddScoped<ValueTemplatesPage>();
            builder.Services.TryAddScoped<FontIconPage>();
            builder.Services.TryAddScoped<ImageIconPage>();
            builder.Services.TryAddScoped<DirectionViewPage>();
            builder.Services.TryAddScoped<GeometryViewPage>();
            builder.Services.TryAddScoped<MaterialLayersViewPage>();
            builder.Services.TryAddScoped<OutlineViewPage>();
            builder.Services.TryAddScoped<PointViewPage>();
            builder.Services.TryAddScoped<SheetViewPage>();

            return builder;
        }
    }
}
