using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.BasicInput;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Collections;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.DateAndTime;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.DesignGuidance;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.DialogsAndFlyouts;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Layout;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Media;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.MenusAndToolbars;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Navigation;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Panels;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Scrolling;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.StatusAndInfo;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Text;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels;

/// <summary>
///     Provides extension methods for <see cref="IHostApplicationBuilder" /> to add the playground view models.
/// </summary>
internal static class ViewModelsRegistration
{
    /// <summary>
    ///     Defines extensions for <typeparamref name="TBuilder" />.
    /// </summary>
    /// <typeparam name="TBuilder">The host application builder type.</typeparam>
    /// <param name="builder">The host application builder.</param>
    extension<TBuilder>(TBuilder builder) where TBuilder : IHostApplicationBuilder
    {
        /// <summary>
        ///     Adds the default playground view models to the specified <see cref="IHostApplicationBuilder" />.
        /// </summary>
        /// <returns>The <typeparamref name="TBuilder" /> for chaining.</returns>
        public TBuilder AddPlaygroundViewModels()
        {
            builder.Services.TryAddScoped<DashboardViewModel>();
            builder.Services.TryAddTransient<CategoryViewModel>();
            builder.Services.TryAddScoped<ButtonViewModel>();
            builder.Services.TryAddScoped<CheckBoxViewModel>();
            builder.Services.TryAddScoped<ColorPickerViewModel>();
            builder.Services.TryAddScoped<ComboBoxViewModel>();
            builder.Services.TryAddScoped<DropDownButtonViewModel>();
            builder.Services.TryAddScoped<HyperlinkButtonViewModel>();
            builder.Services.TryAddScoped<RadioButtonViewModel>();
            builder.Services.TryAddScoped<SegmentedViewModel>();
            builder.Services.TryAddScoped<SliderViewModel>();
            builder.Services.TryAddScoped<SplitButtonViewModel>();
            builder.Services.TryAddScoped<ToggleButtonViewModel>();
            builder.Services.TryAddScoped<ToggleSwitchViewModel>();
            builder.Services.TryAddScoped<DataGridViewModel>();
            builder.Services.TryAddScoped<KeyValueListViewModel>();
            builder.Services.TryAddScoped<ListBoxViewModel>();
            builder.Services.TryAddScoped<ProChartViewViewModel>();
            builder.Services.TryAddScoped<TableViewViewModel>();
            builder.Services.TryAddScoped<TreeDataGridViewModel>();
            builder.Services.TryAddScoped<StickyRowsViewModel>();
            builder.Services.TryAddScoped<TreeViewViewModel>();
            builder.Services.TryAddScoped<VirtualizingItemsControlViewModel>();
            builder.Services.TryAddScoped<ColorsViewModel>();
            builder.Services.TryAddScoped<IconsViewModel>();
            builder.Services.TryAddScoped<TypographyViewModel>();
            builder.Services.TryAddScoped<ContentDialogViewModel>();
            builder.Services.TryAddScoped<FlyoutViewModel>();
            builder.Services.TryAddScoped<MenuFlyoutViewModel>();
            builder.Services.TryAddScoped<NotificationCardViewModel>();
            builder.Services.TryAddScoped<CardViewModel>();
            builder.Services.TryAddScoped<SeparatorViewModel>();
            builder.Services.TryAddScoped<SettingsCardViewModel>();
            builder.Services.TryAddScoped<SettingsExpanderViewModel>();
            builder.Services.TryAddScoped<SettingsGroupViewModel>();
            builder.Services.TryAddScoped<BorderViewModel>();
            builder.Services.TryAddScoped<ExpanderViewModel>();
            builder.Services.TryAddScoped<GridSplitterViewModel>();
            builder.Services.TryAddScoped<GroupBoxViewModel>();
            builder.Services.TryAddScoped<PropertySizerViewModel>();
            builder.Services.TryAddScoped<SplitViewViewModel>();
            builder.Services.TryAddScoped<StickyDecoratorViewModel>();
            builder.Services.TryAddScoped<ViewboxViewModel>();
            builder.Services.TryAddScoped<WindowViewModel>();
            builder.Services.TryAddScoped<AdaptiveGridViewModel>();
            builder.Services.TryAddScoped<AlternatingPanelViewModel>();
            builder.Services.TryAddScoped<CanvasViewModel>();
            builder.Services.TryAddScoped<DockPanelViewModel>();
            builder.Services.TryAddScoped<EqualPanelViewModel>();
            builder.Services.TryAddScoped<GridViewModel>();
            builder.Services.TryAddScoped<ItemsStackPanelViewModel>();
            builder.Services.TryAddScoped<RelativePanelViewModel>();
            builder.Services.TryAddScoped<StackPanelViewModel>();
            builder.Services.TryAddScoped<UniformGridViewModel>();
            builder.Services.TryAddScoped<VirtualizingWrapPanelViewModel>();
            builder.Services.TryAddScoped<WrapPanelViewModel>();
            builder.Services.TryAddScoped<PipsPagerViewModel>();
            builder.Services.TryAddScoped<RefreshContainerViewModel>();
            builder.Services.TryAddScoped<ScrollViewerViewModel>();
            builder.Services.TryAddScoped<BreadcrumbBarViewModel>();
            builder.Services.TryAddScoped<MenuViewModel>();
            builder.Services.TryAddScoped<SearchToolbarViewModel>();
            builder.Services.TryAddScoped<NavigationAnchorViewModel>();
            builder.Services.TryAddScoped<NavigationMenuViewModel>();
            builder.Services.TryAddScoped<TabControlViewModel>();
            builder.Services.TryAddScoped<CarouselViewModel>();
            builder.Services.TryAddScoped<CarouselPageViewModel>();
            builder.Services.TryAddScoped<ContentPageViewModel>();
            builder.Services.TryAddScoped<DrawerPageViewModel>();
            builder.Services.TryAddScoped<NavigationPageViewModel>();
            builder.Services.TryAddScoped<TabbedPageViewModel>();
            builder.Services.TryAddScoped<TabStripViewModel>();
            builder.Services.TryAddScoped<TransitioningContentControlViewModel>();
            builder.Services.TryAddScoped<BadgeViewModel>();
            builder.Services.TryAddScoped<ColorSwatchViewModel>();
            builder.Services.TryAddScoped<EmptyStateViewModel>();
            builder.Services.TryAddScoped<InfoBadgeViewModel>();
            builder.Services.TryAddScoped<InfoBarViewModel>();
            builder.Services.TryAddScoped<ProgressBarViewModel>();
            builder.Services.TryAddScoped<ProgressRingViewModel>();
            builder.Services.TryAddScoped<SkeletonViewModel>();
            builder.Services.TryAddScoped<KeyVisualViewModel>();
            builder.Services.TryAddScoped<LabelViewModel>();
            builder.Services.TryAddScoped<MarkdownViewViewModel>();
            builder.Services.TryAddScoped<NumericUpDownViewModel>();
            builder.Services.TryAddScoped<PasswordBoxViewModel>();
            builder.Services.TryAddScoped<TextBlockViewModel>();
            builder.Services.TryAddScoped<TextBoxViewModel>();
            builder.Services.TryAddScoped<AutoCompleteBoxViewModel>();
            builder.Services.TryAddScoped<ButtonSpinnerViewModel>();
            builder.Services.TryAddScoped<CalendarViewModel>();
            builder.Services.TryAddScoped<CalendarDatePickerViewModel>();
            builder.Services.TryAddScoped<DatePickerViewModel>();
            builder.Services.TryAddScoped<TimePickerViewModel>();
            builder.Services.TryAddScoped<CommandBarViewModel>();
            builder.Services.TryAddScoped<ContextMenuViewModel>();
            builder.Services.TryAddScoped<ImageViewModel>();
            builder.Services.TryAddScoped<PathIconViewModel>();
            builder.Services.TryAddScoped<ToolTipViewModel>();
            builder.Services.TryAddScoped<ValueTemplatesViewModel>();
            builder.Services.TryAddScoped<FontIconViewModel>();
            builder.Services.TryAddScoped<ImageIconViewModel>();
            builder.Services.TryAddScoped<DirectionViewViewModel>();
            builder.Services.TryAddScoped<GeometryViewViewModel>();
            builder.Services.TryAddScoped<MaterialLayersViewViewModel>();
            builder.Services.TryAddScoped<OutlineViewViewModel>();
            builder.Services.TryAddScoped<PointViewViewModel>();
            builder.Services.TryAddScoped<SheetViewViewModel>();

            return builder;
        }
    }
}
