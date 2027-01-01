using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using LookupFoundation.UI.Avalonia.Navigation;
using TUnit.Assertions.Enums;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Navigation;

[TestExecutor<HeadlessTestExecutor>]
internal sealed class BreadcrumbBarTests
{
    private static readonly string[] SixItems = ["Home", "Documents", "Design", "Northwind", "Images", "Folder"];

    [Test]
    public async Task ItemsSource_SixItemsIn300Pixels_MovesTheFirstItemsIntoTheOverflow()
    {
        // Arrange
        var bar = new BreadcrumbBar
        {
            Width = 300,
            ItemsSource = SixItems
        };

        // Act
        using var window = ControlWindow.Show(bar, width: 600);
        var lastItem = FindItem(bar, "Folder");

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(FindEllipsis(bar).Bounds.Width).IsGreaterThan(0d);
            await Assert.That(CountHiddenItems(bar)).IsGreaterThan(0);
            await Assert.That(FindItem(bar, "Home").Bounds.Width).IsEqualTo(0d);
            await Assert.That(lastItem.Classes).Contains(":last");
            await Assert.That(lastItem.Bounds.Width).IsGreaterThan(0d);
            await Assert.That(lastItem.Bounds.Right).IsLessThanOrEqualTo(300d).Because("the last item stays inside the bar");
        }
    }

    [Test]
    public async Task ItemsSource_EnoughWidth_ShowsEveryItemWithoutEllipsis()
    {
        // Arrange
        var bar = new BreadcrumbBar
        {
            ItemsSource = SixItems
        };

        // Act
        using var window = ControlWindow.Show(bar, width: 800);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(FindEllipsis(bar).Bounds.Width).IsEqualTo(0d);
            await Assert.That(CountHiddenItems(bar)).IsEqualTo(0);
        }
    }

    [Test]
    public async Task ItemsSource_NarrowerThanTheLastItem_KeepsOnlyTheLastItem()
    {
        // Arrange
        var bar = new BreadcrumbBar
        {
            Width = 40,
            ItemsSource = SixItems
        };

        // Act
        using var window = ControlWindow.Show(bar, width: 600);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(CountHiddenItems(bar)).IsEqualTo(SixItems.Length - 1);
            await Assert.That(FindItem(bar, "Folder").Bounds.Width).IsGreaterThan(0d);
        }
    }

    [Test]
    public async Task ItemsSource_Empty_ShowsNoItemAndNoEllipsis()
    {
        // Arrange
        var bar = new BreadcrumbBar
        {
            ItemsSource = Array.Empty<string>()
        };

        // Act
        using var window = ControlWindow.Show(bar, width: 600);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(bar.GetRealizedContainers()).IsEmpty();
            await Assert.That(FindEllipsis(bar).Bounds.Width).IsEqualTo(0d);
            await Assert.That(FindPanel(bar).DesiredSize.Width).IsEqualTo(0d);
        }
    }

    [Test]
    public async Task ItemsSource_OneItemWiderThanTheBar_ShowsTheItemAsTheLastItemInsideTheBar()
    {
        // Arrange
        var bar = new BreadcrumbBar
        {
            Width = 40,
            ItemsSource = new[] { "Documents" }
        };

        // Act
        using var window = ControlWindow.Show(bar, width: 600);
        var item = FindItem(bar, "Documents");

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(item.Classes).Contains(":last");
            await Assert.That(item.Bounds.Width).IsGreaterThan(0d);
            await Assert.That(item.Bounds.Right).IsLessThanOrEqualTo(40d);
            await Assert.That(FindEllipsis(bar).Bounds.Width).IsEqualTo(0d).Because("the bar has no ancestor to move into the overflow");
        }
    }

    [Test]
    public async Task ItemsSource_AncestorNarrowerThanTheEllipsis_ShowsTheAncestorAndTrimsTheLastItemInsideTheBar()
    {
        // Arrange
        var bar = new BreadcrumbBar
        {
            Width = 120,
            ItemsSource = new[] { "A", "Northwind quarterly reports" }
        };

        // Act
        using var window = ControlWindow.Show(bar, width: 600);
        var ancestor = FindItem(bar, "A");
        var lastItem = FindItem(bar, "Northwind quarterly reports");
        var lastLabel = lastItem.GetVisualDescendants().OfType<TextBlock>().Single(text => text.Text == "Northwind quarterly reports");

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(ancestor.Bounds.Width).IsLessThan(FindEllipsis(bar).DesiredSize.Width);
            await Assert.That(FindEllipsis(bar).Bounds.Width).IsEqualTo(0d).Because("the ellipsis would take more space than the ancestor that it replaces");
            await Assert.That(CountHiddenItems(bar)).IsEqualTo(0);
            await Assert.That(lastItem.Bounds.Left).IsEqualTo(ancestor.Bounds.Right);
            await Assert.That(lastItem.Bounds.Right).IsLessThanOrEqualTo(120d).Because("the last item stays inside the bar");
            await Assert.That(lastLabel.TextLayout.TextLines[0].HasCollapsed).IsTrue().Because("the label of the last item ends in an ellipsis");
        }
    }

    [Test]
    public async Task ItemClicked_ClickOnAnItem_ReportsItsIndexAndItem()
    {
        // Arrange
        var bar = new BreadcrumbBar
        {
            ItemsSource = SixItems
        };

        BreadcrumbBarItemClickedEventArgs? clicked = null;
        bar.ItemClicked += (_, eventArgs) => clicked = eventArgs;
        using var window = ControlWindow.Show(bar, width: 800);

        // Act
        window.Click(FindContent(FindItem(bar, "Design")));

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(clicked).IsNotNull();
            await Assert.That(clicked!.Index).IsEqualTo(2);
            await Assert.That(clicked.Item).IsEqualTo("Design");
        }
    }

    [Test]
    public async Task ItemClicked_ClickOnTheLastItem_IsNotRaised()
    {
        // Arrange
        var bar = new BreadcrumbBar
        {
            ItemsSource = SixItems
        };

        var clicks = 0;
        bar.ItemClicked += (_, _) => clicks++;
        using var window = ControlWindow.Show(bar, width: 800);

        // Act
        window.Click(FindItem(bar, "Folder"));

        // Assert
        await Assert.That(clicks).IsEqualTo(0);
    }

    [Test]
    public async Task ItemClicked_ClickOnAnOverflowItem_ReportsItsIndexAndClosesTheFlyout()
    {
        // Arrange
        var bar = new BreadcrumbBar
        {
            Width = 300,
            ItemsSource = SixItems
        };

        BreadcrumbBarItemClickedEventArgs? clicked = null;
        bar.ItemClicked += (_, eventArgs) => clicked = eventArgs;
        using var window = ControlWindow.Show(bar, width: 600);
        var hiddenItemCount = CountHiddenItems(bar);
        window.Click(FindEllipsis(bar));
        var overflowItems = FindDropDownItems(window);

        // Act
        window.Click(overflowItems[1]);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(overflowItems.Select(item => item.Content?.ToString() ?? string.Empty)).IsEquivalentTo(SixItems.Take(hiddenItemCount), CollectionOrdering.Matching);
            await Assert.That(clicked).IsNotNull();
            await Assert.That(clicked!.Index).IsEqualTo(1);
            await Assert.That(clicked.Item).IsEqualTo("Documents");
            await Assert.That(FindDropDownItems(window)).IsEmpty();
        }
    }

    [Test]
    public async Task KeyDown_ArrowsAndEnter_MoveTheFocusAndInvokeTheItem()
    {
        // Arrange
        var bar = new BreadcrumbBar
        {
            ItemsSource = SixItems
        };

        BreadcrumbBarItemClickedEventArgs? clicked = null;
        bar.ItemClicked += (_, eventArgs) => clicked = eventArgs;
        using var window = ControlWindow.Show(bar, width: 800);
        FindItem(bar, "Documents").Focus(NavigationMethod.Tab);
        Dispatcher.UIThread.RunJobs();

        // Act
        window.Press(Key.Right);
        window.Press(Key.Right);
        window.Press(Key.Left);
        window.Press(Key.Enter);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(FindItem(bar, "Design").IsFocused).IsTrue();
            await Assert.That(clicked?.Index).IsEqualTo(2);
        }
    }

    [Test]
    public async Task KeyDown_LeftFromTheFirstVisibleItem_FocusesTheEllipsis()
    {
        // Arrange
        var bar = new BreadcrumbBar
        {
            Width = 300,
            ItemsSource = SixItems
        };

        using var window = ControlWindow.Show(bar, width: 600);
        FindItem(bar, SixItems[CountHiddenItems(bar)]).Focus(NavigationMethod.Tab);
        Dispatcher.UIThread.RunJobs();

        // Act
        window.Press(Key.Left);

        // Assert
        await Assert.That(FindEllipsis(bar).IsFocused).IsTrue();
    }

    [Test]
    public async Task ItemsSource_NavigationBreadcrumbs_ShowsTheHeadersAndFollowsANewPath()
    {
        // Arrange
        NavigationBreadcrumb[] firstPath = [new("Settings"), new("Account", StackIndex: 0)];
        NavigationBreadcrumb[] secondPath = [new("Settings"), new("Account", StackIndex: 0), new("Password", StackIndex: 1)];
        var bar = new BreadcrumbBar
        {
            ItemsSource = firstPath
        };

        BreadcrumbBarItemClickedEventArgs? clicked = null;
        bar.ItemClicked += (_, eventArgs) => clicked = eventArgs;
        using var window = ControlWindow.Show(bar, width: 800);

        // Act
        bar.ItemsSource = secondPath;
        Dispatcher.UIThread.RunJobs();
        window.Click(FindContent(FindItem(bar, "Account")));

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(FindItem(bar, "Account").Classes).DoesNotContain(":last");
            await Assert.That(FindItem(bar, "Password").Classes).Contains(":last");
            await Assert.That(clicked?.Item).IsSameReferenceAs(secondPath[1]);
        }
    }

    [Test]
    public async Task AutomationPeer_Item_IsAButtonThatInvokesTheItem()
    {
        // Arrange
        var bar = new BreadcrumbBar
        {
            ItemsSource = SixItems
        };

        BreadcrumbBarItemClickedEventArgs? clicked = null;
        bar.ItemClicked += (_, eventArgs) => clicked = eventArgs;
        using var window = ControlWindow.Show(bar, width: 800);
        var peer = ControlAutomationPeer.CreatePeerForElement(FindItem(bar, "Home"));

        // Act
        peer.GetProvider<IInvokeProvider>()!.Invoke();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(peer.GetAutomationControlType()).IsEqualTo(AutomationControlType.Button);
            await Assert.That(peer.GetName()).IsEqualTo("Home");
            await Assert.That(clicked?.Index).IsEqualTo(0);
        }
    }

    [Test]
    public async Task Content_LongerThanTheItem_EndsInAnEllipsisBeforeTheChevron()
    {
        // Arrange
        var item = new BreadcrumbBarItem { MaxWidth = 120, Content = "Quarterly reports and forecasts" };

        // Act
        using var window = ControlWindow.Show(item);

        // Assert
        var label = item.GetVisualDescendants().OfType<TextBlock>().Single(text => text.Text == "Quarterly reports and forecasts");
        var chevron = item.GetVisualDescendants().OfType<Control>().Single(control => control.Name == "PART_ChevronIcon");
        var labelEnd = label.TranslatePoint(new Point(label.Bounds.Width, 0), item)!.Value.X;
        var chevronStart = chevron.TranslatePoint(point: default, item)!.Value.X;
        using (Assert.Multiple())
        {
            await Assert.That(label.TextLayout.TextLines.Count).IsEqualTo(1);
            await Assert.That(label.TextLayout.TextLines[0].HasCollapsed).IsTrue().Because("the label ends in an ellipsis");
            await Assert.That(label.TextLayout.Width).IsLessThanOrEqualTo(label.Bounds.Width);
            await Assert.That(chevronStart).IsGreaterThanOrEqualTo(labelEnd);
            await Assert.That(chevronStart + chevron.Bounds.Width).IsLessThanOrEqualTo(item.Bounds.Width);
        }
    }

    private static BreadcrumbBarItem FindEllipsis(BreadcrumbBar bar)
    {
        return bar.GetVisualDescendants().OfType<BreadcrumbBarItem>().Single(item => item.Classes.Contains(":ellipsis"));
    }

    private static BreadcrumbBarPanel FindPanel(BreadcrumbBar bar)
    {
        return bar.GetVisualDescendants().OfType<BreadcrumbBarPanel>().Single();
    }

    private static int CountHiddenItems(BreadcrumbBar bar)
    {
        return bar.GetRealizedContainers().Count(container => container.Bounds.Width == 0);
    }

    private static BreadcrumbBarItem FindItem(BreadcrumbBar bar, string label)
    {
        return bar.GetRealizedContainers().OfType<BreadcrumbBarItem>().Single(item => item.Content?.ToString() == label);
    }

    private static Control FindContent(BreadcrumbBarItem item)
    {
        return item.GetVisualDescendants().OfType<Control>().First(control => control.Name == "PART_ContentPresenter");
    }

    private static List<BreadcrumbBarItem> FindDropDownItems(ControlWindow window)
    {
        return window.Window.GetVisualDescendants().OfType<BreadcrumbBarItem>().Where(item => item.Classes.Contains(":drop-down")).ToList();
    }
}
