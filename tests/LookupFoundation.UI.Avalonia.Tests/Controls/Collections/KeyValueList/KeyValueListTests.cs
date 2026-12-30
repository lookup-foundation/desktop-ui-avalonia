using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Layout;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
using LookupFoundation.UI.Avalonia.Controls;
using TUnit.Assertions.Enums;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Controls;

[TestExecutor<HeadlessTestExecutor>]
public sealed class KeyValueListTests
{
    private const double ListWidth = 300;
    private const string LongKey = "Date of the last inspection";
    private const string LongValue = "A meeting room with a screen, a whiteboard, twelve seats, and a window to the garden";

    [Test]
    public async Task Layout_KeysOfDifferentLengths_StartsValuesAfterLongestKey()
    {
        // Arrange
        var list = CreateList(CreateItem("Area", "24.38 m²"), CreateItem("Temperature", "21 °C"));

        // Act
        using var window = ControlWindow.Show(list);

        // Assert
        var longestKey = GetBounds(list, index: 1, FindKey);
        using (Assert.Multiple())
        {
            await Assert.That(GetBounds(list, index: 0, FindValue).X).IsEqualTo(longestKey.Right + 12);
            await Assert.That(GetBounds(list, index: 1, FindValue).X).IsEqualTo(longestKey.Right + 12);
            await Assert.That(GetBounds(list, index: 0, FindValue).Y).IsEqualTo(GetBounds(list, index: 0, FindKey).Y);
        }
    }

    [Test]
    public async Task Layout_LongValue_ContinuesOnNextLineInsideList()
    {
        // Arrange
        var list = CreateList(CreateItem("Name", LongValue), CreateItem("Area", "24.38 m²"));

        // Act
        using var window = ControlWindow.Show(list);

        // Assert
        var value = GetBounds(list, index: 0, FindValue);
        using (Assert.Multiple())
        {
            await Assert.That(value.Right).IsLessThanOrEqualTo(ListWidth);
            await Assert.That(value.Height).IsGreaterThan(GetBounds(list, index: 1, FindValue).Height);
        }
    }

    [Test]
    [Arguments(209, false)]
    [Arguments(208, true)]
    public async Task Layout_ValuesHaveHalfOfList_ShowsEachValueBelowItsKey(double width, bool isStacked)
    {
        // Arrange
        var list = CreateList(CreateItem("Area", "24.38 m²"), CreateItem("Heat", "21 °C"));
        list.Width = width;
        list.MinKeyWidth = 92;

        // Act
        using var window = ControlWindow.Show(list);

        // Assert
        using (Assert.Multiple())
        {
            for (var index = 0; index < 2; index++)
            {
                var key = GetBounds(list, index, FindKey);
                await Assert.That(GetBounds(list, index, FindValue).TopLeft).IsEqualTo(isStacked ? key.BottomLeft : new Point(104, key.Y));
            }
        }
    }

    [Test]
    public async Task Layout_KeyWiderThanList_ContinuesOnNextLine()
    {
        // Arrange
        var list = CreateList(CreateItem(LongKey, "Today"));
        list.Width = 80;

        // Act
        using var window = ControlWindow.Show(list);

        // Assert
        var key = GetBounds(list, index: 0, FindKey);
        using (Assert.Multiple())
        {
            await Assert.That(key.Right).IsLessThanOrEqualTo(80);
            await Assert.That(key.Height).IsGreaterThan(GetBounds(list, index: 0, FindValue).Height);
        }
    }

    [Test]
    public async Task Layout_ListBecomesWideAgain_ShowsValuesBesideKeys()
    {
        // Arrange
        var list = CreateList(CreateItem("Temperature", "21 °C"));
        using var window = ControlWindow.Show(list);
        var initialValue = GetBounds(list, index: 0, FindValue);
        list.Width = 60;
        Dispatcher.UIThread.RunJobs();

        // Act
        list.Width = ListWidth;
        Dispatcher.UIThread.RunJobs();

        // Assert
        await Assert.That(GetBounds(list, index: 0, FindValue)).IsEqualTo(initialValue);
    }

    [Test]
    public async Task Key_LongestBecomesShorter_MovesAllValues()
    {
        // Arrange
        var items = new[] { CreateItem("Area", "24.38 m²"), CreateItem("Temperature", "21 °C") };
        var list = CreateList(items);
        using var window = ControlWindow.Show(list);

        // Act
        items[1].Key = "Heat";
        Dispatcher.UIThread.RunJobs();

        // Assert
        var longestKey = Math.Max(GetBounds(list, index: 0, FindKey).Width, GetBounds(list, index: 1, FindKey).Width);
        await Assert.That(Enumerable.Range(0, 2).Select(index => GetBounds(list, index, FindValue).X)).ContainsOnly(x => x == longestKey + 12);
    }

    [Test]
    public async Task Items_LongestKeyIsHidden_MovesOtherValues()
    {
        // Arrange
        var items = new[] { CreateItem("Area", "24.38 m²"), CreateItem("Temperature", "21 °C") };
        var list = CreateList(items);
        using var window = ControlWindow.Show(list);

        // Act
        items[1].IsVisible = false;
        Dispatcher.UIThread.RunJobs();

        // Assert
        await Assert.That(GetBounds(list, index: 0, FindValue).X).IsEqualTo(GetBounds(list, index: 0, FindKey).Right + 12);
    }

    [Test]
    public async Task MinKeyWidth_TwoLists_StartTheirValuesAtOneLine()
    {
        // Arrange
        var first = CreateList(CreateItem("Area", "24.38 m²"));
        var second = CreateList(CreateItem("Name", "Meeting room"));
        using var window = ControlWindow.Show(new StackPanel { Children = { first, second } });

        // Act
        first.MinKeyWidth = 92;
        second.MinKeyWidth = 92;
        Dispatcher.UIThread.RunJobs();

        // Assert
        await Assert.That((GetBounds(first, index: 0, FindValue).X, GetBounds(second, index: 0, FindValue).X)).IsEqualTo((104, 104));
    }

    [Test]
    [Arguments(ListWidth)]
    [Arguments(60)]
    public async Task IsLoading_ValueArrives_ReplacesSkeletonWithoutChangeOfHeight(double width)
    {
        // Arrange
        var item = new KeyValueItem { Key = "Heat", IsLoading = true };
        var list = CreateList(item);
        list.Width = width;
        using var window = ControlWindow.Show(list);
        var skeleton = item.GetVisualDescendants().OfType<Skeleton>().Single();
        var loadingState = (skeleton.IsVisible, FindValue(item).Opacity, item.Bounds.Height);

        // Act
        item.Value = "21";
        item.IsLoading = false;
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(loadingState).IsEqualTo((true, 0, item.Bounds.Height));
            await Assert.That((skeleton.IsVisible, FindValue(item).Opacity)).IsEqualTo((false, 1));
        }
    }

    [Test]
    [Arguments(null, 0, 8, "24.38 m²")]
    [Arguments("24.3817", 0, 8, "24.3817")]
    [Arguments("24.3817", 8, 0, "24.3817")]
    [Arguments("24.3817", 0, 5, "24.38")]
    public async Task Copy_SelectedText_CopiesClipboardTextForCompleteValue(string? clipboardText, int selectionStart, int selectionEnd, string expectedText)
    {
        // Arrange
        var item = CreateItem("Area", "24.38 m²");
        item.ClipboardText = clipboardText;
        using var window = ControlWindow.Show(CreateList(item));
        var value = FindValue(item);
        value.Focus();
        value.SelectionStart = selectionStart;
        value.SelectionEnd = selectionEnd;

        // Act
        window.Press(Key.C, RawInputModifiers.Control);

        // Assert
        await Assert.That(await window.Window.Clipboard!.TryGetTextAsync()).IsEqualTo(expectedText);
    }

    [Test]
    public async Task ItemsSource_ContainerThemeWithBindings_ShowsKeysAndValues()
    {
        // Arrange
        var list = new KeyValueList
        {
            Width = ListWidth,
            ItemsSource = new[] { KeyValuePair.Create("Name", "Meeting room"), KeyValuePair.Create("Area", "24.38 m²") },
            ItemContainerTheme = new ControlTheme(typeof(KeyValueItem))
            {
                BasedOn = (ControlTheme)Application.Current!.FindResource(typeof(KeyValueItem))!,
                Setters =
                {
                    new Setter(KeyValueItem.KeyProperty, CompiledBinding.Create((KeyValuePair<string, string> pair) => pair.Key)),
                    new Setter(KeyValueItem.ValueProperty, CompiledBinding.Create((KeyValuePair<string, string> pair) => pair.Value))
                }
            }
        };

        // Act
        using var window = ControlWindow.Show(list);

        // Assert
        var texts = list.GetRealizedContainers().Cast<KeyValueItem>().Select(static item => (FindKey(item).Text!, FindValue(item).Text!));
        await Assert.That(texts).IsEquivalentTo([("Name", "Meeting room"), ("Area", "24.38 m²")], CollectionOrdering.Matching);
    }

    [Test]
    public async Task ItemsPanel_AnotherPanel_StartsEachValueAfterItsKey()
    {
        // Arrange
        var list = CreateList(CreateItem("Area", "24.38 m²"), CreateItem("Temperature", "21 °C"));
        list.ItemsPanel = new FuncTemplate<Panel?>(static () => new StackPanel());

        // Act
        using var window = ControlWindow.Show(list);

        // Assert
        await Assert.That(Enumerable.Range(0, 2).Select(index => GetBounds(list, index, FindValue).X - GetBounds(list, index, FindKey).Right)).ContainsOnly(static distance => distance is 12);
    }

    [Test]
    public async Task AutomationPeer_LoadedAndLoadingValue_ExposesKeysAndLoadedValue()
    {
        // Arrange
        var loadedItem = CreateItem("Area", "24.38 m²");
        var loadingItem = new KeyValueItem { Key = "Heat", Value = "21 °C", IsLoading = true };

        // Act
        using var window = ControlWindow.Show(CreateList(loadedItem, loadingItem));

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(new[] { loadedItem, loadingItem }.Select(static item => CreatePeer(FindKey(item)).IsContentElement())).ContainsOnly(static isContent => isContent);
            await Assert.That(CreatePeer(FindValue(loadedItem)).IsContentElement()).IsTrue();
            await Assert.That(CreatePeer(FindValue(loadedItem)).GetLabeledBy()).IsEqualTo(CreatePeer(FindKey(loadedItem)));
            await Assert.That(CreatePeer(FindValue(loadingItem)).IsControlElement()).IsFalse();
            await Assert.That(FindValue(loadingItem).Focusable).IsFalse();
        }
    }

    private static KeyValueList CreateList(params KeyValueItem[] items)
    {
        var list = new KeyValueList { Width = ListWidth, HorizontalAlignment = HorizontalAlignment.Left };
        foreach (var item in items)
        {
            list.Items.Add(item);
        }

        return list;
    }

    private static KeyValueItem CreateItem(string key, string value)
    {
        return new KeyValueItem { Key = key, Value = value };
    }

    private static TextBlock FindKey(KeyValueItem item)
    {
        return item.GetVisualDescendants().OfType<TextBlock>().First(static text => text is not SelectableTextBlock);
    }

    private static SelectableTextBlock FindValue(KeyValueItem item)
    {
        return item.GetVisualDescendants().OfType<SelectableTextBlock>().Single();
    }

    private static AutomationPeer CreatePeer(Control control)
    {
        return ControlAutomationPeer.CreatePeerForElement(control);
    }

    /// <summary>
    ///     Reads the bounds of a text relative to the list.
    /// </summary>
    private static Rect GetBounds(KeyValueList list, int index, Func<KeyValueItem, TextBlock> find)
    {
        var text = find((KeyValueItem)list.ContainerFromIndex(index)!);

        return new Rect(text.TranslatePoint(point: default, list)!.Value, text.Bounds.Size);
    }
}
