using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LookupFoundation.UI.Avalonia.Icons;
using LookupFoundation.UI.Avalonia.Navigation;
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

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels;

/// <summary>
///     Represents the navigation menu of the playground, the navigation path, and the search of the window.
/// </summary>
[UsedImplicitly]
public partial class PlaygroundViewModel : ObservableObject
{
    /// <summary>
    ///     The service that opens the pages and reports the navigation path.
    /// </summary>
    private readonly INavigationService _navigationService;

    /// <summary>
    ///     Initializes a new instance of the <see cref="PlaygroundViewModel" /> class.
    /// </summary>
    /// <param name="navigationService">The service that opens the pages.</param>
    public PlaygroundViewModel(INavigationService navigationService)
    {
        _navigationService = navigationService;
        _navigationService.Navigated += OnNavigationServiceNavigated;
    }

    /// <summary>
    ///     Gets the navigation pane, built on first access from <see cref="BuildMenu" />.
    /// </summary>
    public IReadOnlyList<NavigationItem> MenuItems => field ??= BuildMenu();

    /// <summary>
    ///     Gets every menu entry that opens a page: the entries that the search box matches.
    /// </summary>
    public IReadOnlyList<NavigationItem> SearchableItems => field ??= MenuItems
        .SelectMany(item => item.EnumerateTree())
        .Where(item => item.PageType is not null)
        .ToList();

    /// <summary>
    ///     Gets or sets the menu entry of the visible page.
    /// </summary>
    [ObservableProperty]
    public partial NavigationItem? SelectedMenuItem { get; set; }

    /// <summary>
    ///     Gets or sets the entry that the person picked in the search box.
    /// </summary>
    [ObservableProperty]
    public partial NavigationItem? SearchSelection { get; set; }

    /// <summary>
    ///     Gets the navigation path of the visible page.
    /// </summary>
    [ObservableProperty]
    public partial IReadOnlyList<NavigationBreadcrumb> Breadcrumbs { get; private set; } = [];

    /// <summary>
    ///     Gets a value indicating whether the window shows the page header: the navigation path and the description of the visible page.
    /// </summary>
    /// <remarks>
    ///     The home page names the library in its banner.
    ///     The window shows no header above the home page.
    /// </remarks>
    [ObservableProperty]
    public partial bool IsPageHeaderVisible { get; private set; }

    /// <summary>
    ///     Gets the title of the gallery that the window and the home page show.
    /// </summary>
    public virtual string Title => "LookupFoundation UI";

    /// <summary>
    ///     Gets the page that the window and the first entry of the pane open.
    /// </summary>
    public virtual Type HomePage => typeof(DashboardPage);

    /// <summary>
    ///     Builds the items shown in the navigation pane.
    /// </summary>
    /// <returns>The navigation items, grouped into top-level entries and their children.</returns>
    /// <remarks>
    ///     <para>
    ///         The method returns a separate menu list on first access to <see cref="MenuItems" />.
    ///         An override can modify the base list before returning it.
    ///     </para>
    ///     <para>The list must contain a top-level entry whose <see cref="NavigationItem.PageType" /> is <see cref="HomePage" />.</para>
    /// </remarks>
    protected virtual List<NavigationItem> BuildMenu()
    {
        return
        [
            new NavigationItem
            {
                Header = "Home",
                Description = "Browse the controls of the playground by category",
                PageType = HomePage,
                Icon = Symbol.Home
            },
            new NavigationItem
            {
                Header = "Design guidance",
                Description = "Type, color, and icons that every control builds on",
                PageType = typeof(CategoryPage),
                Icon = Symbol.DesignIdeas,
                Children =
                [
                    new NavigationItem
                    {
                        Header = "Typography",
                        Description = "Text styles from small captions to large titles",
                        PageType = typeof(TypographyPage),
                        Icon = Symbol.TextFont
                    },
                    new NavigationItem
                    {
                        Header = "Colors",
                        Description = "Colors and shadows for text, fills, borders, surfaces, and status",
                        PageType = typeof(ColorsPage),
                        Icon = Symbol.Color
                    },
                    new NavigationItem
                    {
                        Header = "Icons",
                        Description = "Find an icon by name and preview it at different sizes",
                        PageType = typeof(IconsPage),
                        Icon = Symbol.Icons
                    }
                ]
            },
            new NavigationItem
            {
                Header = "Basic input",
                Description = "Buttons, check boxes, sliders, and other controls for everyday input",
                PageType = typeof(CategoryPage),
                Icon = Symbol.CheckboxChecked,
                Children =
                [
                    new NavigationItem
                    {
                        Header = "Button",
                        Description = "Runs an action with a click",
                        PageType = typeof(ButtonPage)
                    },
                    new NavigationItem
                    {
                        Header = "ButtonSpinner",
                        Description = "Two small buttons that step any content up or down",
                        PageType = typeof(ButtonSpinnerPage)
                    },
                    new NavigationItem
                    {
                        Header = "CheckBox",
                        Description = "Turns an option on or off",
                        PageType = typeof(CheckBoxPage)
                    },
                    new NavigationItem
                    {
                        Header = "ColorPicker",
                        Description = "A button that opens a spectrum for picking a color",
                        PageType = typeof(ColorPickerPage)
                    },
                    new NavigationItem
                    {
                        Header = "ComboBox",
                        Description = "A drop-down list for picking one item",
                        PageType = typeof(ComboBoxPage)
                    },
                    new NavigationItem
                    {
                        Header = "DropDownButton",
                        Description = "A button that opens a menu of more commands",
                        PageType = typeof(DropDownButtonPage)
                    },
                    new NavigationItem
                    {
                        Header = "HyperlinkButton",
                        Description = "A link that opens a web page or runs a command",
                        PageType = typeof(HyperlinkButtonPage)
                    },
                    new NavigationItem
                    {
                        Header = "RadioButton",
                        Description = "Selects exactly one option of a group",
                        PageType = typeof(RadioButtonPage)
                    },
                    new NavigationItem
                    {
                        Header = "Segmented",
                        Description = "Adjoining segments for switching between a few options",
                        PageType = typeof(SegmentedPage)
                    },
                    new NavigationItem
                    {
                        Header = "Slider",
                        Description = "Selects a value from a range with a thumb on a track",
                        PageType = typeof(SliderPage)
                    },
                    new NavigationItem
                    {
                        Header = "SplitButton",
                        Description = "A button with a main action and a menu of related actions",
                        PageType = typeof(SplitButtonPage)
                    },
                    new NavigationItem
                    {
                        Header = "ToggleButton",
                        Description = "A button that turns on with one click and off with the next",
                        PageType = typeof(ToggleButtonPage)
                    },
                    new NavigationItem
                    {
                        Header = "ToggleSwitch",
                        Description = "A switch that turns a setting on or off right away",
                        PageType = typeof(ToggleSwitchPage)
                    }
                ]
            },
            new NavigationItem
            {
                Header = "Collections",
                Description = "Show items in lists, tables, trees, and charts",
                PageType = typeof(CategoryPage),
                Icon = Symbol.Table,
                Children =
                [
                    new NavigationItem
                    {
                        Header = "DataGrid",
                        Description = "A table with sorting, groups, and editing",
                        PageType = typeof(DataGridPage)
                    },
                    new NavigationItem
                    {
                        Header = "TableView",
                        Description = "A lightweight table with column headers and resizable columns",
                        PageType = typeof(TableViewPage)
                    },
                    new NavigationItem
                    {
                        Header = "ListBox",
                        Description = "A list for selecting one or more items",
                        PageType = typeof(ListBoxPage)
                    },
                    new NavigationItem
                    {
                        Header = "KeyValueList",
                        Description = "The properties of an object in two columns, with text that can be copied",
                        PageType = typeof(KeyValueListPage)
                    },
                    new NavigationItem
                    {
                        Header = "ProChartView",
                        Description = "Columns and bars that show how often each value occurs",
                        PageType = typeof(ProChartViewPage)
                    },
                    new NavigationItem
                    {
                        Header = "TreeView",
                        Description = "A hierarchy of items with branches that expand and collapse",
                        PageType = typeof(TreeViewPage)
                    },
                    new NavigationItem
                    {
                        Header = "TreeDataGrid",
                        Description = "A tree with columns that scrolls smoothly through thousands of rows",
                        PageType = typeof(TreeDataGridPage)
                    },
                    new NavigationItem
                    {
                        Header = "StickyRows",
                        Description = "Shows the parents of the visible rows while a tree scrolls",
                        PageType = typeof(StickyRowsPage)
                    },
                    new NavigationItem
                    {
                        Header = "VirtualizingItemsControl",
                        Description = "A long list that creates only the visible items",
                        PageType = typeof(VirtualizingItemsControlPage)
                    }
                ]
            },
            new NavigationItem
            {
                Header = "Date and time",
                Description = "Pick dates and times from calendars and pickers",
                PageType = typeof(CategoryPage),
                Icon = Symbol.CalendarLtr,
                Children =
                [
                    new NavigationItem
                    {
                        Header = "Calendar",
                        Description = "A month view for picking one date or a range of dates",
                        PageType = typeof(CalendarPage)
                    },
                    new NavigationItem
                    {
                        Header = "CalendarDatePicker",
                        Description = "A text box for a date, with a calendar that drops down",
                        PageType = typeof(CalendarDatePickerPage)
                    },
                    new NavigationItem
                    {
                        Header = "DatePicker",
                        Description = "Selects a day, a month, and a year from scrolling lists",
                        PageType = typeof(DatePickerPage)
                    },
                    new NavigationItem
                    {
                        Header = "TimePicker",
                        Description = "Selects an hour and a minute from scrolling lists",
                        PageType = typeof(TimePickerPage)
                    }
                ]
            },
            new NavigationItem
            {
                Header = "Layout",
                Description = "Borders, cards, expanders, and split views that group and arrange content",
                PageType = typeof(CategoryPage),
                Icon = Symbol.LayoutColumnTwoSplitRight,
                Children =
                [
                    new NavigationItem
                    {
                        Header = "Border",
                        Description = "Draws a background and an outline around its content",
                        PageType = typeof(BorderPage)
                    },
                    new NavigationItem
                    {
                        Header = "Card",
                        Description = "A surface that groups related content",
                        PageType = typeof(CardPage)
                    },
                    new NavigationItem
                    {
                        Header = "Expander",
                        Description = "A header that shows or hides its content",
                        PageType = typeof(ExpanderPage)
                    },
                    new NavigationItem
                    {
                        Header = "GridSplitter",
                        Description = "A bar that resizes the rows or columns of a grid",
                        PageType = typeof(GridSplitterPage)
                    },
                    new NavigationItem
                    {
                        Header = "GroupBox",
                        Description = "A card with a header around a group of related controls",
                        PageType = typeof(GroupBoxPage)
                    },
                    new NavigationItem
                    {
                        Header = "PropertySizer",
                        Description = "A bar that changes a width or a height",
                        PageType = typeof(PropertySizerPage)
                    },
                    new NavigationItem
                    {
                        Header = "Separator",
                        Description = "A thin line between groups of content",
                        PageType = typeof(SeparatorPage)
                    },
                    new NavigationItem
                    {
                        Header = "SettingsCard",
                        Description = "A card for one setting, with a header, a description, and a control",
                        PageType = typeof(SettingsCardPage)
                    },
                    new NavigationItem
                    {
                        Header = "SettingsExpander",
                        Description = "A settings card that expands to show related settings",
                        PageType = typeof(SettingsExpanderPage)
                    },
                    new NavigationItem
                    {
                        Header = "SettingsGroup",
                        Description = "Related settings on one surface, under a common header",
                        PageType = typeof(SettingsGroupPage)
                    },
                    new NavigationItem
                    {
                        Header = "SplitView",
                        Description = "A pane next to the content that opens, closes, or shrinks to icons",
                        PageType = typeof(SplitViewPage)
                    },
                    new NavigationItem
                    {
                        Header = "StickyDecorator",
                        Description = "Shows the heading of a section while the section scrolls",
                        PageType = typeof(StickyDecoratorPage)
                    },
                    new NavigationItem
                    {
                        Header = "Viewbox",
                        Description = "Scales its content up or down to fill the space",
                        PageType = typeof(ViewboxPage)
                    },
                    new NavigationItem
                    {
                        Header = "Window",
                        Description = "A window with Mica, acrylic, or blur behind its content",
                        PageType = typeof(WindowPage)
                    }
                ]
            },
            new NavigationItem
            {
                Header = "Panels",
                Description = "Arrange controls in rows, columns, grids, and exact positions",
                PageType = typeof(CategoryPage),
                Icon = Symbol.LayoutCellFour,
                Children =
                [
                    new NavigationItem
                    {
                        Header = "AdaptiveGrid",
                        Description = "Fills its width with as many equal columns as fit",
                        PageType = typeof(AdaptiveGridPage)
                    },
                    new NavigationItem
                    {
                        Header = "AlternatingPanel",
                        Description = "Stacks rows and shades every second one",
                        PageType = typeof(AlternatingPanelPage)
                    },
                    new NavigationItem
                    {
                        Header = "Canvas",
                        Description = "Places each item at an exact position in pixels",
                        PageType = typeof(CanvasPage)
                    },
                    new NavigationItem
                    {
                        Header = "DockPanel",
                        Description = "Sticks items to the edges and fills the middle with the last one",
                        PageType = typeof(DockPanelPage)
                    },
                    new NavigationItem
                    {
                        Header = "EqualPanel",
                        Description = "Lines up items in a row or a column and gives them all one size",
                        PageType = typeof(EqualPanelPage)
                    },
                    new NavigationItem
                    {
                        Header = "Grid",
                        Description = "Places items in rows and columns",
                        PageType = typeof(GridPage)
                    },
                    new NavigationItem
                    {
                        Header = "ItemsStackPanel",
                        Description = "Shows the header of the current group at the top of a long list",
                        PageType = typeof(ItemsStackPanelPage)
                    },
                    new NavigationItem
                    {
                        Header = "RelativePanel",
                        Description = "Places each item next to another item or to an edge of the panel",
                        PageType = typeof(RelativePanelPage)
                    },
                    new NavigationItem
                    {
                        Header = "StackPanel",
                        Description = "Puts items one after another in a row or a column",
                        PageType = typeof(StackPanelPage)
                    },
                    new NavigationItem
                    {
                        Header = "UniformGrid",
                        Description = "Gives every item a cell of the same size",
                        PageType = typeof(UniformGridPage)
                    },
                    new NavigationItem
                    {
                        Header = "VirtualizingWrapPanel",
                        Description = "Wraps a long list of items and creates only the visible ones",
                        PageType = typeof(VirtualizingWrapPanelPage)
                    },
                    new NavigationItem
                    {
                        Header = "WrapPanel",
                        Description = "Fills a line with items and wraps the rest to the next line",
                        PageType = typeof(WrapPanelPage)
                    }
                ]
            },
            new NavigationItem
            {
                Header = "Scrolling",
                Description = "Scroll through content that is larger than the screen and page through it",
                PageType = typeof(CategoryPage),
                Icon = Symbol.ArrowBidirectionalUpDown,
                Children =
                [
                    new NavigationItem
                    {
                        Header = "PipsPager",
                        Description = "A row of dots that shows the current page and moves to another",
                        PageType = typeof(PipsPagerPage)
                    },
                    new NavigationItem
                    {
                        Header = "RefreshContainer",
                        Description = "Loads new items with a pull of the list",
                        PageType = typeof(RefreshContainerPage)
                    },
                    new NavigationItem
                    {
                        Header = "ScrollViewer",
                        Description = "Scrolls content that is larger than the space it has",
                        PageType = typeof(ScrollViewerPage)
                    }
                ]
            },
            new NavigationItem
            {
                Header = "Media",
                Description = "Show images, icons, and drawings of values and shapes",
                PageType = typeof(CategoryPage),
                Icon = Symbol.Image,
                Children =
                [
                    new NavigationItem
                    {
                        Header = "Image",
                        Description = "Shows a picture and scales it to fit the space",
                        PageType = typeof(ImagePage)
                    },
                    new NavigationItem
                    {
                        Header = "FontIcon",
                        Description = "Draws a glyph of an icon font by its character code",
                        PageType = typeof(FontIconPage)
                    },
                    new NavigationItem
                    {
                        Header = "ImageIcon",
                        Description = "Draws a picture as an icon in its own colors",
                        PageType = typeof(ImageIconPage)
                    },
                    new NavigationItem
                    {
                        Header = "PathIcon",
                        Description = "Draws a custom mark from vector geometry",
                        PageType = typeof(PathIconPage)
                    },
                    new NavigationItem
                    {
                        Header = "DirectionView",
                        Description = "Draws a direction as an arrow in a coordinate system",
                        PageType = typeof(DirectionViewPage)
                    },
                    new NavigationItem
                    {
                        Header = "GeometryView",
                        Description = "Draws a box, a mesh, a solid, a curve, or a point from above",
                        PageType = typeof(GeometryViewPage)
                    },
                    new NavigationItem
                    {
                        Header = "MaterialLayersView",
                        Description = "Draws a cross section through layers of materials",
                        PageType = typeof(MaterialLayersViewPage)
                    },
                    new NavigationItem
                    {
                        Header = "OutlineView",
                        Description = "Draws an outline with its openings and the direction of each segment",
                        PageType = typeof(OutlineViewPage)
                    },
                    new NavigationItem
                    {
                        Header = "PointView",
                        Description = "Draws a point with its coordinates in a coordinate system",
                        PageType = typeof(PointViewPage)
                    },
                    new NavigationItem
                    {
                        Header = "SheetView",
                        Description = "Draws a sheet and its viewports to scale",
                        PageType = typeof(SheetViewPage)
                    }
                ]
            },
            new NavigationItem
            {
                Header = "Dialogs and flyouts",
                Description = "Show messages and extra content on top of the page",
                PageType = typeof(CategoryPage),
                Icon = Symbol.Chat,
                Children =
                [
                    new NavigationItem
                    {
                        Header = "ContentDialog",
                        Description = "A dialog that covers the window until it's closed",
                        PageType = typeof(ContentDialogPage)
                    },
                    new NavigationItem
                    {
                        Header = "NotificationCard",
                        Description = "Short messages that pop up in a corner of the window",
                        PageType = typeof(NotificationCardPage)
                    },
                    new NavigationItem
                    {
                        Header = "Flyout",
                        Description = "A pop-up that closes with a click outside it",
                        PageType = typeof(FlyoutPage)
                    }
                ]
            },
            new NavigationItem
            {
                Header = "Navigation",
                Description = "Move between pages and see the path to the current one",
                PageType = typeof(CategoryPage),
                Icon = Symbol.LineHorizontal3,
                Children =
                [
                    new NavigationItem
                    {
                        Header = "BreadcrumbBar",
                        Description = "Shows the path to the current page and opens any step of it",
                        PageType = typeof(BreadcrumbBarPage)
                    },
                    new NavigationItem
                    {
                        Header = "Carousel",
                        Description = "Shows one item at a time and slides to the next",
                        PageType = typeof(CarouselPage)
                    },
                    new NavigationItem
                    {
                        Header = "CarouselPage",
                        Description = "Shows one page at a time, like the steps of a tour",
                        PageType = typeof(CarouselPagePage)
                    },
                    new NavigationItem
                    {
                        Header = "ContentPage",
                        Description = "A page with one piece of content and optional command bars",
                        PageType = typeof(ContentPagePage)
                    },
                    new NavigationItem
                    {
                        Header = "DrawerPage",
                        Description = "A page with a menu in a drawer that opens from the side",
                        PageType = typeof(DrawerPagePage)
                    },
                    new NavigationItem
                    {
                        Header = "NavigationAnchor",
                        Description = "A section header that opens the whole section",
                        PageType = typeof(NavigationAnchorPage)
                    },
                    new NavigationItem
                    {
                        Header = "NavigationMenu",
                        Description = "The menu of an app, with sections that fold into a strip of icons",
                        PageType = typeof(NavigationMenuPage)
                    },
                    new NavigationItem
                    {
                        Header = "NavigationPage",
                        Description = "A stack of pages with a back button and a navigation bar",
                        PageType = typeof(NavigationPagePage)
                    },
                    new NavigationItem
                    {
                        Header = "TabbedPage",
                        Description = "A page with a tab for each of its pages",
                        PageType = typeof(TabbedPagePage)
                    },
                    new NavigationItem
                    {
                        Header = "TabControl",
                        Description = "Switches between several views with tabs",
                        PageType = typeof(TabControlPage)
                    },
                    new NavigationItem
                    {
                        Header = "TabStrip",
                        Description = "A row of tabs for content anywhere on the page",
                        PageType = typeof(TabStripPage)
                    },
                    new NavigationItem
                    {
                        Header = "TransitioningContentControl",
                        Description = "Animates the change from one piece of content to the next",
                        PageType = typeof(TransitioningContentControlPage)
                    }
                ]
            },
            new NavigationItem
            {
                Header = "Menus and toolbars",
                Description = "Show commands in menu bars, toolbars, and pop-up menus",
                PageType = typeof(CategoryPage),
                Icon = Symbol.WindowHeaderHorizontal,
                Children =
                [
                    new NavigationItem
                    {
                        Header = "CommandBar",
                        Description = "A toolbar of commands, with more commands in an overflow menu",
                        PageType = typeof(CommandBarPage)
                    },
                    new NavigationItem
                    {
                        Header = "ContextMenu",
                        Description = "A menu of commands that opens with a right-click",
                        PageType = typeof(ContextMenuPage)
                    },
                    new NavigationItem
                    {
                        Header = "Menu",
                        Description = "A menu bar with drop-down menus of commands",
                        PageType = typeof(MenuPage)
                    },
                    new NavigationItem
                    {
                        Header = "MenuFlyout",
                        Description = "A pop-up menu of commands next to the control that opens it",
                        PageType = typeof(MenuFlyoutPage)
                    },
                    new NavigationItem
                    {
                        Header = "SearchToolbar",
                        Description = "A toolbar with a search that becomes a button when space is tight",
                        PageType = typeof(SearchToolbarPage)
                    }
                ]
            },
            new NavigationItem
            {
                Header = "Text",
                Description = "Show, label, and enter text and numbers",
                PageType = typeof(CategoryPage),
                Icon = Symbol.TextFont,
                Children =
                [
                    new NavigationItem
                    {
                        Header = "AutoCompleteBox",
                        Description = "A text box that suggests items that match the typed text",
                        PageType = typeof(AutoCompleteBoxPage)
                    },
                    new NavigationItem
                    {
                        Header = "KeyVisual",
                        Description = "A key of a shortcut, drawn as on a keyboard",
                        PageType = typeof(KeyVisualPage)
                    },
                    new NavigationItem
                    {
                        Header = "Label",
                        Description = "A caption for a control, with an access key that focuses it",
                        PageType = typeof(LabelPage)
                    },
                    new NavigationItem
                    {
                        Header = "MarkdownView",
                        Description = "Renders a Markdown text in the style of GitHub",
                        PageType = typeof(MarkdownViewPage)
                    },
                    new NavigationItem
                    {
                        Header = "NumericUpDown",
                        Description = "A box for a number, with buttons to step it up or down",
                        PageType = typeof(NumericUpDownPage)
                    },
                    new NavigationItem
                    {
                        Header = "PasswordBox",
                        Description = "A text box that hides the typed password",
                        PageType = typeof(PasswordBoxPage)
                    },
                    new NavigationItem
                    {
                        Header = "TextBlock",
                        Description = "Shows read-only text in any style of the type ramp",
                        PageType = typeof(TextBlockPage)
                    },
                    new NavigationItem
                    {
                        Header = "TextBox",
                        Description = "A box for typing text, with a placeholder and a clear button",
                        PageType = typeof(TextBoxPage)
                    }
                ]
            },
            new NavigationItem
            {
                Header = "Status and info",
                Description = "Show progress, status messages, counts, and tips",
                PageType = typeof(CategoryPage),
                Icon = Symbol.HourglassHalf,
                Children =
                [
                    new NavigationItem
                    {
                        Header = "Badge",
                        Description = "A small label with a short text, like the value of a property",
                        PageType = typeof(BadgePage)
                    },
                    new NavigationItem
                    {
                        Header = "ColorSwatch",
                        Description = "A small sample of a color, a translucent color, or a missing color",
                        PageType = typeof(ColorSwatchPage)
                    },
                    new NavigationItem
                    {
                        Header = "EmptyState",
                        Description = "A message for an empty page, with a hint about the next step",
                        PageType = typeof(EmptyStatePage)
                    },
                    new NavigationItem
                    {
                        Header = "InfoBadge",
                        Description = "A small dot, icon, or number that draws attention to an item",
                        PageType = typeof(InfoBadgePage)
                    },
                    new NavigationItem
                    {
                        Header = "InfoBar",
                        Description = "A message bar that reports the status of the app or a page",
                        PageType = typeof(InfoBarPage)
                    },
                    new NavigationItem
                    {
                        Header = "ProgressBar",
                        Description = "Shows how far a task has come, or that it is still running",
                        PageType = typeof(ProgressBarPage)
                    },
                    new NavigationItem
                    {
                        Header = "ProgressRing",
                        Description = "A ring that fills as a task progresses or spins while it runs",
                        PageType = typeof(ProgressRingPage)
                    },
                    new NavigationItem
                    {
                        Header = "Skeleton",
                        Description = "A gray bar that pulses while a value loads",
                        PageType = typeof(SkeletonPage)
                    },
                    new NavigationItem
                    {
                        Header = "ToolTip",
                        Description = "A short text that appears over a control and explains it",
                        PageType = typeof(ToolTipPage)
                    },
                    new NavigationItem
                    {
                        Header = "ValueTemplates",
                        Description = "Data templates for a number, a color, a link, a missing value, and an error in a list of properties",
                        PageType = typeof(ValueTemplatesPage)
                    }
                ]
            }
        ];
    }

    /// <summary>
    ///     Opens the home page.
    /// </summary>
    /// <returns>A task that represents the asynchronous navigation operation.</returns>
    /// <exception cref="InvalidOperationException">No top-level entry of <see cref="MenuItems" /> opens <see cref="HomePage" />.</exception>
    public Task ShowHomePageAsync()
    {
        return _navigationService.SetRootAsync(MenuItems.First(item => item.PageType == HomePage));
    }

    partial void OnSelectedMenuItemChanged(NavigationItem? value)
    {
        if (value?.PageType is not null && value != _navigationService.CurrentItem)
        {
            OpenMenuItemCommand.Execute(value);
        }
    }

    partial void OnSearchSelectionChanged(NavigationItem? value)
    {
        if (value is null)
        {
            return;
        }

        SelectedMenuItem = value;
        SearchSelection = null;
    }

    private void OnNavigationServiceNavigated(object? sender, EventArgs eventArgs)
    {
        Breadcrumbs = _navigationService.Breadcrumbs;
        IsPageHeaderVisible = Breadcrumbs.Count > 0 && _navigationService.CurrentItem?.PageType != HomePage;
        SelectedMenuItem = _navigationService.CurrentItem;
    }

    /// <summary>
    ///     Opens the page of a menu entry.
    /// </summary>
    /// <remarks>
    ///     If the page fails to open or the navigation page cancels the navigation, the menu selects the entry of the visible page again.
    ///     An exception propagates.
    /// </remarks>
    [RelayCommand]
    private async Task OpenMenuItemAsync(NavigationItem item)
    {
        try
        {
            await _navigationService.SetRootAsync(item);
        }
        finally
        {
            SelectedMenuItem = _navigationService.CurrentItem;
        }
    }

    [RelayCommand]
    private Task GoToBreadcrumbAsync(NavigationBreadcrumb breadcrumb)
    {
        return _navigationService.GoToAsync(breadcrumb);
    }
}
