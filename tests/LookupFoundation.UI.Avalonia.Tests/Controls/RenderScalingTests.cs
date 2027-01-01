using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Threading;
using Avalonia.VisualTree;
using LookupFoundation.UI.Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Icons;
using LookupFoundation.UI.Avalonia.Tests.Theme;
using LookupFoundation.UI.Avalonia.Theme;
using TUnit.Assertions.Enums;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Controls;

/// <summary>
///     Tests the layout of the controls at render scalings from 1 to 2, where the layout rounds each bound to a device pixel.
/// </summary>
/// <remarks>
///     A device pixel is four fifths of a layout pixel at a scaling of 1.25, two thirds at 1.5, four sevenths at 1.75, and half at 2.
///     The layout rounds the size of each element up to a whole device pixel.
///     The widths of the tests divide into fractions of a device pixel.
/// </remarks>
[TestExecutor<HeadlessTestExecutor>]
internal sealed class RenderScalingTests
{
    /// <summary>
    ///     The error of the floating-point arithmetic of the layout.
    /// </summary>
    private const double ArithmeticTolerance = 1e-9;

    private const double WindowWidth = 800;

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
        using var window = ControlWindow.Show(grid, WindowWidth, scaling: scaling);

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
        using var window = ControlWindow.Show(panel, WindowWidth, scaling: scaling);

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
    [Arguments(1.25)]
    [Arguments(1.5)]
    [Arguments(1.75)]
    [Arguments(2d)]
    public async Task EqualPanel_ChildLongerThanTheEqualShare_FitsTheChildrenWithinADevicePixel(double scaling)
    {
        // Arrange
        const double width = 206;
        const double spacing = 2;
        const double longestWidth = 81;
        var panel = new EqualPanel
        {
            Width = width,
            Spacing = spacing,
            Children =
            {
                new Border { Child = new Border { Width = longestWidth } },
                new Border { Child = new Border { Width = 57 } },
                new Border { Child = new Border { Width = 58 } }
            }
        };

        // Act
        using var window = ControlWindow.Show(panel, WindowWidth, scaling: scaling);

        // Assert
        var devicePixel = 1 / scaling + ArithmeticTolerance;
        var children = panel.Children.ToList();
        using (Assert.Multiple())
        {
            await Assert.That(children.Select(child => child.Bounds.Width - ((Border)child).Child!.Bounds.Width)).All().Satisfy(unusedWidth => unusedWidth.IsGreaterThanOrEqualTo(-ArithmeticTolerance)).Because("no child is narrower than its content");
            await Assert.That(children[0].Bounds.Width).IsEqualTo(longestWidth).Within(devicePixel);
            await Assert.That(children[1].Bounds.Width).IsEqualTo(children[2].Bounds.Width).Within(devicePixel);
            await Assert.That(children.Zip(children.Skip(1)).Select(pair => pair.Second.Bounds.X - pair.First.Bounds.Right)).All().Satisfy(gap => gap.IsEqualTo(spacing).Within(devicePixel));
            await Assert.That(children[^1].Bounds.Right).IsEqualTo(width).Within(devicePixel);
        }
    }

    [Test]
    [Arguments(1.25, 128, new[] { 43, 42, 65 }, new[] { 43, 42, 43 })]
    [Arguments(1.5, 202, new[] { 67, 40, 68 }, new[] { 67, 67, 68 })]
    [Arguments(1.75, 210, new[] { 51, 65, 80 }, new[] { 65, 65, 80 })]
    public async Task EqualPanel_ChildNeedsExactlyTheEqualShare_GivesTheOtherChildrenTheSameShare(double scaling, int panelWidth, int[] neededWidths, int[] expectedWidths)
    {
        // Arrange
        var panel = new EqualPanel { Width = panelWidth / scaling };
        panel.Children.AddRange(neededWidths.Select(width => new Border { Child = new Border { Width = width / scaling } }));

        // Act
        using var window = ControlWindow.Show(panel, WindowWidth, scaling: scaling);

        // Assert
        await Assert.That(panel.Children.Select(child => (int)Math.Round(child.Bounds.Width * scaling))).IsEquivalentTo(expectedWidths, CollectionOrdering.Matching);
    }

    [Test]
    [MatrixDataSource]
    public async Task EqualPanel_ChildrenNeedMoreThanThePanel_ArrangesEachShortenedChildInItsMeasuredLength(
        [Matrix(Orientation.Horizontal, Orientation.Vertical)] Orientation orientation,
        [Matrix(HorizontalAlignment.Stretch, HorizontalAlignment.Left)] HorizontalAlignment alignment,
        [Matrix(1d, 1.25, 1.5, 1.75, 2d)] double scaling)
    {
        // Arrange
        double[] neededLengths = [81, 57, 58, 92];
        var isHorizontal = orientation == Orientation.Horizontal;
        var panel = new EqualPanel
        {
            Orientation = orientation,
            HorizontalAlignment = alignment,
            VerticalAlignment = alignment == HorizontalAlignment.Stretch ? VerticalAlignment.Stretch : VerticalAlignment.Top,
            Spacing = 3
        };

        panel.Children.AddRange(neededLengths.Select(length => new MeasuredChild(length)));
        panel.Children.Insert(index: 1, new MeasuredChild(200) { IsVisible = false });

        var host = new Border { Child = panel };
        using var window = ControlWindow.Show(host, WindowWidth, scaling: scaling);

        // Act
        var layouts = Enumerable.Range(start: 20, count: 280).Select(step => step * 1.1).SelectMany(ArrangeChildren).ToArray();

        // Assert
        var shortenedChildren = layouts.Where(child => child.Arranged < child.Needed - ArithmeticTolerance).ToArray();
        using (Assert.Multiple())
        {
            await Assert.That(shortenedChildren).IsNotEmpty();
            await Assert.That(shortenedChildren.Where(child => Math.Abs(child.Arranged - child.Measured) > ArithmeticTolerance)).IsEmpty();
        }

        IEnumerable<(double Host, double Needed, double Measured, double Arranged)> ArrangeChildren(double hostLength)
        {
            host.SetValue(isHorizontal ? Layoutable.WidthProperty : Layoutable.HeightProperty, hostLength);
            window.Window.UpdateLayout();
            return panel.Children.Cast<MeasuredChild>().Where(child => child.IsVisible).Zip(neededLengths, (child, needed) => (hostLength, needed, GetLength(child.AvailableSizes[^1]), GetLength(child.Bounds.Size)));
        }

        double GetLength(Size size)
        {
            return isHorizontal ? size.Width : size.Height;
        }
    }

    [Test]
    [MatrixDataSource]
    public async Task EqualPanel_PanelGrowsByADevicePixel_LengthensOneChildByThePixel([Matrix(Orientation.Horizontal, Orientation.Vertical)] Orientation orientation, [Matrix(1d, 1.25, 1.5, 2d)] double scaling, [Matrix(2, 3, 4, 5, 6)] int childCount)
    {
        // Arrange
        const double spacing = 2;
        double[] neededLengths = [81, 57, 58, 92, 49, 64];
        var isHorizontal = orientation == Orientation.Horizontal;
        var panel = new EqualPanel { Orientation = orientation, Spacing = spacing };
        panel.Children.AddRange(neededLengths.Take(childCount).Select(length => new Border { Child = new Border { Width = length, Height = length } }));

        using var window = ControlWindow.Show(panel, WindowWidth, scaling: scaling);
        var panelLengths = Enumerable.Range((int)(100 * scaling), (int)(500 * scaling)).ToArray();

        // Act
        var layouts = panelLengths.Select(ArrangeChildren).ToArray();
        var layoutsOfTheShrinkingPanel = panelLengths.Reverse().Select(ArrangeChildren).Reverse().ToArray();

        // Assert
        var deviceSpacing = (int)Math.Round(spacing * scaling);
        var neededDeviceLengths = panel.Children.Select(child => ToDevicePixels(isHorizontal ? child.DesiredSize.Width : child.DesiredSize.Height)).ToArray();
        var sufficientLength = neededDeviceLengths.Sum() + deviceSpacing * (childCount - 1);
        using (Assert.Multiple())
        {
            await Assert.That(panelLengths.Skip(1).Zip(layouts, layouts.Skip(1)).Where(step => !IsOneChildLonger(step.Second, step.Third)).Select(step => step.First)).IsEmpty().Because("at each length of the panel, one child has one device pixel more than at the length before");
            await Assert.That(layouts.SelectMany(children => children.Zip(children.Skip(1), (child, next) => next.Start - child.Start - child.Length)).Distinct()).IsEquivalentTo([deviceSpacing]);
            await Assert.That(layouts.Select(children => children[^1].Start + children[^1].Length)).IsEquivalentTo(panelLengths, CollectionOrdering.Matching).Because("the children fill the panel");
            await Assert.That(panelLengths.Zip(layouts, layoutsOfTheShrinkingPanel).Where(step => !step.Second.SequenceEqual(step.Third)).Select(step => step.First)).IsEmpty().Because("a length of the panel has one layout");
            await Assert.That(panelLengths.Zip(layouts).Where(step => step.First >= sufficientLength && step.Second.Zip(neededDeviceLengths).Any(pair => pair.First.Length < pair.Second)).Select(step => step.First)).IsEmpty().Because("each child has the length that it needs if all children fit");
        }

        (int Start, int Length)[] ArrangeChildren(int panelLength)
        {
            panel.SetValue(isHorizontal ? Layoutable.WidthProperty : Layoutable.HeightProperty, panelLength / scaling);
            window.Window.UpdateLayout();
            return panel.Children.Select(child => isHorizontal ? (ToDevicePixels(child.Bounds.X), ToDevicePixels(child.Bounds.Width)) : (ToDevicePixels(child.Bounds.Y), ToDevicePixels(child.Bounds.Height))).ToArray();
        }

        int ToDevicePixels(double length)
        {
            return (int)Math.Round(length * scaling);
        }

        static bool IsOneChildLonger((int Start, int Length)[] children, (int Start, int Length)[] longerChildren)
        {
            var growths = children.Zip(longerChildren, (child, longerChild) => longerChild.Length - child.Length).ToArray();
            return growths.Min() == 0 && growths.Sum() == 1;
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

        using var window = ControlWindow.Show(scrollViewer, WindowWidth, scaling: scaling);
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
        using var window = ControlWindow.Show(scaledTextBox, WindowWidth, scaling: scaling);

        // Assert
        var icon = scaledTextBox.GetVisualDescendants().OfType<SymbolIcon>().FirstOrDefault();
        using (Assert.Multiple())
        {
            await Assert.That(scaledTextBox.Bounds.Height).IsEqualTo(unscaledHeight).Within(1 / scaling + ArithmeticTolerance);
            if (icon is not null)
            {
                await Assert.That(icon.GetBoundsIn(scaledTextBox).Center.Y).IsEqualTo(scaledTextBox.Bounds.Height / 2).Within(1 / scaling + ArithmeticTolerance);
            }
        }
    }

    [Test]
    [Arguments(DensityStyle.Normal, 1.25, 32d)]
    [Arguments(DensityStyle.Normal, 1.5, 32d)]
    [Arguments(DensityStyle.Normal, 1.75, 32d)]
    [Arguments(DensityStyle.Normal, 2d, 32d)]
    [Arguments(DensityStyle.Compact, 1.25, 28d)]
    [Arguments(DensityStyle.Compact, 1.5, 28d)]
    [Arguments(DensityStyle.Compact, 1.75, 28d)]
    [Arguments(DensityStyle.Compact, 2d, 28d)]
    public async Task TextBox_FocusedWithAnIconInEachDensityAndScaling_KeepsTheHeightAndCentersTheSymbolAndTheClearButton(DensityStyle density, double scaling, double expectedHeight)
    {
        // Arrange
        var theme = ThemeLookup.FindTheme(Application.Current!);
        var textBox = CreateTextBox("clearButton", hasIcon: true);

        theme.DensityStyle = density;
        using var window = ControlWindow.Show(textBox, WindowWidth, scaling: scaling);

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
            await Assert.That(symbol.GetBoundsIn(textBox).Center.Y).IsEqualTo(expectedHeight / 2).Within(devicePixel);
            await Assert.That(button.GetBoundsIn(textBox).Center.Y).IsEqualTo(expectedHeight / 2).Within(devicePixel);
        }
    }

    [Test]
    [Arguments(1.5)]
    [Arguments(2d)]
    public async Task Segmented_EqualPanelOfFractionalWidth_GivesTheSegmentsEqualWidthsAndCoversTheSelectedSegment(double scaling)
    {
        // Arrange
        var segmented = CreateSegmented();
        segmented.Width = 301;
        segmented.ItemsPanel = new FuncTemplate<Panel?>(() => new EqualPanel { Spacing = 2 });
        segmented.SelectedIndex = 1;

        // Act
        using var window = ControlWindow.Show(segmented, WindowWidth, scaling: scaling);

        // Assert
        var devicePixel = 1 / scaling + ArithmeticTolerance;
        var segments = segmented.GetRealizedContainers().ToList();
        using (Assert.Multiple())
        {
            await Assert.That(segments.Max(segment => segment.Bounds.Width) - segments.Min(segment => segment.Bounds.Width)).IsLessThanOrEqualTo(devicePixel);
            await AssertSelectedFillCovers(segmented, segmented.ContainerFromIndex(1)!);
        }
    }

    [Test]
    [MatrixDataSource]
    public async Task Segmented_EqualPanelWithWholeTextsGrowsByADevicePixel_MovesTheTextsInOneDirection([Matrix(1d, 1.25, 1.5, 2d)] double scaling, [Matrix(false, true)] bool hasIcons, [Matrix(2, 3, 4, 5, 6)] int segmentCount)
    {
        // Arrange
        string[] texts = ["Documents", "Music", "Videos", "Downloads", "Games", "Pictures"];
        var segmented = new Segmented { HorizontalAlignment = HorizontalAlignment.Stretch, ItemsPanel = new FuncTemplate<Panel?>(() => new EqualPanel { Spacing = 2 }) };
        foreach (var text in texts.Take(segmentCount))
        {
            segmented.Items.Add(new SegmentedItem { Content = text, Icon = hasIcons ? new SymbolIcon { Symbol = Symbol.Folder } : null });
        }

        using var window = ControlWindow.Show(segmented, WindowWidth, scaling: scaling);
        var textBlocks = texts.Take(segmentCount).Select(text => segmented.GetVisualDescendants().OfType<TextBlock>().Single(textBlock => textBlock.Text == text)).ToArray();

        var textWidths = textBlocks.Select(textBlock => textBlock.Bounds.Width).ToArray();
        var controlWidths = Enumerable.Range((int)(100 * scaling), (int)(600 * scaling)).SkipWhile(IsAnyTextTrimmed).ToArray();

        // Act
        var textOffsets = controlWidths.Select(MeasureTextOffsets).ToArray();

        // Assert
        var steps = controlWidths.Skip(1).Zip(textOffsets, textOffsets.Skip(1)).Select(step => (ControlWidth: step.First, Moves: step.Second.Zip(step.Third, (before, after) => after - before).ToArray())).ToArray();
        using (Assert.Multiple())
        {
            await Assert.That(steps.Where(step => step.Moves.Any(move => move is < 0 or > 1)).Select(step => step.ControlWidth)).IsEmpty().Because("a text moves right at most by the device pixel that the control grows");
            await Assert.That(steps.Where(step => step.Moves.Zip(step.Moves.Skip(1)).Any(pair => pair.Second < pair.First)).Select(step => step.ControlWidth)).IsEmpty().Because("two texts don't approach each other while the control grows");
        }

        bool IsAnyTextTrimmed(int controlWidth)
        {
            SetControlWidth(controlWidth);
            return textBlocks.Zip(textWidths, (textBlock, textWidth) => textBlock.Bounds.Width < textWidth - ArithmeticTolerance).Any(isTrimmed => isTrimmed);
        }

        void SetControlWidth(int controlWidth)
        {
            segmented.Width = controlWidth / scaling;
            window.Window.UpdateLayout();
        }

        int[] MeasureTextOffsets(int controlWidth)
        {
            SetControlWidth(controlWidth);
            return textBlocks.Select(textBlock => (int)Math.Round(textBlock.TranslatePoint(point: default, segmented)!.Value.X * scaling)).ToArray();
        }
    }

    [Test]
    [Arguments(1d)]
    [Arguments(1.25)]
    [Arguments(1.5)]
    [Arguments(1.75)]
    [Arguments(2d)]
    public async Task Segmented_EqualPanelWithTrimmedTexts_CentersTheTextsInTheirSegments(double scaling)
    {
        // Arrange
        var segmented = new Segmented
        {
            Width = 170,
            ItemsPanel = new FuncTemplate<Panel?>(() => new EqualPanel { Spacing = 2 }),
            Items = { new SegmentedItem { Content = "Documents" }, new SegmentedItem { Content = "Downloads" }, new SegmentedItem { Content = "Pictures" } }
        };

        // Act
        using var window = ControlWindow.Show(segmented, WindowWidth, scaling: scaling);

        // Assert
        // The width of a text and its position each round to a device pixel
        var tolerance = 2 / scaling + ArithmeticTolerance;
        var segments = segmented.GetVisualDescendants().OfType<SegmentedItem>().ToArray();
        var textBlocks = segments.Select(segment => segment.GetVisualDescendants().OfType<TextBlock>().Single()).ToArray();
        using (Assert.Multiple())
        {
            await Assert.That(textBlocks.Select(textBlock => textBlock.TextLayout.TextLines[0].HasCollapsed)).All(isTrimmed => isTrimmed);
            await Assert.That(segments.Zip(textBlocks, GetSpaceDifference)).All().Satisfy(difference => difference.IsEqualTo(0d).Within(tolerance));
        }

        static double GetSpaceDifference(SegmentedItem segment, TextBlock textBlock)
        {
            var spaceBefore = textBlock.TranslatePoint(point: default, segment)!.Value.X;
            var spaceAfter = segment.Bounds.Width - spaceBefore - textBlock.TextLayout.TextLines[0].WidthIncludingTrailingWhitespace;
            return spaceAfter - spaceBefore;
        }
    }

    [Test]
    [Arguments(1.5)]
    [Arguments(2d)]
    public async Task Segmented_LongerContentOfTheSelectedSegment_CoversTheSegment(double scaling)
    {
        // Arrange
        var segmented = CreateSegmented();
        using var window = ControlWindow.Show(segmented, WindowWidth, scaling: scaling);
        var segment = (SegmentedItem)segmented.ContainerFromIndex(0)!;
        var previousWidth = segment.Bounds.Width;

        // Act
        segment.Content = "Every day of the week";
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(segment.Bounds.Width).IsGreaterThan(previousWidth);
            await AssertSelectedFillCovers(segmented, segment);
        }
    }

    [Test]
    [Arguments(1.5)]
    [Arguments(2d)]
    public async Task Segmented_DensityChanges_KeepsTheHeightOfAButton(double scaling)
    {
        // Arrange
        var theme = ThemeLookup.FindTheme(Application.Current!);
        var segmented = CreateSegmented();
        var button = new Button { Content = "Refresh" };
        using var window = ControlWindow.Show(new StackPanel { Orientation = Orientation.Horizontal, Children = { segmented, button } }, WindowWidth, scaling: scaling);

        // Act
        var normalHeights = (Segmented: segmented.Bounds.Height, Button: button.Bounds.Height);
        theme.DensityStyle = DensityStyle.Compact;
        Dispatcher.UIThread.RunJobs();
        var compactHeights = (Segmented: segmented.Bounds.Height, Button: button.Bounds.Height);

        // Assert
        var devicePixel = 1 / scaling + ArithmeticTolerance;
        using (Assert.Multiple())
        {
            await Assert.That(normalHeights.Segmented).IsEqualTo(normalHeights.Button).Within(devicePixel);
            await Assert.That(compactHeights.Segmented).IsEqualTo(compactHeights.Button).Within(devicePixel);
            await Assert.That(compactHeights.Segmented).IsLessThan(normalHeights.Segmented);
        }
    }

    [Test]
    [Arguments(1.5)]
    [Arguments(2d)]
    public async Task Segmented_ArrowKeyThenClickOnADisabledSegment_SelectsOnlyTheEnabledSegment(double scaling)
    {
        // Arrange
        var segmented = CreateSegmented();
        var disabledSegment = (SegmentedItem)segmented.Items[2]!;
        disabledSegment.IsEnabled = false;
        using var window = ControlWindow.Show(segmented, WindowWidth, scaling: scaling);

        // Act
        var initialIndex = segmented.SelectedIndex;
        segmented.ContainerFromIndex(0)!.Focus();
        window.Press(Key.Right);
        var indexAfterArrowKey = segmented.SelectedIndex;
        window.Click(disabledSegment);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(initialIndex).IsEqualTo(0);
            await Assert.That(indexAfterArrowKey).IsEqualTo(1);
            await Assert.That(segmented.SelectedIndex).IsEqualTo(1);
        }
    }

    [Test]
    [Arguments(DensityStyle.Normal, 1.25)]
    [Arguments(DensityStyle.Normal, 1.5)]
    [Arguments(DensityStyle.Normal, 2d)]
    [Arguments(DensityStyle.Compact, 1.25)]
    [Arguments(DensityStyle.Compact, 1.5)]
    [Arguments(DensityStyle.Compact, 2d)]
    public async Task SettingsGroup_EachDensityAndScaling_DrawsALineOfWholeDevicePixelsBetweenAdjoiningRows(DensityStyle density, double scaling)
    {
        // Arrange
        ThemeLookup.FindTheme(Application.Current!).DensityStyle = density;
        var expander = new SettingsExpander { Header = "Backups", IsExpanded = true, Items = { new SettingsCard { Header = "Include hidden files" } } };
        var group = new SettingsGroup { Width = 501, Items = { new SettingsCard { Header = "Always on top" }, expander, new SettingsCard { Header = "Remember the size" } } };

        // Act
        using var window = ControlWindow.Show(group, WindowWidth, scaling: scaling);

        // Assert
        var containers = group.GetRealizedContainers().ToList();
        var lineHeights = containers.Skip(1).Select(container => ((ContentPresenter)container).Child!.Bounds.Y * scaling).ToList();
        using (Assert.Multiple())
        {
            await Assert.That(containers.Zip(containers.Skip(1)).Select(pair => pair.Second.Bounds.Y - pair.First.Bounds.Bottom)).All().Satisfy(gap => gap.IsEqualTo(0d).Within(ArithmeticTolerance));
            await Assert.That(lineHeights).All().Satisfy(height => height.IsGreaterThanOrEqualTo(1 - ArithmeticTolerance));
            await Assert.That(lineHeights.Select(height => height - Math.Round(height))).All().Satisfy(fraction => fraction.IsEqualTo(0d).Within(ArithmeticTolerance));
        }
    }

    private static Segmented CreateSegmented()
    {
        return new Segmented
        {
            Items =
            {
                new SegmentedItem { Content = "Day" },
                new SegmentedItem { Content = "Week" },
                new SegmentedItem { Content = "Month" }
            }
        };
    }

    private static async Task AssertSelectedFillCovers(Segmented segmented, Control segment)
    {
        var indicator = segmented.GetVisualDescendants().OfType<Border>().Single(border => border.Name == "PART_SelectionIndicator");
        await Assert.That(indicator.Bounds.Size).IsEqualTo(segment.Bounds.Size);
        await Assert.That(indicator.TranslatePoint(point: default, segmented)).IsEqualTo(segment.TranslatePoint(point: default, segmented));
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
}
