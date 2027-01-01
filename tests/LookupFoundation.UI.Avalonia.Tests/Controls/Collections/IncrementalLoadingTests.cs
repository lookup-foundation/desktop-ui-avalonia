using System.Collections.ObjectModel;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Headless;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.Input;
using LookupFoundation.UI.Avalonia.Controls;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Controls;

[TestExecutor<HeadlessTestExecutor>]
internal sealed class IncrementalLoadingTests
{
    private const double ListHeight = 200;
    private const int LongListCount = 50;
    private const int PageSize = 3;

    /// <summary>
    ///     The number of frames that a test renders while the list loads: more than the loads that fill the viewport.
    /// </summary>
    private const int FrameCount = 20;

    [Test]
    [Arguments(1d, 0)]
    [Arguments(0.5d, 1)]
    [Arguments(0d, 1)]
    public async Task Command_ListScrolledNearTheEnd_ExecutesWithinOneViewportHeightOfTheEnd(double remainingViewports, int expectedLoadCount)
    {
        // Arrange
        var loadCount = 0;
        var listBox = CreateListBox(Enumerable.Range(start: 0, LongListCount), new RelayCommand(() => loadCount++));

        using var window = ControlWindow.Show(listBox);

        var scrollViewer = FindScrollViewer(listBox);

        // Act
        ScrollToRemainingHeight(scrollViewer, scrollViewer.Viewport.Height * remainingViewports);

        // Assert
        await Assert.That(loadCount).IsEqualTo(expectedLoadCount);
    }

    [Test]
    public async Task Command_LongListAtTheTop_DoesNotExecuteTheCommand()
    {
        // Arrange
        var loadCount = 0;
        var listBox = CreateListBox(Enumerable.Range(start: 0, LongListCount), new RelayCommand(() => loadCount++));

        // Act
        using var window = ControlWindow.Show(listBox);

        // Assert
        await Assert.That(loadCount).IsEqualTo(0);
    }

    [Test]
    public async Task Command_CanExecuteReturnsFalse_DoesNotExecuteTheCommand()
    {
        // Arrange
        var loadCount = 0;
        var listBox = CreateListBox(Enumerable.Range(start: 0, LongListCount), new RelayCommand(() => loadCount++, () => false));

        using var window = ControlWindow.Show(listBox);

        // Act
        ScrollToRemainingHeight(FindScrollViewer(listBox), remainingHeight: 0);

        // Assert
        await Assert.That(loadCount).IsEqualTo(0);
    }

    [Test]
    public async Task Command_ItemsDoNotFillTheViewport_ExecutesUntilTheItemsFillIt()
    {
        // Arrange
        var items = new ObservableCollection<int>();
        var loadCount = 0;
        var listBox = CreateListBox(items, new RelayCommand(() =>
        {
            loadCount++;
            AddPage(items);
        }));

        // Act
        using var window = ControlWindow.Show(listBox);
        RenderFrames(FrameCount);

        // Assert
        var scrollViewer = FindScrollViewer(listBox);
        var pageHeight = scrollViewer.Extent.Height / items.Count * PageSize;

        using (Assert.Multiple())
        {
            await Assert.That(loadCount).IsGreaterThan(1);
            await Assert.That(RemainingHeight(scrollViewer)).IsGreaterThanOrEqualTo(scrollViewer.Viewport.Height);
            await Assert.That(RemainingHeight(scrollViewer) - pageHeight).IsLessThan(scrollViewer.Viewport.Height)
                .Because("the list stops loading after the first page that fills the viewport");
        }
    }

    [Test]
    public async Task Command_ScrollWhileAnAsyncCommandRuns_DoesNotExecuteAgain()
    {
        // Arrange
        var pendingLoad = new TaskCompletionSource();
        var loadCount = 0;
        var listBox = CreateListBox(Enumerable.Range(start: 0, LongListCount), new AsyncRelayCommand(() =>
        {
            loadCount++;
            return pendingLoad.Task;
        }));

        using var window = ControlWindow.Show(listBox);

        var scrollViewer = FindScrollViewer(listBox);
        ScrollToRemainingHeight(scrollViewer, scrollViewer.Viewport.Height / 2);

        // Act
        ScrollToRemainingHeight(scrollViewer, scrollViewer.Viewport.Height / 4);
        ScrollToRemainingHeight(scrollViewer, remainingHeight: 0);

        // Assert
        await Assert.That(loadCount).IsEqualTo(1);

        pendingLoad.SetResult();
    }

    [Test]
    public async Task Command_AsyncCommandAddsTooFewItems_ExecutesAgainAfterTheLoadCompletes()
    {
        // Arrange
        var items = new ObservableCollection<int>(Enumerable.Range(start: 0, LongListCount));
        var pendingLoads = new List<TaskCompletionSource>();
        var listBox = CreateListBox(items, new AsyncRelayCommand(async () =>
        {
            var pendingLoad = new TaskCompletionSource();
            pendingLoads.Add(pendingLoad);
            await pendingLoad.Task;
            AddPage(items);
        }));

        using var window = ControlWindow.Show(listBox);

        var scrollViewer = FindScrollViewer(listBox);
        ScrollToRemainingHeight(scrollViewer, remainingHeight: 0);

        // Act
        pendingLoads[0].SetResult();
        Dispatcher.UIThread.RunJobs();

        // Assert
        await Assert.That(pendingLoads).Count().IsEqualTo(2);

        pendingLoads[1].SetResult();
    }

    [Test]
    public async Task Command_ViewportGrowsOverTheEnd_ExecutesTheCommand()
    {
        // Arrange
        var loadCount = 0;
        var listBox = CreateListBox(Enumerable.Range(start: 0, LongListCount), new RelayCommand(() => loadCount++));

        using var window = ControlWindow.Show(listBox);

        var scrollViewer = FindScrollViewer(listBox);
        ScrollToRemainingHeight(scrollViewer, scrollViewer.Viewport.Height * 1.25);

        // Act
        listBox.Height = ListHeight * 1.5;
        Dispatcher.UIThread.RunJobs();

        // Assert
        await Assert.That(loadCount).IsEqualTo(1);
    }

    [Test]
    public async Task Command_ViewportWidthChangesNearTheEnd_DoesNotExecuteAgain()
    {
        // Arrange
        var loadCount = 0;
        var listBox = CreateListBox(Enumerable.Range(start: 0, LongListCount), new RelayCommand(() => loadCount++));

        using var window = ControlWindow.Show(listBox);

        ScrollToRemainingHeight(FindScrollViewer(listBox), remainingHeight: 0);

        // Act
        listBox.Width += 40;
        Dispatcher.UIThread.RunJobs();

        // Assert
        await Assert.That(loadCount).IsEqualTo(1);
    }

    [Test]
    public async Task Command_SetOnAVisibleListShorterThanItsViewport_ExecutesTheCommand()
    {
        // Arrange
        var loadCount = 0;
        var listBox = CreateListBox(Enumerable.Range(start: 0, PageSize), command: null);

        using var window = ControlWindow.Show(listBox);

        // Act
        IncrementalLoading.SetCommand(listBox, new RelayCommand(() => loadCount++));

        // Assert
        await Assert.That(loadCount).IsEqualTo(1);
    }

    [Test]
    public async Task Command_ScrollViewerScrolledNearTheEnd_ExecutesTheCommand()
    {
        // Arrange
        var loadCount = 0;
        var scrollViewer = new ScrollViewer
        {
            Width = 280,
            Height = ListHeight,
            Content = new StackPanel { Children = { new Border { Height = ListHeight * 4 } } }
        };

        IncrementalLoading.SetCommand(scrollViewer, new RelayCommand(() => loadCount++));

        using var window = ControlWindow.Show(scrollViewer);

        // Act
        ScrollToRemainingHeight(scrollViewer, ListHeight / 2);

        // Assert
        await Assert.That(loadCount).IsEqualTo(1);
    }

    [Test]
    public async Task Command_ListInsideTheScrollViewerScrollsToItsEnd_ExecutesOnlyTheCommandOfTheList()
    {
        // Arrange
        var pageLoadCount = 0;
        var listLoadCount = 0;
        var listBox = CreateListBox(Enumerable.Range(start: 0, LongListCount), new RelayCommand(() => listLoadCount++));
        listBox.Height = ListHeight / 2;
        var page = new ScrollViewer
        {
            Width = 300,
            Height = ListHeight,
            Content = new StackPanel { Children = { listBox, new Border { Height = ListHeight * 4 } } }
        };

        IncrementalLoading.SetCommand(page, new RelayCommand(() => pageLoadCount++));

        using var window = ControlWindow.Show(page);

        // Act
        ScrollToRemainingHeight(FindScrollViewer(listBox), remainingHeight: 0);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(listLoadCount).IsEqualTo(1);
            await Assert.That(pageLoadCount).IsEqualTo(0);
        }
    }

    [Test]
    public async Task Command_VirtualizingItemsControlScrolledNearTheEnd_ExecutesTheCommand()
    {
        // Arrange
        var loadCount = 0;
        var itemsControl = new VirtualizingItemsControl
        {
            Width = 280,
            Height = ListHeight,
            ItemsSource = Enumerable.Range(start: 0, LongListCount),
            ItemTemplate = new FuncDataTemplate<int>((_, _) => new Border { Width = 240, Height = 40 })
        };

        IncrementalLoading.SetCommand(itemsControl, new RelayCommand(() => loadCount++));

        using var window = ControlWindow.Show(itemsControl);

        // Act
        ScrollToRemainingHeight(FindScrollViewer(itemsControl), remainingHeight: 0);

        // Assert
        await Assert.That(loadCount).IsEqualTo(1);
    }

    [Test]
    public async Task Command_ScrollAfterClear_DoesNotExecuteTheCommand()
    {
        // Arrange
        var loadCount = 0;
        var listBox = CreateListBox(Enumerable.Range(start: 0, LongListCount), new RelayCommand(() => loadCount++));

        using var window = ControlWindow.Show(listBox);

        // Act
        listBox.ClearValue(IncrementalLoading.CommandProperty);
        ScrollToRemainingHeight(FindScrollViewer(listBox), remainingHeight: 0);

        // Assert
        await Assert.That(loadCount).IsEqualTo(0);
    }

    private static ListBox CreateListBox(IEnumerable<int> items, ICommand? command)
    {
        var listBox = new ListBox
        {
            Width = 280,
            Height = ListHeight,
            ItemsSource = items
        };

        IncrementalLoading.SetCommand(listBox, command);
        return listBox;
    }

    private static void AddPage(ObservableCollection<int> items)
    {
        var firstItem = items.Count;
        for (var item = firstItem; item < firstItem + PageSize; item++)
        {
            items.Add(item);
        }
    }

    /// <summary>
    ///     Renders the specified number of frames and runs the dispatcher jobs after each frame.
    /// </summary>
    /// <remarks>
    ///     A load that the scroll viewer starts after a layout pass changes the layout of the next frame.
    /// </remarks>
    private static void RenderFrames(int count)
    {
        for (var frame = 0; frame < count; frame++)
        {
            AvaloniaHeadlessPlatform.ForceRenderTimerTick();
            Dispatcher.UIThread.RunJobs();
        }
    }

    private static ScrollViewer FindScrollViewer(TemplatedControl control)
    {
        return control.GetTemplateDescendants().OfType<ScrollViewer>().Single();
    }

    private static double RemainingHeight(ScrollViewer scrollViewer)
    {
        return scrollViewer.Extent.Height - scrollViewer.Viewport.Height - scrollViewer.Offset.Y;
    }

    /// <summary>
    ///     Scrolls until the content below the viewport has the specified height and runs the layout.
    /// </summary>
    private static void ScrollToRemainingHeight(ScrollViewer scrollViewer, double remainingHeight)
    {
        scrollViewer.Offset = new Vector(x: 0, scrollViewer.Extent.Height - scrollViewer.Viewport.Height - remainingHeight);
        Dispatcher.UIThread.RunJobs();
    }
}
