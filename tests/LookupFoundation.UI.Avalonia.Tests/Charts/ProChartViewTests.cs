using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
using LookupFoundation.UI.Avalonia.Tests.Theme;
using LookupFoundation.UI.Avalonia.Theme;
using ProCharts;
using ProCharts.Avalonia;
using ProCharts.Skia;
using SkiaSharp;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Charts;

[TestExecutor<HeadlessTestExecutor>]
internal sealed class ProChartViewTests
{
    [Test]
    public async Task ItemClicked_SpaceAboveLowColumn_ReportsThatColumn()
    {
        // Arrange
        var chart = ChartFixtures.CreateColumnChart(new ChartRange("0 to 10", 100), new ChartRange("10 to 20", 1), new ChartRange("20 to 30", 50));
        chart.IsItemClickEnabled = true;
        var clicks = new List<ChartItemClickedEventArgs>();
        chart.ItemClicked += (_, eventArgs) => clicks.Add(eventArgs);
        using var window = ControlWindow.Show(chart);

        // Act
        window.Click(new Point(150, 5));

        // Assert
        await Assert.That(clicks).HasSingleItem();
        await Assert.That(clicks[0].Hit.PointIndex).IsEqualTo(1);
        await Assert.That(clicks[0].Hit.Category).IsEqualTo("10 to 20");
        await Assert.That(clicks[0].Hit.Value).IsEqualTo(1);
        await Assert.That(clicks[0].KeyModifiers).IsEqualTo(KeyModifiers.None);
    }

    [Test]
    public async Task ItemClicked_ClickDisabled_RaisesNothing()
    {
        // Arrange
        var chart = ChartFixtures.CreateColumnChart(new ChartRange("0 to 10", 100));
        var clickCount = 0;
        chart.ItemClicked += (_, _) => clickCount++;
        using var window = ControlWindow.Show(chart);

        // Act
        window.Click(chart);
        window.Press(Key.Tab);
        window.Press(Key.Enter);

        // Assert
        await Assert.That(clickCount).IsEqualTo(0);
        await Assert.That(chart.IsKeyboardFocusWithin).IsFalse();
    }

    [Test]
    public async Task ItemClicked_ReleaseOutsideColumn_RaisesNothing()
    {
        // Arrange
        var chart = ChartFixtures.CreateColumnChart(new ChartRange("0 to 10", 100), new ChartRange("10 to 20", 100));
        chart.IsItemClickEnabled = true;
        var clickCount = 0;
        chart.ItemClicked += (_, _) => clickCount++;
        using var window = ControlWindow.Show(chart);

        // Act
        window.Window.MouseDown(new Point(50, 50), MouseButton.Left);
        window.Window.MouseUp(new Point(250, 50), MouseButton.Left);

        // Assert
        await Assert.That(clickCount).IsEqualTo(0);
    }

    [Test]
    public async Task ItemClicked_KeyboardOnFocusedColumn_ReportsColumnAndModifiers()
    {
        // Arrange
        var chart = ChartFixtures.CreateColumnChart(new ChartRange("0 to 10", 100), new ChartRange("10 to 20", 1), new ChartRange("20 to 30", 50));
        chart.IsItemClickEnabled = true;
        var clicks = new List<ChartItemClickedEventArgs>();
        chart.ItemClicked += (_, eventArgs) => clicks.Add(eventArgs);
        using var window = ControlWindow.Show(chart);

        // Act
        window.Press(Key.Tab);
        window.Press(Key.Right);
        window.Press(Key.Enter, RawInputModifiers.Shift);
        window.Press(Key.End);
        window.Press(Key.Space);

        // Assert
        await Assert.That(clicks.Select(click => click.Hit.PointIndex)).IsEquivalentTo([1, 2]);
        await Assert.That(clicks[0].KeyModifiers).IsEqualTo(KeyModifiers.Shift);
    }

    [Test]
    public async Task Focus_TabThroughTwoCharts_VisitsOneColumnOfEachChart()
    {
        // Arrange
        var firstChart = ChartFixtures.CreateColumnChart(new ChartRange("0 to 10", 100), new ChartRange("10 to 20", 1));
        var secondChart = ChartFixtures.CreateColumnChart(new ChartRange("0 to 10", 100), new ChartRange("10 to 20", 1));
        firstChart.IsItemClickEnabled = true;
        secondChart.IsItemClickEnabled = true;
        using var window = ControlWindow.Show(new StackPanel { Children = { firstChart, secondChart } });

        // Act
        window.Press(Key.Tab);
        window.Press(Key.Right);
        window.Press(Key.Tab);
        var isSecondChartFocused = secondChart.IsKeyboardFocusWithin;
        window.Press(Key.Tab, RawInputModifiers.Shift);

        // Assert
        await Assert.That(isSecondChartFocused).IsTrue();
        await Assert.That(GetItem(firstChart, 1).IsFocused).IsTrue();
    }

    [Test]
    public async Task Focus_KeyboardNavigation_OpensToolTipOfFocusedColumn()
    {
        // Arrange
        var chart = ChartFixtures.CreateColumnChart(new ChartRange("0 to 10", 1200), new ChartRange("10 to 20", 1));
        chart.IsItemClickEnabled = true;
        using var window = ControlWindow.Show(chart);

        // Act
        window.Press(Key.Tab);
        window.Press(Key.Right);

        // Assert
        await Assert.That(ToolTip.GetIsOpen(GetItem(chart, 0))).IsFalse();
        await Assert.That(ToolTip.GetIsOpen(GetItem(chart, 1))).IsTrue();
        await Assert.That(ToolTip.GetTip(GetItem(chart, 0))).IsEqualTo($"0 to 10: {1200:N0}");
    }

    [Test]
    public async Task ToolTip_PointerOverColumn_FormatsNumberWithUnit()
    {
        // Arrange
        var chart = ChartFixtures.CreateColumnChart(new ChartRange("Walls", 38.05882352941177));
        chart.ChartModel!.ValueAxis.ValueFormat = new ChartValueFormat { MaximumFractionDigits = 1, Suffix = " m²" };
        using var window = ControlWindow.Show(chart);

        // Act
        window.Window.MouseMove(new Point(150, 50));

        // Assert
        await Assert.That(ToolTip.GetTip(chart)).IsEqualTo($"Walls: {38.1:N1} m²");
    }

    [Test]
    public async Task ToolTip_SeveralSeriesWithoutName_StartsWithSeries()
    {
        // Arrange
        var chart = ChartFixtures.CreateColumnChart(new ChartRange("0 to 10", 1));
        chart.ChartModel!.DataSource = new SeriesDataSource(["0 to 10"], [5], [7]);
        chart.ChartModel.Legend.IsVisible = false;
        using var window = ControlWindow.Show(chart);

        // Act
        window.Window.MouseMove(new Point(200, 60));

        // Assert
        await Assert.That(ToolTip.GetTip(chart)).IsEqualTo("Series 2 - 0 to 10: 7");
    }

    [Test]
    public async Task ToolTip_ColumnWithoutNumber_StaysEmptyAndRaisesNoClick()
    {
        // Arrange
        var chart = ChartFixtures.CreateColumnChart(new ChartRange("0 to 10", 1));
        chart.ChartModel!.DataSource = new SeriesDataSource(["0 to 10", "10 to 20"], [5, null]);
        chart.IsItemClickEnabled = true;
        var clickCount = 0;
        chart.ItemClicked += (_, _) => clickCount++;
        using var window = ControlWindow.Show(chart);

        // Act
        window.Click(new Point(225, 50));
        window.Press(Key.Tab);
        window.Press(Key.Right);
        window.Press(Key.Enter);

        // Assert
        await Assert.That(ToolTip.GetTip(chart)).IsNull();
        await Assert.That(ToolTip.GetTip(GetItem(chart, 1))).IsEqualTo("10 to 20");
        await Assert.That(clickCount).IsEqualTo(0);
    }

    [Test]
    public async Task Render_DarkVariant_DrawsColumnInColorOfVariant()
    {
        // Arrange
        var application = Application.Current!;
        application.RequestedThemeVariant = ThemeVariant.Light;
        var chart = ChartFixtures.CreateColumnChart(new ChartRange("0 to 10", 100));
        using var window = ControlWindow.Show(chart);
        var (lightPixels, lightStride) = window.Capture();

        // Act
        application.RequestedThemeVariant = ThemeVariant.Dark;
        Dispatcher.UIThread.RunJobs();
        var (darkPixels, darkStride) = window.Capture();

        // Assert
        var darkColor = ReadPixel(darkPixels, darkStride, x: 150, y: 50);
        await Assert.That(darkColor).IsNotEqualTo(ReadPixel(lightPixels, lightStride, x: 150, y: 50));
        await Assert.That(darkColor).IsEqualTo(((ISolidColorBrush)chart.Fill!).Color);
    }

    [Test]
    public async Task Render_AccentColorChanged_DrawsColumnInAccentColor()
    {
        // Arrange
        var application = Application.Current!;
        application.RequestedThemeVariant = ThemeVariant.Light;
        var chart = ChartFixtures.CreateColumnChart(new ChartRange("0 to 10", 100));
        using var window = ControlWindow.Show(chart);
        window.Capture();

        // Act
        application.Resources["SystemAccentColorDark1"] = Colors.Lime;
        application.Resources["SystemAccentColor"] = Colors.Lime;
        Dispatcher.UIThread.RunJobs();
        var (pixels, stride) = window.Capture();

        // Assert
        await Assert.That(ReadPixel(pixels, stride, x: 150, y: 50)).IsEqualTo(Colors.Lime);
    }

    [Test]
    [Arguments(0.0, false)]
    [Arguments(0.001, true)]
    [Arguments(1.0, true)]
    public async Task Render_SmallestNumber_DrawsColumnOnlyAboveZero(double value, bool isDrawn)
    {
        // Arrange
        Application.Current!.RequestedThemeVariant = ThemeVariant.Light;
        var chart = ChartFixtures.CreateColumnChart(new ChartRange("0 to 10", value), new ChartRange("10 to 20", 1000));
        using var window = ControlWindow.Show(chart);

        // Act
        var (pixels, stride) = window.Capture();

        // Assert
        await Assert.That(ReadPixel(pixels, stride, x: 75, y: 98) != Colors.White).IsEqualTo(isDrawn);
    }

    [Test]
    public async Task ChartModel_DataAppended_UpdatesOpenChart()
    {
        // Arrange
        var chart = ChartFixtures.CreateColumnChart(new ChartRange("0 to 10", 1), new ChartRange("10 to 20", 2));
        chart.IsItemClickEnabled = true;
        var clicks = new List<string?>();
        chart.ItemClicked += (_, eventArgs) => clicks.Add(eventArgs.Hit.Category);
        using var window = ControlWindow.Show(chart);
        window.Press(Key.Tab);

        // Act
        ((StreamingChartDataSource)chart.ChartModel!.DataSource!).AppendRange(ChartFixtures.CreateSamples(new ChartRange("20 to 30", 4)));
        Dispatcher.UIThread.RunJobs();
        window.Click(new Point(290, 50));

        // Assert
        await Assert.That(clicks).HasSingleItem();
        await Assert.That(clicks[0]).IsEqualTo("20 to 30");
    }

    [Test]
    public async Task Focus_ClickOnColumn_FocusesThatColumn()
    {
        // Arrange
        var chart = ChartFixtures.CreateColumnChart(new ChartRange("0 to 10", 100), new ChartRange("10 to 20", 1), new ChartRange("20 to 30", 50));
        chart.IsItemClickEnabled = true;
        using var window = ControlWindow.Show(chart);

        // Act
        window.Click(new Point(150, 5));

        // Assert
        await Assert.That(GetItem(chart, 1).IsFocused).IsTrue();
        await Assert.That(ToolTip.GetIsOpen(GetItem(chart, 1))).IsFalse();
    }

    [Test]
    public async Task ItemClicked_TwoClicksInRow_ReportsBothClicks()
    {
        // Arrange
        var chart = ChartFixtures.CreateColumnChart(new ChartRange("0 to 10", 100), new ChartRange("10 to 20", 100));
        chart.IsItemClickEnabled = true;
        var clickCount = 0;
        chart.ItemClicked += (_, _) => clickCount++;
        using var window = ControlWindow.Show(chart);

        // Act
        window.Click(new Point(50, 50));
        window.Click(new Point(50, 50));

        // Assert
        await Assert.That(clickCount).IsEqualTo(2);
    }

    [Test]
    public async Task ToolTipFormatter_PointerAndKeyboard_FormatsBothToolTips()
    {
        // Arrange
        var chart = ChartFixtures.CreateColumnChart(new ChartRange("0 to 10", 100));
        chart.IsItemClickEnabled = true;
        chart.ToolTipFormatter = hit => $"{hit.Value} walls from {hit.Category}";
        using var window = ControlWindow.Show(chart);

        // Act
        window.Window.MouseMove(new Point(150, 50));
        window.Press(Key.Tab);

        // Assert
        await Assert.That(ToolTip.GetTip(chart)).IsEqualTo("100 walls from 0 to 10");
        await Assert.That(ToolTip.GetTip(GetItem(chart, 0))).IsEqualTo("100 walls from 0 to 10");
    }

    [Test]
    [Arguments(0.0, 0.0)]
    [Arguments(0.05123456789, 0.0512)]
    [Arguments(38.05882352941177, 38.06)]
    [Arguments(1200.0, 1200.0)]
    public async Task ToolTip_NumberWithoutFormat_RoundsNumber(double value, double expectedValue)
    {
        // Arrange
        var chart = ChartFixtures.CreateColumnChart(new ChartRange("0 to 10", value));
        using var window = ControlWindow.Show(chart);

        // Act
        window.Window.MouseMove(new Point(150, 50));

        // Assert
        await Assert.That(ToolTip.GetTip(chart)).IsEqualTo($"0 to 10: {expectedValue:#,##0.####}");
    }

    [Test]
    public async Task Render_PointerOverColumn_DrawsOnlyThatColumnInHoverColor()
    {
        // Arrange
        Application.Current!.RequestedThemeVariant = ThemeVariant.Light;
        var chart = ChartFixtures.CreateColumnChart(new ChartRange("0 to 10", 100), new ChartRange("10 to 20", 100));
        using var window = ControlWindow.Show(chart);
        var (restPixels, restStride) = window.Capture();

        // Act
        window.Window.MouseMove(new Point(75, 50));
        var (pixels, stride) = window.Capture();

        // Assert
        await Assert.That(ReadPixel(pixels, stride, x: 75, y: 50)).IsNotEqualTo(ReadPixel(restPixels, restStride, x: 75, y: 50));
        await Assert.That(ReadPixel(pixels, stride, x: 225, y: 50)).IsEqualTo(ReadPixel(restPixels, restStride, x: 225, y: 50));
    }

    [Test]
    public async Task ChartStyle_ColorOfTheme_ReplacesColorOfControlThemeAtRestAndUnderPointer()
    {
        // Arrange
        Application.Current!.RequestedThemeVariant = ThemeVariant.Dark;
        var chart = ChartFixtures.CreateColumnChart(new ChartRange("0 to 10", 100));
        chart.ChartStyle = new SkiaChartStyle { Theme = new SkiaChartTheme { SeriesColors = [SKColors.Lime] } };
        using var window = ControlWindow.Show(chart);
        var (restPixels, restStride) = window.Capture();

        // Act
        window.Window.MouseMove(new Point(150, 50));
        var (pixels, stride) = window.Capture();

        // Assert
        await Assert.That(ReadPixel(restPixels, restStride, x: 150, y: 50)).IsEqualTo(Colors.Lime);
        await Assert.That(ReadPixel(pixels, stride, x: 150, y: 50)).IsEqualTo(Colors.Lime);
    }

    [Test]
    public async Task ChartStyle_SeriesColors_ReplacesColorOfControlTheme()
    {
        // Arrange
        var chart = ChartFixtures.CreateColumnChart(new ChartRange("0 to 10", 100));
        chart.ChartStyle = new SkiaChartStyle { SeriesColors = [SKColors.Lime] };
        using var window = ControlWindow.Show(chart);

        // Act
        var (pixels, stride) = window.Capture();

        // Assert
        await Assert.That(ReadPixel(pixels, stride, x: 150, y: 50)).IsEqualTo(Colors.Lime);
    }

    [Test]
    public async Task Focus_NumbersReplaced_StaysOnColumn()
    {
        // Arrange
        var chart = ChartFixtures.CreateColumnChart(new ChartRange("0 to 10", 100), new ChartRange("10 to 20", 1));
        chart.IsItemClickEnabled = true;
        using var window = ControlWindow.Show(chart);
        window.Press(Key.Tab);
        window.Press(Key.Right);

        // Act
        var dataSource = new StreamingChartDataSource(capacity: 2, name: null, ChartSeriesKind.Column);
        dataSource.AppendRange(ChartFixtures.CreateSamples(new ChartRange("0 to 10", 5), new ChartRange("10 to 20", 6)));
        chart.ChartModel!.DataSource = dataSource;
        Dispatcher.UIThread.RunJobs();

        // Assert
        await Assert.That(GetItem(chart, 1).IsFocused).IsTrue();
        await Assert.That(ControlAutomationPeer.CreatePeerForElement(GetItem(chart, 1)).GetName()).IsEqualTo("10 to 20: 6");
    }

    [Test]
    public async Task IsItemClickEnabled_LineChart_LeavesChartWithoutFocusAndItems()
    {
        // Arrange
        var chart = ChartFixtures.CreateChart(ChartSeriesKind.Line, height: 101, new ChartRange("0 to 10", 100), new ChartRange("10 to 20", 1));
        chart.IsItemClickEnabled = true;
        var clickCount = 0;
        chart.ItemClicked += (_, _) => clickCount++;
        using var window = ControlWindow.Show(chart);

        // Act
        window.Click(chart);
        window.Press(Key.Tab);

        // Assert
        await Assert.That(clickCount).IsEqualTo(0);
        await Assert.That(chart.Focusable).IsFalse();
        await Assert.That(ControlAutomationPeer.CreatePeerForElement(chart).GetChildren()).IsEmpty();
    }

    [Test]
    public async Task Measure_DensityOfOpenBarChartChanged_RequestsHeightOfButtonForEachBar()
    {
        // Arrange
        var chart = ChartFixtures.CreateBarChart(new ChartRange("Interior", 100), new ChartRange("Exterior", 1));
        using var window = ControlWindow.Show(chart);
        var normalHeight = chart.Bounds.Height;

        // Act
        ThemeLookup.FindTheme(Application.Current!).DensityStyle = DensityStyle.Compact;
        Dispatcher.UIThread.RunJobs();

        // Assert
        await Assert.That(normalHeight).IsEqualTo(64);
        await Assert.That(chart.Bounds.Height).IsEqualTo(56);
    }

    [Test]
    public async Task Render_BarWithLongName_DrawsBarOverFullWidth()
    {
        // Arrange
        Application.Current!.RequestedThemeVariant = ThemeVariant.Light;
        var chart = ChartFixtures.CreateBarChart(new ChartRange(new string('W', 200), 100));
        using var window = ControlWindow.Show(chart);

        // Act
        var (pixels, stride) = window.Capture();

        // Assert
        await Assert.That(ReadPixel(pixels, stride, x: 200, y: 30)).IsEqualTo(((ISolidColorBrush)chart.Fill!).Color);
    }

    [Test]
    public async Task Render_Disabled_DrawsColumnInDisabledColor()
    {
        // Arrange
        Application.Current!.RequestedThemeVariant = ThemeVariant.Light;
        var chart = ChartFixtures.CreateColumnChart(new ChartRange("0 to 10", 100));
        using var window = ControlWindow.Show(chart);
        var (restPixels, restStride) = window.Capture();

        // Act
        chart.IsEnabled = false;
        Dispatcher.UIThread.RunJobs();
        var (pixels, stride) = window.Capture();

        // Assert
        await Assert.That(ReadPixel(pixels, stride, x: 150, y: 50)).IsNotEqualTo(ReadPixel(restPixels, restStride, x: 150, y: 50));
    }

    [Test]
    public async Task AutomationPeer_ClickableColumn_HasNameAndInvokes()
    {
        // Arrange
        var chart = ChartFixtures.CreateColumnChart(new ChartRange("0 to 10", 7), new ChartRange("10 to 20", 1));
        chart.IsItemClickEnabled = true;
        var clicks = new List<int>();
        chart.ItemClicked += (_, eventArgs) => clicks.Add(eventArgs.Hit.PointIndex);
        using var window = ControlWindow.Show(chart);

        // Act
        var chartPeer = ControlAutomationPeer.CreatePeerForElement(chart);
        var peers = chartPeer.GetChildren();
        Dispatcher.UIThread.RunJobs();
        peers[1].GetProvider<IInvokeProvider>()!.Invoke();

        // Assert
        await Assert.That(chartPeer.GetAutomationControlType()).IsEqualTo(AutomationControlType.List);
        await Assert.That(peers.Select(peer => peer.GetName())).IsEquivalentTo(["0 to 10: 7", "10 to 20: 1"]);
        await Assert.That(peers[0].GetAutomationControlType()).IsEqualTo(AutomationControlType.ListItem);
        await Assert.That(peers[0].GetBoundingRectangle().Width).IsEqualTo(150);
        await Assert.That(clicks).IsEquivalentTo([1]);
    }

    private static ChartItem GetItem(ProChartView chart, int index)
    {
        return (ChartItem)chart.GetVisualChildren().ElementAt(index);
    }

    private static Color ReadPixel(byte[] pixels, int stride, int x, int y)
    {
        var offset = y * stride + x * 4;

        return Color.FromRgb(pixels[offset + 2], pixels[offset + 1], pixels[offset]);
    }

    private sealed class SeriesDataSource(IReadOnlyList<string?> categories, params IReadOnlyList<IReadOnlyList<double?>> series) : IChartDataSource
    {
        public event EventHandler? DataInvalidated
        {
            add { }
            remove { }
        }

        public ChartDataSnapshot BuildSnapshot(ChartDataRequest request)
        {
            return new ChartDataSnapshot(categories, [.. series.Select(values => new ChartSeriesSnapshot(name: null, ChartSeriesKind.Column, values))]);
        }
    }
}
