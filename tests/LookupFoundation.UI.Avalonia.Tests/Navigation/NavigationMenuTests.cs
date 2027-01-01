using System.Collections.ObjectModel;
using System.Reflection;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using CommunityToolkit.Mvvm.ComponentModel;
using LookupFoundation.UI.Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Navigation;
using TUnit.Assertions.Enums;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Navigation;

[TestExecutor<HeadlessTestExecutor>]
public sealed partial class NavigationMenuTests
{
    [Test]
    public async Task ItemsSource_ExpandedCategory_ListsItsChildren()
    {
        // Arrange
        var menu = MenuTree.Create();
        using var menuWindow = NavigationMenuWindow.Show(menu.Items, DrawerLayoutBehavior.CompactInline, isOpen: true);

        // Act
        menu.Category.IsExpanded = true;
        Dispatcher.UIThread.RunJobs();

        // Assert
        await Assert.That(menuWindow.VisibleHeaders).IsEquivalentTo(["Home", "Category", "First child", "Second child"], CollectionOrdering.Matching);
    }

    [Test]
    public async Task SelectedItem_NestedPage_ExpandsItsCategory()
    {
        // Arrange
        var menu = MenuTree.Create();
        using var menuWindow = NavigationMenuWindow.Show(menu.Items, DrawerLayoutBehavior.CompactInline, isOpen: true);

        // Act
        menuWindow.Menu.SelectedItem = menu.SecondChild;
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(menu.Category.IsExpanded).IsTrue();
            await Assert.That(menuWindow.ItemsList.SelectedItem).IsSameReferenceAs(menu.SecondChild);
        }
    }

    [Test]
    public async Task IsCompact_NestedSelection_HighlightsTheCategory()
    {
        // Arrange
        var menu = MenuTree.Create();
        using var menuWindow = NavigationMenuWindow.Show(menu.Items, DrawerLayoutBehavior.CompactInline, isOpen: true);
        menuWindow.Menu.SelectedItem = menu.SecondChild;
        Dispatcher.UIThread.RunJobs();

        // Act
        menuWindow.Drawer.IsOpen = false;
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(menuWindow.Menu.IsCompact).IsTrue();
            await Assert.That(menuWindow.VisibleHeaders).IsEquivalentTo(["Home", "Category"], CollectionOrdering.Matching);
            await Assert.That(menuWindow.ItemsList.SelectedItem).IsSameReferenceAs(menu.Category);
        }
    }

    [Test]
    public async Task IsCompact_PaneCollapsed_KeepsTheIconColumn()
    {
        // Arrange
        var menu = MenuTree.Create();
        using var menuWindow = NavigationMenuWindow.Show(menu.Items, DrawerLayoutBehavior.CompactInline, isOpen: true);
        var expandedIconCenter = menuWindow.FindIconCenter(menu.Home);

        // Act
        menuWindow.Drawer.IsOpen = false;
        Dispatcher.UIThread.RunJobs();
        var compactIconCenter = menuWindow.FindIconCenter(menu.Home);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(compactIconCenter).IsEqualTo(expandedIconCenter);
            await Assert.That(compactIconCenter).IsEqualTo(menuWindow.Drawer.CompactDrawerLength / 2)
                .Because("the icon is centered on the compact rail");
        }
    }

    [Test]
    public async Task Invoke_PageInNarrowWindow_ClosesThePane()
    {
        // Arrange
        var menu = MenuTree.Create();
        using var menuWindow = NavigationMenuWindow.Show(menu.Items, DrawerLayoutBehavior.CompactInline, isOpen: true, windowWidth: 600);
        menuWindow.Drawer.IsOpen = true;
        Dispatcher.UIThread.RunJobs();

        // Act
        menuWindow.ItemsList.SelectedItem = menu.Home;
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(menuWindow.Menu.SelectedItem).IsSameReferenceAs(menu.Home);
            await Assert.That(menuWindow.Drawer.IsOpen).IsFalse();
        }
    }

    [Test]
    [Arguments(DrawerLayoutBehavior.CompactInline, DrawerLayoutBehavior.CompactOverlay, false)]
    [Arguments(DrawerLayoutBehavior.CompactOverlay, DrawerLayoutBehavior.CompactInline, true)]
    public async Task DrawerLayoutBehavior_Changed_OpensOnlyASideBySidePane(DrawerLayoutBehavior initial, DrawerLayoutBehavior changed, bool expectedIsOpen)
    {
        // Arrange
        var menu = MenuTree.Create();
        using var menuWindow = NavigationMenuWindow.Show(menu.Items, initial, !expectedIsOpen);

        // Act
        menuWindow.Drawer.DrawerLayoutBehavior = changed;
        Dispatcher.UIThread.RunJobs();

        // Assert
        await Assert.That(menuWindow.Drawer.IsOpen).IsEqualTo(expectedIsOpen);
    }

    [Test]
    public async Task Click_CategoryWithoutPage_TogglesTheCategoryAndKeepsTheSelection()
    {
        // Arrange
        var menu = MenuTree.Create();
        using var menuWindow = NavigationMenuWindow.Show(menu.Items, DrawerLayoutBehavior.CompactInline, isOpen: true);
        menuWindow.Menu.SelectedItem = menu.Home;
        Dispatcher.UIThread.RunJobs();

        // Act
        menuWindow.Click(menu.Category);
        var expandedAfterFirstClick = menu.Category.IsExpanded;
        menuWindow.Click(menu.Category);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(expandedAfterFirstClick).IsTrue();
            await Assert.That(menu.Category.IsExpanded).IsFalse();
            await Assert.That(menuWindow.Menu.SelectedItem).IsSameReferenceAs(menu.Home);
            await Assert.That(menuWindow.ItemsList.SelectedItem).IsSameReferenceAs(menu.Home);
        }
    }

    [Test]
    public async Task Click_CategoryWithPage_OpensThePageAndTogglesTheCategory()
    {
        // Arrange
        var menu = MenuTree.Create(categoryPage: typeof(Canvas));
        using var menuWindow = NavigationMenuWindow.Show(menu.Items, DrawerLayoutBehavior.CompactInline, isOpen: true);

        // Act
        menuWindow.Click(menu.Category);
        var expandedAfterFirstClick = menu.Category.IsExpanded;
        menuWindow.Click(menu.Category);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(menuWindow.Menu.SelectedItem).IsSameReferenceAs(menu.Category);
            await Assert.That(expandedAfterFirstClick).IsTrue();
            await Assert.That(menu.Category.IsExpanded).IsFalse().Because("a second click on the selected category collapses it");
        }
    }

    [Test]
    public async Task Click_CategoryOnCompactRail_OpensThePaneWithTheCategoryExpanded()
    {
        // Arrange
        var menu = MenuTree.Create();
        using var menuWindow = NavigationMenuWindow.Show(menu.Items, DrawerLayoutBehavior.CompactInline, isOpen: false);

        // Act
        menuWindow.Click(menu.Category);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(menuWindow.Drawer.IsOpen).IsTrue();
            await Assert.That(menu.Category.IsExpanded).IsTrue();
        }
    }

    [Test]
    [Arguments(Key.Enter)]
    [Arguments(Key.Space)]
    public async Task KeyDown_EnterOrSpaceOnAFocusedCategory_TogglesTheCategoryAndKeepsTheSelection(Key key)
    {
        // Arrange
        var menu = MenuTree.Create();
        using var menuWindow = NavigationMenuWindow.Show(menu.Items, DrawerLayoutBehavior.CompactInline, isOpen: true);
        menuWindow.Menu.SelectedItem = menu.Home;
        Dispatcher.UIThread.RunJobs();

        // Act
        menuWindow.Focus(menu.Category);
        menuWindow.Press(key);
        var expandedAfterFirstPress = menu.Category.IsExpanded;
        menuWindow.Focus(menu.Category);
        menuWindow.Press(key);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(expandedAfterFirstPress).IsTrue();
            await Assert.That(menu.Category.IsExpanded).IsFalse();
            await Assert.That(menuWindow.Menu.SelectedItem).IsSameReferenceAs(menu.Home);
        }
    }

    [Test]
    public async Task ItemsSource_Replaced_StopsObservingEveryOldItem()
    {
        // Arrange
        var nestedPage = new NavigationItem { Header = "Nested page", PageType = typeof(Border) };
        var nestedCategory = new NavigationItem { Header = "Nested category", Children = [nestedPage] };
        var oldCategory = new NavigationItem { Header = "Old category", Children = [nestedCategory] };
        var newMenu = MenuTree.Create();
        using var menuWindow = NavigationMenuWindow.Show([oldCategory], DrawerLayoutBehavior.CompactInline, isOpen: true);
        var menu = menuWindow.Menu;
        var isObservedBeforeTheReplacement = IsObservedByAMenu(nestedCategory);

        // Act
        menu.ItemsSource = newMenu.Items;
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(isObservedBeforeTheReplacement).IsTrue();
            await Assert.That(oldCategory.EnumerateTree().Where(IsObservedByAMenu)).IsEmpty();
            await Assert.That(newMenu.Category.EnumerateTree().All(IsObservedByAMenu)).IsTrue();
        }
    }

    [Test]
    public async Task ItemsSource_MenuLeavesTheWindow_StopsObservingEveryItem()
    {
        // Arrange
        var menu = MenuTree.Create();
        var settings = new NavigationItem { Header = "Settings", PageType = typeof(Button) };
        using var menuWindow = NavigationMenuWindow.Show(menu.Items, DrawerLayoutBehavior.CompactInline, isOpen: true, footerItems: [settings]);
        NavigationItem[] items = [.. menu.Category.EnumerateTree(), settings];
        var isObservedInTheWindow = items.All(IsObservedByAMenu);

        // Act
        menuWindow.Drawer.Drawer = null;
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(isObservedInTheWindow).IsTrue();
            await Assert.That(items.Where(IsObservedByAMenu)).IsEmpty().Because("the menu of a closed window observes no entry");
        }
    }

    [Test]
    public async Task ItemsSource_CollectionChanges_ListsTheNewEntries()
    {
        // Arrange
        var menu = MenuTree.Create();
        var items = new ObservableCollection<NavigationItem>(menu.Items);
        using var menuWindow = NavigationMenuWindow.Show(items, DrawerLayoutBehavior.CompactInline, isOpen: true);

        // Act
        items.Add(new NavigationItem { Header = "Reports" });
        items.Move(oldIndex: 0, newIndex: 2);
        Dispatcher.UIThread.RunJobs();

        // Assert
        await Assert.That(menuWindow.VisibleHeaders).IsEquivalentTo(["Category", "Reports", "Home"], CollectionOrdering.Matching);
    }

    [Test]
    public async Task FooterItemsSource_MenuHigherThanTheWindow_StaysInViewWhileTheEntriesScroll()
    {
        // Arrange
        var items = Enumerable.Range(1, 40).Select(number => new NavigationItem { Header = $"Section {number}", PageType = typeof(Panel) }).ToList();
        var settings = new NavigationItem { Header = "Settings", PageType = typeof(Button) };
        using var menuWindow = NavigationMenuWindow.Show(items, DrawerLayoutBehavior.CompactInline, isOpen: true, footerItems: [settings]);
        var footerBeforeTheScroll = menuWindow.FindBounds(settings);

        // Act
        menuWindow.ItemsList.ScrollIntoView(items[^1]);
        Dispatcher.UIThread.RunJobs();

        // Assert
        var lastEntry = menuWindow.FindBounds(items[^1]);
        var footer = menuWindow.FindBounds(settings);
        using (Assert.Multiple())
        {
            await Assert.That(footer).IsEqualTo(footerBeforeTheScroll);
            await Assert.That(footer.Bottom).IsLessThanOrEqualTo(menuWindow.Drawer.Bounds.Height);
            await Assert.That(lastEntry.Bottom).IsLessThanOrEqualTo(footer.Top).Because("the footer doesn't cover the last entry");
        }
    }

    [Test]
    public async Task FooterItemsSource_WithoutEntries_LeavesTheWholeHeightToTheItems()
    {
        // Arrange
        var menu = MenuTree.Create();

        // Act
        using var menuWindow = NavigationMenuWindow.Show(menu.Items, DrawerLayoutBehavior.CompactInline, isOpen: true);

        // Assert
        await Assert.That(menuWindow.ItemsList.Bounds.Height).IsEqualTo(menuWindow.Menu.Bounds.Height);
    }

    [Test]
    public async Task Click_EntriesOfBothLists_SelectsOneEntryAtATime()
    {
        // Arrange
        var menu = MenuTree.Create();
        var settings = new NavigationItem { Header = "Settings", PageType = typeof(Button) };
        using var menuWindow = NavigationMenuWindow.Show(menu.Items, DrawerLayoutBehavior.CompactInline, isOpen: true, footerItems: [settings]);

        // Act
        menuWindow.Click(menu.Home);
        var afterHome = (menuWindow.Menu.SelectedItem, menuWindow.ItemsList.SelectedItem, menuWindow.FooterItemsList.SelectedItem);
        menuWindow.Click(settings);
        var afterSettings = (menuWindow.Menu.SelectedItem, menuWindow.ItemsList.SelectedItem, menuWindow.FooterItemsList.SelectedItem);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(afterHome).IsEqualTo((menu.Home, menu.Home, null));
            await Assert.That(afterSettings).IsEqualTo((settings, null, settings));
        }
    }

    [Test]
    public async Task KeyDown_ArrowKeys_MoveTheFocusFromTheLastEntryToTheFooterAndBack()
    {
        // Arrange
        var menu = MenuTree.Create();
        var settings = new NavigationItem { Header = "Settings", PageType = typeof(Button) };
        using var menuWindow = NavigationMenuWindow.Show(menu.Items, DrawerLayoutBehavior.CompactInline, isOpen: true, footerItems: [settings]);
        menuWindow.Menu.SelectedItem = menu.Home;
        menuWindow.Focus(menu.Home);

        // Act
        Key[] keys = [Key.Down, Key.Down, Key.Down, Key.Up, Key.End, Key.Home, Key.Up];
        var focused = keys.Select(key => menuWindow.Press(key)?.Header ?? "Nothing").ToList();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(focused).IsEquivalentTo(["Category", "Settings", "Settings", "Category", "Settings", "Home", "Home"], CollectionOrdering.Matching);
            await Assert.That(menuWindow.Menu.SelectedItem).IsSameReferenceAs(menu.Home).Because("an arrow key opens no page");
        }
    }

    [Test]
    [Arguments(Key.Enter)]
    [Arguments(Key.Space)]
    public async Task KeyDown_ArrowKeysThenEnterOrSpaceInAnOverlayDrawer_OpenTheChosenEntry(Key key)
    {
        // Arrange
        var menu = MenuTree.Create();
        menu.Category.IsExpanded = true;
        using var menuWindow = NavigationMenuWindow.Show(menu.Items, DrawerLayoutBehavior.CompactOverlay, isOpen: true);
        menuWindow.Drawer.IsOpen = true;
        menuWindow.Focus(menu.Home);

        // Act
        menuWindow.Press(Key.Down);
        menuWindow.Press(Key.Down);
        menuWindow.Press(Key.Down);
        var isOpenAfterTheArrowKeys = menuWindow.Drawer.IsOpen;
        menuWindow.Press(key);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(isOpenAfterTheArrowKeys).IsTrue();
            await Assert.That(menuWindow.Menu.SelectedItem).IsSameReferenceAs(menu.SecondChild);
            await Assert.That(menuWindow.Drawer.IsOpen).IsFalse();
        }
    }

    [Test]
    [Arguments(Key.Left, RawInputModifiers.None)]
    [Arguments(Key.Right, RawInputModifiers.None)]
    [Arguments(Key.Left, RawInputModifiers.Alt)]
    [Arguments(Key.Down, RawInputModifiers.Shift)]
    public async Task KeyDown_KeyWithoutAMeaningInTheMenu_ReachesTheWindow(Key key, RawInputModifiers modifiers)
    {
        // Arrange
        var menu = MenuTree.Create();
        using var menuWindow = NavigationMenuWindow.Show(menu.Items, DrawerLayoutBehavior.CompactInline, isOpen: true);
        menuWindow.Focus(menu.Home);
        var isHandled = true;
        menuWindow.Drawer.KeyDown += (_, eventArgs) => isHandled = eventArgs.Handled;

        // Act
        menuWindow.Press(key, modifiers);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(isHandled).IsFalse();
            await Assert.That(menuWindow.Menu.SelectedItem).IsNull();
        }
    }

    [Test]
    public async Task KeyDown_ArrowKey_ShowsTheFocusOutline()
    {
        // Arrange
        var menu = MenuTree.Create();
        using var menuWindow = NavigationMenuWindow.Show(menu.Items, DrawerLayoutBehavior.CompactInline, isOpen: true);
        menuWindow.Focus(menu.Home);

        // Act
        menuWindow.Press(Key.Down);

        // Assert
        await Assert.That(menuWindow.FindContainer(menu.Category).Classes).Contains(":focus-visible");
    }

    [Test]
    public async Task Click_SelectedEntryWithControl_LeavesItSelected()
    {
        // Arrange
        var menu = MenuTree.Create();
        using var menuWindow = NavigationMenuWindow.Show(menu.Items, DrawerLayoutBehavior.CompactInline, isOpen: true);
        menuWindow.Click(menu.Home);

        // Act
        menuWindow.Click(menu.Home, RawInputModifiers.Control);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(menuWindow.Menu.SelectedItem).IsSameReferenceAs(menu.Home);
            await Assert.That(menuWindow.ItemsList.SelectedItem).IsSameReferenceAs(menu.Home);
        }
    }

    [Test]
    public async Task IsCompact_PointerOverAnEntry_ShowsTheHeaderInATooltip()
    {
        // Arrange
        var menu = MenuTree.Create();
        var settings = new NavigationItem { Header = "Settings", PageType = typeof(Button) };
        using var menuWindow = NavigationMenuWindow.Show(menu.Items, DrawerLayoutBehavior.CompactInline, isOpen: false, footerItems: [settings]);
        var container = menuWindow.FindContainer(settings);
        ToolTip.SetShowDelay(container, 0);

        // Act
        menuWindow.Hover(settings);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(menuWindow.Menu.IsCompact).IsTrue();
            await Assert.That(ToolTip.GetIsOpen(container)).IsTrue();
            await Assert.That(ToolTip.GetTip(container)).IsEqualTo("Settings");
        }
    }

    /// <summary>
    ///     Reads the handlers of the change event of an entry.
    /// </summary>
    /// <remarks>The menu adds a handler for every entry of its trees.</remarks>
    private static bool IsObservedByAMenu(NavigationItem item)
    {
        var handlers = typeof(ObservableObject).GetField(nameof(ObservableObject.PropertyChanged), BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(item) as Delegate;

        return handlers?.GetInvocationList().Any(handler => handler.Target?.GetType().DeclaringType == typeof(NavigationMenu)) == true;
    }

    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task InfoBadge_ExpandedMenu_IsAtTheRightEdge(bool isCategory)
    {
        // Arrange
        var badge = new InfoBadge { Value = 3 };
        var entry = new NavigationItem { Header = "Inbox", InfoBadge = badge, Children = isCategory ? [new NavigationItem { Header = "Drafts" }] : [] };

        // Act
        using var menuWindow = NavigationMenuWindow.Show([entry], DrawerLayoutBehavior.CompactInline, isOpen: true);

        // Assert
        var row = menuWindow.FindBounds(entry);
        var bounds = menuWindow.FindBounds(badge);
        using (Assert.Multiple())
        {
            await Assert.That(bounds.Center.Y).IsEqualTo(row.Center.Y);
            await Assert.That(row.Right - bounds.Right).IsEqualTo(isCategory ? 44 : 18).Because("the arrow of a category is 40 pixels wide, and the fill of an entry has a margin of 4 pixels");
        }
    }

    [Test]
    public async Task InfoBadge_MenuBecomesCompactAndOpens_MovesToTheCornerAndReturns()
    {
        // Arrange
        var badge = new InfoBadge { Value = 3 };
        var entry = new NavigationItem { Header = "Inbox", InfoBadge = badge };
        using var menuWindow = NavigationMenuWindow.Show([entry], DrawerLayoutBehavior.CompactInline, isOpen: true);
        var expandedBounds = menuWindow.FindBounds(badge);

        // Act
        menuWindow.Drawer.IsOpen = false;
        Dispatcher.UIThread.RunJobs();
        var compactBounds = menuWindow.FindBounds(badge);
        var compactRow = menuWindow.FindBounds(entry);
        menuWindow.Drawer.IsOpen = true;
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(menuWindow.Drawer.CompactDrawerLength - compactBounds.Right).IsEqualTo(6).Because("the fill of an entry has a margin of 4 pixels");
            await Assert.That(compactBounds.Top - compactRow.Top).IsEqualTo(4).Because("the fill of an entry has a margin of 2 pixels");
            await Assert.That(menuWindow.FindBounds(badge)).IsEqualTo(expandedBounds);
        }
    }

    [Test]
    public async Task InfoBadge_BindingOfTheBadge_ReadsTheDataContextOfTheMenu()
    {
        // Arrange
        var badge = new InfoBadge();
        badge.Bind(InfoBadge.ValueProperty, new Binding(nameof(InboxViewModel.UnreadCount)));
        using var menuWindow = NavigationMenuWindow.Show([new NavigationItem { Header = "Inbox", InfoBadge = badge }], DrawerLayoutBehavior.CompactInline, isOpen: true);
        var inbox = new InboxViewModel { UnreadCount = 3 };

        // Act
        menuWindow.Menu.DataContext = inbox;
        var firstValue = badge.Value;
        inbox.UnreadCount = 4;

        // Assert
        await Assert.That((firstValue, badge.Value)).IsEqualTo((3, 4));
    }

    [Test]
    public async Task InfoBadge_CategoryCollapsesAndExpands_IsShownAgain()
    {
        // Arrange
        var badge = new InfoBadge();
        var category = new NavigationItem { Header = "Mail", Children = [new NavigationItem { Header = "Inbox", InfoBadge = badge }, new NavigationItem { Header = "Drafts" }] };
        using var menuWindow = NavigationMenuWindow.Show([category], DrawerLayoutBehavior.CompactInline, isOpen: true);
        category.IsExpanded = true;
        Dispatcher.UIThread.RunJobs();

        // Act
        category.IsExpanded = false;
        Dispatcher.UIThread.RunJobs();
        var isShownInACollapsedCategory = badge.IsAttachedToVisualTree();
        category.IsExpanded = true;
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(isShownInACollapsedCategory).IsFalse();
            await Assert.That(badge.FindAncestorOfType<ListBoxItem>()?.DataContext).IsSameReferenceAs(category.Children[0]);
        }
    }

    [Test]
    [Arguments("Three unread messages", 3, true, "Three unread messages")]
    [Arguments(null, 3, true, "3")]
    [Arguments("Update available", InfoBadge.NoValue, true, "Update available")]
    [Arguments(null, InfoBadge.NoValue, true, null)]
    [Arguments("Update available", InfoBadge.NoValue, false, null)]
    public async Task InfoBadge_ScreenReader_ReadsTheBadgeAsTheStatusOfTheEntry(string? name, int value, bool isVisible, string? expectedStatus)
    {
        // Arrange
        var badge = new InfoBadge { Value = value };
        AutomationProperties.SetName(badge, name);
        var entry = new NavigationItem { Header = "Inbox", InfoBadge = badge };
        using var menuWindow = NavigationMenuWindow.Show([entry], DrawerLayoutBehavior.CompactInline, isOpen: true);

        // Act
        badge.IsVisible = isVisible;

        // Assert
        var peer = ControlAutomationPeer.CreatePeerForElement(menuWindow.FindContainer(entry));
        await Assert.That(peer.GetItemStatus()).IsEqualTo(expectedStatus);
    }

    private sealed record MenuTree(NavigationItem Home, NavigationItem Category, NavigationItem SecondChild)
    {
        public IReadOnlyList<NavigationItem> Items => [Home, Category];

        public static MenuTree Create(Type? categoryPage = null)
        {
            var firstChild = new NavigationItem { Header = "First child", PageType = typeof(TextBlock) };
            var secondChild = new NavigationItem { Header = "Second child", PageType = typeof(Border) };
            var category = new NavigationItem { Header = "Category", PageType = categoryPage, Children = [firstChild, secondChild] };
            var home = new NavigationItem { Header = "Home", PageType = typeof(Panel), Icon = new Border { Width = 16, Height = 16 } };

            return new MenuTree(home, category, secondChild);
        }
    }

    private sealed partial class InboxViewModel : ObservableObject
    {
        [ObservableProperty]
        public partial int UnreadCount { get; set; }
    }

    private sealed class NavigationMenuWindow : IDisposable
    {
        private readonly Window _window;

        private NavigationMenuWindow(Window window, DrawerPage drawer, NavigationMenu menu)
        {
            _window = window;
            Drawer = drawer;
            Menu = menu;
        }

        public DrawerPage Drawer { get; }

        public NavigationMenu Menu { get; }

        public ListBox ItemsList => FindList("PART_ItemsList");

        public ListBox FooterItemsList => FindList("PART_FooterItemsList");

        public IEnumerable<string> VisibleHeaders => ItemsList.Items.OfType<NavigationItem>().Select(item => item.Header);

        public void Dispose()
        {
            _window.Close();
        }

        public static NavigationMenuWindow Show(IReadOnlyList<NavigationItem> items, DrawerLayoutBehavior layout, bool isOpen, double windowWidth = 1200, IReadOnlyList<NavigationItem>? footerItems = null)
        {
            var menu = new NavigationMenu
            {
                ItemsSource = items,
                FooterItemsSource = footerItems
            };

            var drawer = new DrawerPage
            {
                DrawerLayoutBehavior = layout,
                DrawerBreakpointLength = 641,
                IsOpen = isOpen,
                Drawer = menu,
                Content = new Panel()
            };

            var window = new Window
            {
                Width = windowWidth,
                Height = 600,
                Content = drawer
            };

            window.Show();
            Dispatcher.UIThread.RunJobs();

            return new NavigationMenuWindow(window, drawer, menu);
        }

        public ListBoxItem FindContainer(NavigationItem item)
        {
            return Menu.GetVisualDescendants().OfType<ListBoxItem>().Single(container => container.DataContext == item);
        }

        public Rect FindBounds(NavigationItem item)
        {
            var container = FindContainer(item);

            return new Rect(container.TranslatePoint(default, Drawer)!.Value, container.Bounds.Size);
        }

        public Rect FindBounds(InfoBadge badge)
        {
            return new Rect(badge.TranslatePoint(default, Drawer)!.Value, badge.Bounds.Size);
        }

        public void Click(NavigationItem item, RawInputModifiers modifiers = RawInputModifiers.None)
        {
            var center = FindBounds(item).Center;
            _window.MouseDown(center, MouseButton.Left, modifiers);
            _window.MouseUp(center, MouseButton.Left, modifiers);
            Dispatcher.UIThread.RunJobs();
        }

        public void Hover(NavigationItem item)
        {
            _window.MouseMove(FindBounds(item).Center);
            Dispatcher.UIThread.RunJobs();
        }

        public void Focus(NavigationItem item)
        {
            FindContainer(item).Focus(NavigationMethod.Tab);
            Dispatcher.UIThread.RunJobs();
        }

        public NavigationItem? Press(Key key, RawInputModifiers modifiers = RawInputModifiers.None)
        {
            _window.KeyPress(key, modifiers, PhysicalKey.None, keySymbol: null);
            _window.KeyRelease(key, modifiers, PhysicalKey.None, keySymbol: null);
            Dispatcher.UIThread.RunJobs();

            return (_window.FocusManager.GetFocusedElement() as Control)?.DataContext as NavigationItem;
        }

        public double FindIconCenter(NavigationItem item)
        {
            var icon = FindContainer(item).GetVisualDescendants().OfType<ContentControl>().First(control => ReferenceEquals(control.Content, item.Icon));
            var origin = icon.TranslatePoint(new Point(icon.Bounds.Width / 2, y: 0), Drawer)!.Value;

            return origin.X;
        }

        private ListBox FindList(string partName)
        {
            return Menu.GetVisualDescendants().OfType<ListBox>().Single(list => list.Name == partName);
        }
    }
}
