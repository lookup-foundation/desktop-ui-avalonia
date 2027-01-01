using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Styles;

[TestExecutor<HeadlessTestExecutor>]
internal sealed class MenuItemShortcutTests
{
    [Test]
    [Arguments("Enter", "Enter")]
    [Arguments("Return", "Enter")]
    [Arguments("Ctrl+Enter", "Ctrl+Enter")]
    [Arguments("Ctrl+Shift+Alt+Enter", "Ctrl+Shift+Alt+Enter")]
    public async Task Shortcut_EnterKey_ShowsEnter(string gesture, string expectedText)
    {
        // Arrange
        var item = new MenuItem { Header = "Open", InputGesture = KeyGesture.Parse(gesture) };

        // Act
        using var window = ControlWindow.Show(item);

        // Assert
        await Assert.That(ReadShortcut(item)).IsEqualTo(expectedText);
    }

    [Test]
    [Arguments("Ctrl+S", "Ctrl+S")]
    [Arguments("F2", "F2")]
    [Arguments("Delete", "Delete")]
    [Arguments("Back", "Backspace")]
    [Arguments("Escape", "Escape")]
    [Arguments("Space", "Space")]
    [Arguments("PageUp", "PageUp")]
    [Arguments("PageDown", "PageDown")]
    [Arguments("Alt+Left", "Alt+Left Arrow")]
    [Arguments("Ctrl+D1", "Ctrl+1")]
    [Arguments("Ctrl+OemComma", "Ctrl+,")]
    public async Task Shortcut_OtherKey_ShowsTheNameOfThePlatform(string gesture, string expectedText)
    {
        // Arrange
        var item = new MenuItem { Header = "Open", InputGesture = KeyGesture.Parse(gesture) };

        // Act
        using var window = ControlWindow.Show(item);

        // Assert
        await Assert.That(ReadShortcut(item)).IsEqualTo(expectedText);
    }

    [Test]
    public async Task Shortcut_ChangedAndCleared_ShowsTheNewText()
    {
        // Arrange
        var item = new MenuItem { Header = "Open", InputGesture = new KeyGesture(Key.F2) };
        using var window = ControlWindow.Show(item);

        // Act
        item.InputGesture = new KeyGesture(Key.Enter, KeyModifiers.Shift);
        Dispatcher.UIThread.RunJobs();
        var changedText = ReadShortcut(item);
        item.InputGesture = null;
        Dispatcher.UIThread.RunJobs();
        var clearedText = ReadShortcut(item);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(changedText).IsEqualTo("Shift+Enter");
            await Assert.That(clearedText).IsNullOrEmpty();
        }
    }

    [Test]
    [Arguments(nameof(Menu))]
    [Arguments(nameof(ContextMenu))]
    [Arguments(nameof(MenuFlyout))]
    public async Task Shortcut_EnterKeyInAnOpenMenu_ShowsEnter(string menuName)
    {
        // Arrange
        var item = new MenuItem { Header = "Open", InputGesture = new KeyGesture(Key.Enter) };
        var owner = new Button { Content = "Document" };
        var topLevelItem = new MenuItem { Header = "File" };
        var menu = new Menu { Items = { topLevelItem } };
        using var window = ControlWindow.Show(new StackPanel { Children = { menu, owner } });

        // Act
        switch (menuName)
        {
            case nameof(Menu):
                topLevelItem.Items.Add(item);
                topLevelItem.Open();
                break;
            case nameof(ContextMenu):
                owner.ContextMenu = new ContextMenu { Items = { item } };
                owner.ContextMenu.Open(owner);
                break;
            default:
                owner.Flyout = new MenuFlyout { Items = { item } };
                owner.Flyout.ShowAt(owner);
                break;
        }

        Dispatcher.UIThread.RunJobs();

        // Assert
        await Assert.That(ReadShortcut(item)).IsEqualTo("Enter");
    }

    [Test]
    [MatrixDataSource]
    public async Task Shortcut_MenuWithASubmenu_EndsAtTheRightEdgeOfTheItem([Matrix(true, false)] bool hasSubmenu, [Matrix("F5", "F12", "Enter", "Delete", "Ctrl+C", "Ctrl+F5", "Shift+F5", "Ctrl+Enter", "Shift+Enter", "Ctrl+Shift+C")] string longGesture)
    {
        // Arrange
        var shortItem = new MenuItem { Header = "Help", InputGesture = new KeyGesture(Key.F1) };
        var longItem = new MenuItem { Header = "Open", InputGesture = KeyGesture.Parse(longGesture) };
        var parentItem = new MenuItem { Header = "Copy" };
        if (hasSubmenu)
        {
            parentItem.Items.Add(new MenuItem { Header = "Name" });
        }

        var owner = new Button { ContextMenu = new ContextMenu { Items = { shortItem, longItem, parentItem } } };
        using var window = ControlWindow.Show(owner);

        // Act
        owner.ContextMenu.Open(owner);
        Dispatcher.UIThread.RunJobs();

        // Assert
        var expectedDistance = FindPart<Border>(shortItem, "PART_LayoutRoot").Padding.Right;
        using (Assert.Multiple())
        {
            await Assert.That(GetDistanceToTheRightEdge(FindPart<TextBlock>(shortItem, "PART_InputGestureText"))).IsEqualTo(expectedDistance).Within(1);
            await Assert.That(GetDistanceToTheRightEdge(FindPart<TextBlock>(longItem, "PART_InputGestureText"))).IsEqualTo(expectedDistance).Within(1);
            if (hasSubmenu)
            {
                await Assert.That(GetDistanceToTheRightEdge(FindPart<PathIcon>(parentItem, "PART_ChevronPath"))).IsEqualTo(expectedDistance).Within(1);
            }
        }
    }

    [Test]
    public async Task Shortcut_ItemWithASubmenu_IsBeforeTheChevron()
    {
        // Arrange
        var item = new MenuItem { Header = "Copy", InputGesture = new KeyGesture(Key.F2), Items = { new MenuItem { Header = "Name" } } };
        var owner = new Button { ContextMenu = new ContextMenu { Items = { item } } };
        using var window = ControlWindow.Show(owner);

        // Act
        owner.ContextMenu.Open(owner);
        Dispatcher.UIThread.RunJobs();

        // Assert
        var chevron = FindPart<PathIcon>(item, "PART_ChevronPath");
        await Assert.That(GetDistanceToTheRightEdge(FindPart<TextBlock>(item, "PART_InputGestureText"))).IsGreaterThan(GetDistanceToTheRightEdge(chevron) + chevron.Bounds.Width);
    }

    private static T FindPart<T>(MenuItem item, string name) where T : Control
    {
        return item.GetVisualDescendants().OfType<T>().First(part => part.Name == name);
    }

    private static double GetDistanceToTheRightEdge(Control part)
    {
        var root = part.GetVisualAncestors().OfType<Border>().First(static border => border.Name == "PART_LayoutRoot");

        return root.Bounds.Width - part.TranslatePoint(new Point(part.Bounds.Width, y: 0), root)!.Value.X;
    }

    private static string? ReadShortcut(MenuItem item)
    {
        return item.GetVisualDescendants().OfType<TextBlock>().Single(text => text.Name == "PART_InputGestureText").Text;
    }
}
