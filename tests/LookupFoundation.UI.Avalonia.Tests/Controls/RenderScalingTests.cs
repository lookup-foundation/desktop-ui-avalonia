using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Headless;
using Avalonia.Layout;
using Avalonia.Threading;
using Avalonia.VisualTree;
using LookupFoundation.UI.Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Icons;
using LookupFoundation.UI.Avalonia.Tests.Theme;
using LookupFoundation.UI.Avalonia.Theme;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Controls;

/// <summary>
///     Tests the layout of the controls at render scalings from 1.25 to 2, where the layout rounds each bound to a device pixel.
/// </summary>
/// <remarks>
///     A device pixel is four fifths of a layout pixel at a scaling of 1.25, two thirds at 1.5, four sevenths at 1.75, and half at 2.
///     The layout rounds the size of each element up to a whole device pixel.
///     The widths of the tests divide into fractions of a device pixel.
/// </remarks>
[TestExecutor<HeadlessTestExecutor>]
public sealed class RenderScalingTests
{
    /// <summary>
    ///     The error of the floating-point arithmetic of the layout.
    /// </summary>
    private const double ArithmeticTolerance = 1e-9;

    [Test]
    [Arguments(1.5)]
    [Arguments(2d)]
    public async Task AdaptiveGrid_FractionalColumnWidth_KeepsTheColumnsAndTheSpacingWithinADevicePixel(double scaling)
    {
        // Arrange
        const double width = 600;
        const double columnSpacing = 5;
        var grid = new AdaptiveGrid
        {
            Width = width,
            MinItemWidth = 134,
            ColumnSpacing = columnSpacing,
            RowSpacing = 5
        };

        for (var index = 0; index < 8; index++)
        {
            grid.Children.Add(new Border { Height = 134 });
        }

        // Act
        using var window = ShowScaled(grid, scaling);

        // Assert
        var devicePixel = 1 / scaling + ArithmeticTolerance;
        var firstRow = grid.Children.Where(child => child.Bounds.Y == 0).ToList();
        using (Assert.Multiple())
        {
            await Assert.That(firstRow.Count).IsEqualTo(4);
            await Assert.That(grid.Children.Select(child => child.Bounds.Y).Distinct().Count()).IsEqualTo(2);
            await Assert.That(firstRow.Zip(firstRow.Skip(1)).Select(pair => pair.Second.Bounds.X - pair.First.Bounds.Right)).All().Satisfy(gap => gap.IsEqualTo(columnSpacing).Within(devicePixel));
            await Assert.That(firstRow.Max(child => child.Bounds.Width) - firstRow.Min(child => child.Bounds.Width)).IsLessThanOrEqualTo(devicePixel);
            await Assert.That(firstRow[^1].Bounds.Right).IsEqualTo(width).Within(devicePixel).Because("the layout rounds the width of each column up to a device pixel");
        }
    }

    [Test]
    [Arguments(1.5)]
    [Arguments(2d)]
    public async Task EqualPanel_FractionalChildWidth_SharesTheWidthWithinADevicePixel(double scaling)
    {
        // Arrange
        const double width = 301;
        const double spacing = 2;
        var panel = new EqualPanel
        {
            Width = width,
            Spacing = spacing,
            Children = { new Border { MinWidth = 40 }, new Border { MinWidth = 80 }, new Border { MinWidth = 60 } }
        };

        // Act
        using var window = ShowScaled(panel, scaling);

        // Assert
        var devicePixel = 1 / scaling + ArithmeticTolerance;
        var children = panel.Children.ToList();
        using (Assert.Multiple())
        {
            await Assert.That(children.Max(child => child.Bounds.Width) - children.Min(child => child.Bounds.Width)).IsLessThanOrEqualTo(devicePixel);
            await Assert.That(children.Zip(children.Skip(1)).Select(pair => pair.Second.Bounds.X - pair.First.Bounds.Right)).All().Satisfy(gap => gap.IsEqualTo(spacing).Within(devicePixel));
            await Assert.That(children[^1].Bounds.Right).IsEqualTo(width).Within(devicePixel);
        }
    }

    [Test]
    [Arguments(1.25, 168d, 168d / 10)]
    [Arguments(1.5, 200d, 40d)]
    [Arguments(1.5, 200d, 200d / 6)]
    [Arguments(1.75, 200d, 200d / 7)]
    [Arguments(2d, 200d, 40d)]
    [Arguments(2d, 200d, 200d / 6)]
    public async Task VirtualizingWrapPanel_ScrolledToTheEnd_RealizesTheLastItemAtTheBottomOfTheExtent(double scaling, double listLength, double itemLength)
    {
        // Arrange
        const int itemCount = 1000;
        var panel = new VirtualizingWrapPanel();
        var itemsControl = new ItemsControl
        {
            ItemsSource = Enumerable.Range(start: 0, itemCount).ToArray(),
            ItemsPanel = new FuncTemplate<Panel?>(() => panel),
            ItemTemplate = new FuncDataTemplate<int>((_, _) => new Border { Width = itemLength, Height = itemLength })
        };

        var scrollViewer = new ScrollViewer
        {
            Width = listLength,
            Height = listLength,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
            VerticalScrollBarVisibility = ScrollBarVisibility.Hidden,
            Content = itemsControl
        };

        using var window = ShowScaled(scrollViewer, scaling);
        var itemsPerRow = panel.Children.Count(child => child is { IsVisible: true, Bounds.Y: 0 });
        var rowHeight = panel.Children[0].Bounds.Height;

        // Act
        scrollViewer.ScrollToEnd();
        Dispatcher.UIThread.RunJobs();

        // Assert
        var devicePixel = 1 / scaling + ArithmeticTolerance;
        var lastItemBottom = itemsControl.ContainerFromIndex(itemCount - 1)?.Bounds.Bottom ?? 0;
        using (Assert.Multiple())
        {
            await Assert.That(scrollViewer.Extent.Height).IsEqualTo(Math.Ceiling((double)itemCount / itemsPerRow) * rowHeight).Within(devicePixel).Because("the extent counts the items of a row that the panel arranges");
            await Assert.That(panel.LastRealizedIndex).IsEqualTo(itemCount - 1);
            await Assert.That(lastItemBottom).IsEqualTo(scrollViewer.Extent.Height).Within(devicePixel);
        }
    }

    [Test]
    [Arguments("", false, 1.25)]
    [Arguments("", false, 1.5)]
    [Arguments("", false, 1.75)]
    [Arguments("", false, 2d)]
    [Arguments("", true, 1.25)]
    [Arguments("", true, 1.5)]
    [Arguments("", true, 1.75)]
    [Arguments("", true, 2d)]
    [Arguments("clearButton", false, 1.25)]
    [Arguments("clearButton", false, 1.5)]
    [Arguments("clearButton", false, 1.75)]
    [Arguments("clearButton", false, 2d)]
    public async Task TextBox_EachClassAndScaling_KeepsTheHeightOfAScalingOf1ToADevicePixel(string classes, bool hasIcon, double scaling)
    {
        // Arrange
        var unscaledTextBox = CreateTextBox(classes, hasIcon);
        var scaledTextBox = CreateTextBox(classes, hasIcon);
        double unscaledHeight;
        using (ControlWindow.Show(unscaledTextBox))
        {
            unscaledHeight = unscaledTextBox.Bounds.Height;
        }

        // Act
        using var window = ShowScaled(scaledTextBox, scaling);

        // Assert
        var icon = scaledTextBox.GetVisualDescendants().OfType<SymbolIcon>().FirstOrDefault();
        using (Assert.Multiple())
        {
            await Assert.That(scaledTextBox.Bounds.Height).IsEqualTo(unscaledHeight).Within(1 / scaling + ArithmeticTolerance);
            if (icon is not null)
            {
                await Assert.That(VerticalCenterIn(icon, scaledTextBox)).IsEqualTo(scaledTextBox.Bounds.Height / 2).Within(1 / scaling + ArithmeticTolerance);
            }
        }
    }

    [Test]
    [Arguments(DensityStyle.Normal, 1.25, 32d)]
    [Arguments(DensityStyle.Normal, 1.5, 32d)]
    [Arguments(DensityStyle.Normal, 1.75, 32d)]
    [Arguments(DensityStyle.Normal, 2d, 32d)]
    [Arguments(DensityStyle.Compact, 1.25, 24d)]
    [Arguments(DensityStyle.Compact, 1.5, 24d)]
    [Arguments(DensityStyle.Compact, 1.75, 24d)]
    [Arguments(DensityStyle.Compact, 2d, 24d)]
    public async Task TextBox_FocusedWithAnIconInEachDensityAndScaling_KeepsTheHeightAndCentersTheSymbolAndTheClearButton(DensityStyle density, double scaling, double expectedHeight)
    {
        // Arrange
        var theme = ThemeLookup.FindTheme(Application.Current!);
        var textBox = CreateTextBox("clearButton", hasIcon: true);

        theme.DensityStyle = density;
        using var window = ShowScaled(textBox, scaling);

        // Act
        textBox.Focus();
        Dispatcher.UIThread.RunJobs();

        // Assert
        var devicePixel = 1 / scaling + ArithmeticTolerance;
        var symbol = (SymbolIcon)textBox.InnerLeftContent!;
        var button = (Button)textBox.InnerRightContent!;
        using (Assert.Multiple())
        {
            await Assert.That(textBox.Bounds.Height).IsEqualTo(expectedHeight).Within(devicePixel);
            await Assert.That(VerticalCenterIn(symbol, textBox)).IsEqualTo(expectedHeight / 2).Within(devicePixel);
            await Assert.That(VerticalCenterIn(button, textBox)).IsEqualTo(expectedHeight / 2).Within(devicePixel);
        }
    }

    private static ControlWindow ShowScaled(Control content, double scaling)
    {
        var window = ControlWindow.Show(content, width: 800);
        window.Window.SetRenderScaling(scaling);
        Dispatcher.UIThread.RunJobs();

        return window;
    }

    private static TextBox CreateTextBox(string classes, bool hasIcon)
    {
        var textBox = new TextBox
        {
            Width = 201,
            Text = "Text"
        };

        if (hasIcon)
        {
            textBox.InnerLeftContent = new SymbolIcon { Symbol = Symbol.Search };
        }

        textBox.Classes.AddRange(classes.Split(' ', StringSplitOptions.RemoveEmptyEntries));
        return textBox;
    }

    private static double VerticalCenterIn(Visual visual, Visual ancestor)
    {
        return visual.TranslatePoint(new Point(x: 0, visual.Bounds.Height / 2), ancestor)!.Value.Y;
    }
}
