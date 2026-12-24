using System.Reflection;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using CommunityToolkit.Mvvm.ComponentModel;
using LookupFoundation.UI.Avalonia.Navigation;
using LookupFoundation.UI.Avalonia.Playground.Controls;
using TUnit.Assertions.Enums;

namespace LookupFoundation.UI.Avalonia.Playground.Tests.Controls;

public sealed class NavigationMenuTests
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
        await Assert.That(menuWindow.Menu.VisibleItems.Select(item => item.Header)).IsEquivalentTo(["Home", "Category", "First child", "Second child"], CollectionOrdering.Matching);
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
            await Assert.That(menuWindow.Menu.VisibleItems.Select(item => item.Header)).IsEquivalentTo(["Home", "Category"], CollectionOrdering.Matching);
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
        menuWindow.Press(menu.Category, key);
        var expandedAfterFirstPress = menu.Category.IsExpanded;
        menuWindow.Press(menu.Category, key);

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
        var isObservedBeforeTheReplacement = IsObservedBy(nestedCategory, menu);

        // Act
        menu.ItemsSource = newMenu.Items;
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(isObservedBeforeTheReplacement).IsTrue();
            await Assert.That(oldCategory.EnumerateTree().Where(item => IsObservedBy(item, menu))).IsEmpty();
            await Assert.That(newMenu.Category.EnumerateTree().All(item => IsObservedBy(item, menu))).IsTrue();
        }
    }

    /// <summary>
    ///     Reads the handlers of the change event of an entry.
    /// </summary>
    /// <remarks>The menu adds a handler for every entry of its tree.</remarks>
    private static bool IsObservedBy(NavigationItem item, NavigationMenu menu)
    {
        var handlers = typeof(ObservableObject).GetField(nameof(ObservableObject.PropertyChanged), BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(item) as Delegate;

        return handlers?.GetInvocationList().Any(handler => ReferenceEquals(handler.Target, menu)) == true;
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

        public ListBox ItemsList => Menu.GetVisualDescendants().OfType<ListBox>().Single();

        public void Dispose()
        {
            _window.Close();
        }

        public static NavigationMenuWindow Show(IReadOnlyList<NavigationItem> items, DrawerLayoutBehavior layout, bool isOpen, double windowWidth = 1200)
        {
            var menu = new NavigationMenu
            {
                ItemsSource = items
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

        public void Click(NavigationItem item)
        {
            var container = ItemsList.ContainerFromItem(item)!;
            var center = container.TranslatePoint(new Point(container.Bounds.Width / 2, container.Bounds.Height / 2), _window)!.Value;

            _window.MouseDown(center, MouseButton.Left);
            _window.MouseUp(center, MouseButton.Left);
            Dispatcher.UIThread.RunJobs();
        }

        public void Press(NavigationItem item, Key key)
        {
            ItemsList.ContainerFromItem(item)!.Focus(NavigationMethod.Tab);
            _window.KeyPress(key, RawInputModifiers.None, PhysicalKey.None, keySymbol: null);
            _window.KeyRelease(key, RawInputModifiers.None, PhysicalKey.None, keySymbol: null);
            Dispatcher.UIThread.RunJobs();
        }

        public double FindIconCenter(NavigationItem item)
        {
            var container = ItemsList.ContainerFromItem(item)!;
            var icon = container.GetVisualDescendants().OfType<ContentControl>().First(control => ReferenceEquals(control.Content, item.Icon));
            var origin = icon.TranslatePoint(new Point(icon.Bounds.Width / 2, y: 0), Drawer)!.Value;

            return origin.X;
        }
    }
}
