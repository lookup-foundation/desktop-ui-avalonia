using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Styles;

[TestExecutor<HeadlessTestExecutor>]
public sealed class MenuItemShortcutTests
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

    private static string? ReadShortcut(MenuItem item)
    {
        return item.GetVisualDescendants().OfType<TextBlock>().Single(text => text.Name == "PART_InputGestureText").Text;
    }
}
