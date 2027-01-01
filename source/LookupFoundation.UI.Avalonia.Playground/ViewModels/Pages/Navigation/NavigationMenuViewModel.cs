using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using Humanizer;
using LookupFoundation.UI.Avalonia.Icons;
using LookupFoundation.UI.Avalonia.Navigation;
using LookupFoundation.UI.Avalonia.Playground.Markup;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Navigation;

/// <summary>
///     Represents the view model of the navigation menu page: the sections of each example, the options of the first example, and the XAML of the examples.
/// </summary>
[UsedImplicitly]
public sealed partial class NavigationMenuViewModel : ObservableObject
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="NavigationMenuViewModel" /> class.
    /// </summary>
    public NavigationMenuViewModel()
    {
        SelectedSection = Sections[0];
        SelectedFooterExampleSection = FooterSections[0];
        SelectedCategoryExampleSection = Categories[1].Children[0];
    }

    /// <summary>
    ///     Gets the XAML of the example with sections at the bottom.
    /// </summary>
    public static string FooterXaml { get; } = WriteDrawer(DrawerLayoutBehavior.CompactInline, isOpen: true,
    [
        ("ItemsSource", "{Binding Sections}"),
        ("FooterItemsSource", "{Binding FooterSections}"),
        ("SelectedItem", "{Binding SelectedSection}")
    ]);

    /// <summary>
    ///     Gets the XAML of the example with categories.
    /// </summary>
    public static string CategoryXaml { get; } = WriteDrawer(DrawerLayoutBehavior.CompactInline, isOpen: true, [("ItemsSource", "{Binding Categories}"), ("SelectedItem", "{Binding SelectedSection}")]);

    /// <summary>
    ///     Gets the XAML of the example with badges.
    /// </summary>
    public static string BadgeXaml { get; } = XamlSnippet.WriteElement("ui:NavigationItem", [("Header", "Mail"), ("Icon", "{x:Static ui:Symbol.Mail}")],
        XamlSnippet.WriteElement("ui:NavigationItem.InfoBadge", [],
            XamlSnippet.WriteElement("ui:InfoBadge", [("AutomationProperties.Name", "{Binding UnreadText}"), ("Value", "{Binding UnreadCount}"), ("IsVisible", "{Binding !!UnreadCount}")])));

    /// <summary>
    ///     Gets the layouts of the drawer in the first example.
    /// </summary>
    public IReadOnlyList<DrawerLayoutBehavior> LayoutBehaviors { get; } = [DrawerLayoutBehavior.CompactInline, DrawerLayoutBehavior.CompactOverlay, DrawerLayoutBehavior.Split, DrawerLayoutBehavior.Overlay];

    /// <summary>
    ///     Gets the sections of the first example.
    /// </summary>
    public IReadOnlyList<NavigationItem> Sections { get; } = [CreateSection("Home", Symbol.Home), CreateSection("Mail", Symbol.Mail), CreateSection("Calendar", Symbol.Calendar)];

    /// <summary>
    ///     Gets the sections that scroll in the example with sections at the bottom.
    /// </summary>
    public IReadOnlyList<NavigationItem> ScrolledSections { get; } =
    [
        CreateSection("Home", Symbol.Home),
        CreateSection("Mail", Symbol.Mail),
        CreateSection("Calendar", Symbol.Calendar),
        CreateSection("People", Symbol.People),
        CreateSection("Documents", Symbol.Document),
        CreateSection("Photos", Symbol.Image)
    ];

    /// <summary>
    ///     Gets the sections at the bottom of the menu.
    /// </summary>
    public IReadOnlyList<NavigationItem> FooterSections { get; } = [CreateSection("Settings", Symbol.Settings)];

    /// <summary>
    ///     Gets the sections and the categories of the example with categories.
    /// </summary>
    public IReadOnlyList<NavigationItem> Categories { get; } =
    [
        CreateSection("Home", Symbol.Home),
        CreateCategory("Documents", Symbol.Document, ["Reports", "Contracts"]),
        CreateCategory("Photos", Symbol.Image, ["Albums", "Favorites"])
    ];

    /// <summary>
    ///     Gets or sets how the drawer of the first example shares the space with the content.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(MenuXaml))]
    public partial DrawerLayoutBehavior LayoutBehavior { get; set; } = DrawerLayoutBehavior.CompactInline;

    /// <summary>
    ///     Gets or sets a value indicating whether the drawer of the first example is open.
    /// </summary>
    /// <remarks>The menu closes a drawer over the content when a person opens a section. The drawer then writes the value back.</remarks>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(MenuXaml))]
    public partial bool IsOpen { get; set; } = true;

    /// <summary>
    ///     Gets or sets the open section of the first example.
    /// </summary>
    [ObservableProperty]
    public partial NavigationItem? SelectedSection { get; set; }

    /// <summary>
    ///     Gets or sets the open section of the example with sections at the bottom.
    /// </summary>
    [ObservableProperty]
    public partial NavigationItem? SelectedFooterExampleSection { get; set; }

    /// <summary>
    ///     Gets or sets the open section of the example with categories.
    /// </summary>
    [ObservableProperty]
    public partial NavigationItem? SelectedCategoryExampleSection { get; set; }

    /// <summary>
    ///     Gets or sets a value indicating whether the drawer of the example with badges is open.
    /// </summary>
    [ObservableProperty]
    public partial bool IsBadgeExampleOpen { get; set; } = true;

    /// <summary>
    ///     Gets or sets the number of unread messages, which the badge of the mail section shows.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(UnreadText))]
    public partial int UnreadCount { get; set; } = 3;

    /// <summary>
    ///     Gets or sets a value indicating whether an update is available, which the badge of the last section shows.
    /// </summary>
    [ObservableProperty]
    public partial bool HasUpdate { get; set; } = true;

    /// <summary>
    ///     Gets the text that a screen reader announces for the badge of the mail section.
    /// </summary>
    public string UnreadText => "unread message".ToQuantity(UnreadCount);

    /// <summary>
    ///     Gets the XAML of the first example with the current options.
    /// </summary>
    public string MenuXaml => WriteDrawer(LayoutBehavior, IsOpen, [("ItemsSource", "{Binding Sections}"), ("SelectedItem", "{Binding SelectedSection}")]);

    /// <summary>
    ///     Writes a drawer page with a navigation menu.
    /// </summary>
    /// <param name="layoutBehavior">The layout of the drawer.</param>
    /// <param name="isOpen">A value indicating whether the drawer is open.</param>
    /// <param name="menuAttributes">The attributes of the menu.</param>
    /// <returns>The XAML of the drawer page.</returns>
    private static string WriteDrawer(DrawerLayoutBehavior layoutBehavior, bool isOpen, (string Name, string? Value)[] menuAttributes)
    {
        return XamlSnippet.WriteElement("DrawerPage",
            [
                XamlSnippet.Attribute("DrawerLayoutBehavior", layoutBehavior, DrawerLayoutBehavior.Overlay),
                XamlSnippet.Attribute("IsOpen", isOpen, defaultValue: false)
            ],
            XamlSnippet.WriteElement("DrawerPage.Drawer", [], XamlSnippet.WriteElement("ui:NavigationMenu", menuAttributes)),
            XamlSnippet.WriteElement("ContentPage", [("Header", "{Binding SelectedSection.Header}")]));
    }

    private static NavigationItem CreateSection(string header, Symbol icon)
    {
        return new NavigationItem { Header = header, Icon = icon, PageType = typeof(ContentPage) };
    }

    private static NavigationItem CreateCategory(string header, Symbol icon, IEnumerable<string> sections)
    {
        return new NavigationItem
        {
            Header = header,
            Icon = icon,
            Children = sections.Select(section => new NavigationItem { Header = section, PageType = typeof(ContentPage) }).ToList()
        };
    }
}
