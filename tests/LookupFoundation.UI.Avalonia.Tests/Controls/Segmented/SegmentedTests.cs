using Avalonia;
using Avalonia.Animation;
using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
using LookupFoundation.UI.Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Converters;
using LookupFoundation.UI.Avalonia.Icons;
using LookupFoundation.UI.Avalonia.Tests.Theme;
using LookupFoundation.UI.Avalonia.Theme;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Controls;

[TestExecutor<HeadlessTestExecutor>]
public sealed class SegmentedTests
{
    [Test]
    public async Task SelectedIndex_BoundToABooleanProperty_FollowsTheValueAndTheClick()
    {
        // Arrange
        var source = new Border { ClipToBounds = true };
        var segmented = new Segmented { Items = { new SegmentedItem { Content = "List" }, new SegmentedItem { Content = "Grid" } } };
        segmented.Bind(SelectingItemsControl.SelectedIndexProperty, CompiledBinding.Create((Border border) => border.ClipToBounds, source, BooleanConverters.ToIndex, BindingMode.TwoWay));
        using var window = ControlWindow.Show(segmented);
        var boundIndex = segmented.SelectedIndex;

        // Act
        window.Click(segmented.ContainerFromIndex(0)!);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(boundIndex).IsEqualTo(1);
            await Assert.That(source.ClipToBounds).IsFalse();
        }
    }

    [Test]
    public async Task Tab_FromThePreviousControl_FocusesOneSegmentAndThenTheNextControl()
    {
        // Arrange
        var before = new Button { Content = "Before" };
        var segmented = CreateSegmented();
        segmented.SelectedIndex = 1;
        var after = new Button { Content = "After" };
        using var window = ControlWindow.Show(new StackPanel { Children = { before, segmented, after } });
        before.Focus(NavigationMethod.Tab);

        // Act
        window.Press(Key.Tab);
        var focusedInside = window.Window.FocusManager.GetFocusedElement();
        window.Press(Key.Tab);
        var focusedAfter = window.Window.FocusManager.GetFocusedElement();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(focusedInside).IsSameReferenceAs(segmented.ContainerFromIndex(1));
            await Assert.That(focusedAfter).IsSameReferenceAs(after);
        }
    }

    [Test]
    [Arguments(Orientation.Horizontal, Key.Right, 2)]
    [Arguments(Orientation.Horizontal, Key.Down, 2)]
    [Arguments(Orientation.Horizontal, Key.Left, 0)]
    [Arguments(Orientation.Horizontal, Key.Up, 0)]
    [Arguments(Orientation.Vertical, Key.Down, 2)]
    [Arguments(Orientation.Vertical, Key.Right, 2)]
    [Arguments(Orientation.Vertical, Key.Up, 0)]
    public async Task ArrowKey_FocusedMiddleSegment_SelectsTheNeighbor(Orientation orientation, Key key, int expectedIndex)
    {
        // Arrange
        var segmented = CreateSegmented();
        segmented.Orientation = orientation;
        segmented.SelectedIndex = 1;
        using var window = ControlWindow.Show(segmented);
        segmented.ContainerFromIndex(1)!.Focus(NavigationMethod.Tab);

        // Act
        window.Press(key);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(segmented.SelectedIndex).IsEqualTo(expectedIndex);
            await Assert.That(window.Window.FocusManager.GetFocusedElement()).IsSameReferenceAs(segmented.ContainerFromIndex(expectedIndex));
        }
    }

    [Test]
    [Arguments(1, Key.Home, 0)]
    [Arguments(1, Key.End, 2)]
    [Arguments(0, Key.End, 2)]
    [Arguments(2, Key.Home, 0)]
    public async Task HomeOrEndKey_FocusedSegment_SelectsTheEdgeSegment(int selectedIndex, Key key, int expectedIndex)
    {
        // Arrange
        var segmented = CreateSegmented();
        segmented.SelectedIndex = selectedIndex;
        using var window = ControlWindow.Show(segmented);
        segmented.ContainerFromIndex(selectedIndex)!.Focus(NavigationMethod.Tab);

        // Act
        window.Press(key);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(segmented.SelectedIndex).IsEqualTo(expectedIndex);
            await Assert.That(window.Window.FocusManager.GetFocusedElement()).IsSameReferenceAs(segmented.ContainerFromIndex(expectedIndex));
        }
    }

    [Test]
    [Arguments(0, Key.Left, 2)]
    [Arguments(2, Key.Right, 0)]
    [Arguments(0, Key.Up, 2)]
    [Arguments(2, Key.Down, 0)]
    public async Task ArrowKey_OutwardFromTheEdgeSegmentWithWrapSelection_SelectsTheOppositeEdgeSegment(int edgeIndex, Key key, int expectedIndex)
    {
        // Arrange
        var segmented = CreateSegmented();
        segmented.WrapSelection = true;
        segmented.SelectedIndex = edgeIndex;
        using var window = ControlWindow.Show(segmented);
        segmented.ContainerFromIndex(edgeIndex)!.Focus(NavigationMethod.Tab);

        // Act
        window.Press(key);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(segmented.SelectedIndex).IsEqualTo(expectedIndex);
            await Assert.That(window.Window.FocusManager.GetFocusedElement()).IsSameReferenceAs(segmented.ContainerFromIndex(expectedIndex));
        }
    }

    [Test]
    [Arguments(0, Key.Left)]
    [Arguments(2, Key.Right)]
    public async Task ArrowKey_OutwardFromTheEdgeSegment_KeepsTheSelection(int edgeIndex, Key key)
    {
        // Arrange
        var segmented = CreateSegmented();
        segmented.SelectedIndex = edgeIndex;
        using var window = ControlWindow.Show(segmented);
        segmented.ContainerFromIndex(edgeIndex)!.Focus(NavigationMethod.Tab);

        // Act
        window.Press(key);

        // Assert
        await Assert.That(segmented.SelectedIndex).IsEqualTo(edgeIndex);
    }

    [Test]
    [Arguments(Key.Right, RawInputModifiers.Control, 2)]
    [Arguments(Key.Left, RawInputModifiers.Control, 0)]
    [Arguments(Key.Down, RawInputModifiers.Meta, 2)]
    public async Task ArrowKey_WithCtrlOrCmd_MovesTheFocusWithoutTheSelection(Key key, RawInputModifiers modifiers, int expectedFocusedIndex)
    {
        // Arrange
        var segmented = CreateSegmented();
        segmented.SelectedIndex = 1;
        using var window = ControlWindow.Show(segmented);
        segmented.ContainerFromIndex(1)!.Focus(NavigationMethod.Tab);

        // Act
        window.Press(key, modifiers);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(segmented.SelectedIndex).IsEqualTo(1);
            await Assert.That(window.Window.FocusManager.GetFocusedElement()).IsSameReferenceAs(segmented.ContainerFromIndex(expectedFocusedIndex));
        }
    }

    [Test]
    [Arguments(0, Key.Right, 2)]
    [Arguments(2, Key.Left, 0)]
    public async Task ArrowKey_DisabledNeighbor_SelectsTheSegmentBehindIt(int selectedIndex, Key key, int expectedIndex)
    {
        // Arrange
        var segmented = CreateSegmented();
        segmented.SelectedIndex = selectedIndex;
        ((SegmentedItem)segmented.Items[1]!).IsEnabled = false;
        using var window = ControlWindow.Show(segmented);
        segmented.ContainerFromIndex(selectedIndex)!.Focus(NavigationMethod.Tab);

        // Act
        window.Press(key);

        // Assert
        await Assert.That(segmented.SelectedIndex).IsEqualTo(expectedIndex);
    }

    [Test]
    [Arguments(2, 0, Key.Home)]
    [Arguments(0, 2, Key.End)]
    public async Task HomeOrEndKey_DisabledEdgeSegment_SelectsTheNearestEnabledSegment(int selectedIndex, int disabledIndex, Key key)
    {
        // Arrange
        var segmented = CreateSegmented();
        segmented.SelectedIndex = selectedIndex;
        ((SegmentedItem)segmented.Items[disabledIndex]!).IsEnabled = false;
        using var window = ControlWindow.Show(segmented);
        segmented.ContainerFromIndex(selectedIndex)!.Focus(NavigationMethod.Tab);

        // Act
        window.Press(key);

        // Assert
        await Assert.That(segmented.SelectedIndex).IsEqualTo(1);
    }

    [Test]
    [Arguments(true, 1)]
    [Arguments(false, 0)]
    public async Task Click_Segment_SelectsItOnlyWhenItIsEnabled(bool isEnabled, int expectedIndex)
    {
        // Arrange
        var segmented = CreateSegmented();
        var segment = (SegmentedItem)segmented.Items[1]!;
        segment.IsEnabled = isEnabled;
        using var window = ControlWindow.Show(segmented);

        // Act
        window.Click(segment);

        // Assert
        await Assert.That(segmented.SelectedIndex).IsEqualTo(expectedIndex);
    }

    [Test]
    public async Task Click_SelectedSegmentWithTheToggleModifier_KeepsTheSelection()
    {
        // Arrange
        var segmented = CreateSegmented();
        segmented.SelectedIndex = 2;
        using var window = ControlWindow.Show(segmented);
        var segment = segmented.ContainerFromIndex(2)!;
        var center = segment.TranslatePoint(new Point(segment.Bounds.Width / 2, segment.Bounds.Height / 2), window.Window)!.Value;

        // Act
        window.Window.MouseDown(center, MouseButton.Left, RawInputModifiers.Control);
        window.Window.MouseUp(center, MouseButton.Left, RawInputModifiers.Control);
        Dispatcher.UIThread.RunJobs();

        // Assert
        await Assert.That(segmented.SelectedIndex).IsEqualTo(2);
    }

    [Test]
    [Arguments(Key.Space)]
    [Arguments(Key.Enter)]
    public async Task KeyDown_SpaceOrEnterOnAFocusedSegment_SelectsTheSegment(Key key)
    {
        // Arrange
        var segmented = CreateSegmented();
        segmented.SelectedIndex = 1;
        using var window = ControlWindow.Show(segmented);
        segmented.ContainerFromIndex(1)!.Focus(NavigationMethod.Tab);
        window.Press(Key.Right, RawInputModifiers.Control);

        // Act
        window.Press(key);

        // Assert
        await Assert.That(segmented.SelectedIndex).IsEqualTo(2);
    }

    [Test]
    public async Task AutomationPeer_SelectedSegment_ReportsTheSelectionThroughTheSelectionPattern()
    {
        // Arrange
        var segmented = CreateSegmented();
        using var window = ControlWindow.Show(segmented);

        // Act
        segmented.SelectedIndex = 2;
        var peer = ControlAutomationPeer.CreatePeerForElement(segmented);
        var selection = peer.GetProvider<ISelectionProvider>();
        var itemPeer = ControlAutomationPeer.CreatePeerForElement(segmented.ContainerFromIndex(2)!);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(peer.GetAutomationControlType()).IsEqualTo(AutomationControlType.List);
            await Assert.That(selection).IsNotNull();
            await Assert.That(selection!.CanSelectMultiple).IsFalse();
            await Assert.That(selection.GetSelection().Select(selected => selected.GetName())).IsEquivalentTo(["Month"]);
            await Assert.That(itemPeer.GetProvider<ISelectionItemProvider>()!.IsSelected).IsTrue();
            await Assert.That(itemPeer.GetName()).IsEqualTo("Month");
        }
    }

    [Test]
    public async Task SelectedIndex_Default_SelectsTheFirstSegment()
    {
        // Arrange
        var segmented = CreateSegmented();

        // Act
        using var window = ControlWindow.Show(segmented);

        // Assert
        await Assert.That(segmented.SelectedIndex).IsEqualTo(0);
    }

    [Test]
    public async Task SelectedIndex_Cleared_SelectsTheFirstSegment()
    {
        // Arrange
        var segmented = CreateSegmented();
        segmented.SelectedIndex = 1;
        using var window = ControlWindow.Show(segmented);

        // Act
        segmented.SelectedIndex = -1;

        // Assert
        await Assert.That(segmented.SelectedIndex).IsEqualTo(0);
    }

    [Test]
    [Arguments(nameof(Segmented.SelectedIndex), true)]
    [Arguments(nameof(Segmented.SelectedIndex), false)]
    [Arguments(nameof(Segmented.SelectedItem), true)]
    [Arguments(nameof(Segmented.SelectedItem), false)]
    public async Task Selection_BoundValueChangesInAClosedFlyout_SelectsTheNewSegment(string propertyName, bool isInline)
    {
        // Arrange
        var segmented = isInline ? CreateSegmented() : new Segmented { ItemsSource = new[] { "Day", "Week", "Month" } };
        var isIndex = propertyName == nameof(Segmented.SelectedIndex);
        var values = isIndex ? [0, 1, 2] : segmented.Items.ToArray();
        var source = new ContentControl { Content = values[0] };
        segmented.Bind(isIndex ? SelectingItemsControl.SelectedIndexProperty : SelectingItemsControl.SelectedItemProperty, new Binding(nameof(ContentControl.Content)) { Source = source, Mode = BindingMode.TwoWay });
        var button = new Button { Flyout = new Flyout { Content = segmented } };
        using var window = ControlWindow.Show(button);
        window.Window.Styles.Add(CreateEqualPanelStyle());
        button.Flyout.ShowAt(button);
        Dispatcher.UIThread.RunJobs();
        segmented.SelectedIndex = 1;
        button.Flyout.Hide();
        Dispatcher.UIThread.RunJobs();

        // Act
        source.Content = values[2];
        button.Flyout.ShowAt(button);
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(source.Content).IsEqualTo(values[2]);
            await Assert.That(segmented.SelectedIndex).IsEqualTo(2);
            await Assert.That(FindSelectedIndexes(segmented)).IsEquivalentTo([2]);
        }
    }

    [Test]
    public async Task SelectedIndex_ChangesOnAReplacedPage_SelectsTheNewSegment()
    {
        // Arrange
        var segmented = CreateSegmented();
        var page = new ContentControl { Content = segmented };
        using var window = ControlWindow.Show(page);
        window.Window.Styles.Add(CreateEqualPanelStyle());
        window.Window.UpdateLayout();
        window.Click(segmented.ContainerFromIndex(1)!);
        page.Content = null;
        window.Window.UpdateLayout();

        // Act
        segmented.SelectedIndex = 2;
        page.Content = segmented;
        window.Window.UpdateLayout();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(segmented.SelectedIndex).IsEqualTo(2);
            await Assert.That(FindSelectedIndexes(segmented)).IsEquivalentTo([2]);
        }
    }

    [Test]
    public async Task IsSelected_SetOnASegmentInMarkup_SelectsTheSegment()
    {
        // Arrange
        var segmented = CreateSegmented();
        ((SegmentedItem)segmented.Items[1]!).IsSelected = true;

        // Act
        using var window = ControlWindow.Show(segmented);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(segmented.SelectedIndex).IsEqualTo(1);
            await Assert.That(FindSelectedIndexes(segmented)).IsEquivalentTo([1]);
        }
    }

    [Test]
    [Arguments(HorizontalAlignment.Stretch, 300d)]
    [Arguments(HorizontalAlignment.Left, 0d)]
    public async Task Arrange_StackPanelAsTheItemsPanel_GivesEachSegmentTheWidthOfItsLabel(HorizontalAlignment alignment, double width)
    {
        // Arrange
        var segmented = CreateSegmentsOfDifferentLengths();
        segmented.HorizontalAlignment = alignment;
        segmented.ItemsPanel = CreateStackPanelTemplate();

        if (width > 0)
        {
            segmented.Width = width;
        }

        // Act
        using var window = ControlWindow.Show(segmented);

        // Assert
        var first = (SegmentedItem)segmented.ContainerFromIndex(0)!;
        var second = (SegmentedItem)segmented.ContainerFromIndex(1)!;
        using (Assert.Multiple())
        {
            await Assert.That(first.Bounds.Width).IsEqualTo(FindLabel(first).Bounds.Width + 24).Because("a segment pads its label with 12 pixels on each side");
            await Assert.That(second.Bounds.Width).IsEqualTo(FindLabel(second).Bounds.Width + 24);
            await Assert.That(second.Bounds.Left - first.Bounds.Right).IsEqualTo(2);
        }
    }

    [Test]
    public async Task Arrange_VerticalSegmentsOfDifferentLengths_TakeTheWidthOfTheWidestSegment()
    {
        // Arrange
        var segmented = CreateSegmentsOfDifferentLengths();
        segmented.Orientation = Orientation.Vertical;

        // Act
        using var window = ControlWindow.Show(segmented);

        // Assert
        var first = segmented.ContainerFromIndex(0)!;
        var second = segmented.ContainerFromIndex(1)!;
        using (Assert.Multiple())
        {
            await Assert.That(first.Bounds.Width).IsEqualTo(second.Bounds.Width);
            await Assert.That(second.Bounds.Top - first.Bounds.Bottom).IsEqualTo(2);
        }
    }

    [Test]
    public async Task Arrange_SegmentsOfDifferentLengths_TakeTheWidthOfTheLongestLabel()
    {
        // Arrange
        var segmented = CreateSegmentsOfDifferentLengths();

        // Act
        using var window = ControlWindow.Show(segmented);

        // Assert
        var first = (SegmentedItem)segmented.ContainerFromIndex(0)!;
        var second = (SegmentedItem)segmented.ContainerFromIndex(1)!;
        using (Assert.Multiple())
        {
            await Assert.That(first.Bounds.Width).IsEqualTo(second.Bounds.Width);
            await Assert.That(second.Bounds.Width).IsEqualTo(FindLabel(second).Bounds.Width + 24).Because("a segment pads its label with 12 pixels on each side");
            await Assert.That(second.Bounds.Left - first.Bounds.Right).IsEqualTo(2);
        }
    }

    [Test]
    public async Task Arrange_StretchedControl_SharesTheCompleteWidthBetweenTheSegments()
    {
        // Arrange
        var segmented = CreateSegmentsOfDifferentLengths();
        segmented.HorizontalAlignment = HorizontalAlignment.Stretch;

        // Act
        using var window = ControlWindow.Show(segmented);

        // Assert
        var first = segmented.ContainerFromIndex(0)!;
        var second = segmented.ContainerFromIndex(1)!;
        using (Assert.Multiple())
        {
            await Assert.That(segmented.Bounds.Width).IsEqualTo(window.Window.ClientSize.Width);
            await Assert.That(first.Bounds.Width).IsEqualTo(second.Bounds.Width);
            await Assert.That(FindMarginsAround(segmented, first, second).Right).IsEqualTo(FindMarginsAround(segmented, first, second).Left);
        }
    }

    [Test]
    [Arguments(VerticalAlignment.Center, false)]
    [Arguments(VerticalAlignment.Stretch, true)]
    public async Task Arrange_VerticalSegmentsOfDifferentHeights_ShareTheHeightOnlyInAStretchedControl(VerticalAlignment alignment, bool isStretched)
    {
        // Arrange
        var segmented = CreateSegmentsOfDifferentLengths();
        segmented.Orientation = Orientation.Vertical;
        segmented.VerticalAlignment = alignment;
        ((SegmentedItem)segmented.Items[1]!).Icon = new SymbolIcon { Symbol = Symbol.Folder };

        // Act
        using var window = ControlWindow.Show(segmented);

        // Assert
        var first = segmented.ContainerFromIndex(0)!;
        var second = segmented.ContainerFromIndex(1)!;
        var margins = FindMarginsAround(segmented, first, second);
        using (Assert.Multiple())
        {
            await Assert.That(first.Bounds.Height).IsEqualTo(second.Bounds.Height);
            await Assert.That(second.Bounds.Top - first.Bounds.Bottom).IsEqualTo(2);
            await Assert.That(margins.Bottom).IsEqualTo(margins.Top);
            await Assert.That(segmented.Bounds.Height == window.Window.ClientSize.Height).IsEqualTo(isStretched);
            await Assert.That(second.Bounds.Height > second.DesiredSize.Height).IsEqualTo(isStretched);
        }
    }

    [Test]
    [Arguments(0d)]
    [Arguments(5d)]
    public async Task Arrange_PlaceThatFitsEveryText_ShowsEveryTextInFull(double unusedLength)
    {
        // Arrange
        var segmented = CreateSegmentsOfDifferentLengths();
        segmented.ItemsPanel = CreateStackPanelTemplate();
        using var window = ControlWindow.Show(segmented);
        var neededWidth = segmented.Bounds.Width;

        // Act
        segmented.ClearValue(ItemsControl.ItemsPanelProperty);
        segmented.Width = neededWidth + unusedLength;
        Dispatcher.UIThread.RunJobs();

        // Assert
        var segments = segmented.GetRealizedContainers().ToList();
        var textLines = segments.SelectMany(segment => segment.GetVisualDescendants()).OfType<TextBlock>().SelectMany(text => text.TextLayout.TextLines);
        using (Assert.Multiple())
        {
            await Assert.That(textLines).All(line => !line.HasCollapsed);
            await Assert.That(segments[^1].Bounds.Width).IsGreaterThan(segments[0].Bounds.Width).Because("the equal share is too narrow for the last text");
        }
    }

    [Test]
    public async Task ArrowKey_SegmentsOfDifferentWidths_SelectsTheNeighbor()
    {
        // Arrange
        var segmented = CreateSegmentsOfDifferentLengths();
        segmented.Width = 200;
        segmented.SelectedIndex = 0;
        using var window = ControlWindow.Show(segmented);
        segmented.ContainerFromIndex(0)!.Focus(NavigationMethod.Tab);

        // Act
        window.Press(Key.Right);
        var indexAfterRight = segmented.SelectedIndex;
        window.Press(Key.Left);
        var indexAfterLeft = segmented.SelectedIndex;

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(segmented.ContainerFromIndex(0)!.Bounds.Width).IsNotEqualTo(segmented.ContainerFromIndex(1)!.Bounds.Width);
            await Assert.That(indexAfterRight).IsEqualTo(1);
            await Assert.That(indexAfterLeft).IsEqualTo(0);
        }
    }

    [Test]
    public async Task Measure_DensityChanges_KeepsTheHeightOfAButton()
    {
        // Arrange
        var theme = ThemeLookup.FindTheme(Application.Current!);
        var segmented = CreateSegmented();
        segmented.Items.Add(new SegmentedItem { Icon = new SymbolIcon { Symbol = Symbol.Calendar } });
        var button = new Button { Content = "Refresh" };
        using var window = ControlWindow.Show(new StackPanel { Orientation = Orientation.Horizontal, Children = { segmented, button } }, width: 600);

        // Act
        var normalHeights = (Segmented: segmented.Bounds.Height, Button: button.Bounds.Height);
        theme.DensityStyle = DensityStyle.Compact;
        Dispatcher.UIThread.RunJobs();
        var compactHeights = (Segmented: segmented.Bounds.Height, Button: button.Bounds.Height);
        theme.DensityStyle = DensityStyle.Normal;
        Dispatcher.UIThread.RunJobs();
        var restoredHeights = (Segmented: segmented.Bounds.Height, Button: button.Bounds.Height);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(normalHeights).IsEqualTo((32d, 32d));
            await Assert.That(compactHeights).IsEqualTo((28d, 28d));
            await Assert.That(restoredHeights).IsEqualTo(normalHeights);
        }
    }

    [Test]
    public async Task CornerRadius_ControlAndSelectedFill_FitInsideEachOther()
    {
        // Arrange
        var segmented = CreateSegmented();

        // Act
        using var window = ControlWindow.Show(segmented);

        // Assert
        var fillRadius = FindSelectionIndicator(segmented).CornerRadius.TopLeft;
        var inset = segmented.Padding.Left;
        using (Assert.Multiple())
        {
            await Assert.That(segmented.CornerRadius).IsEqualTo(new CornerRadius(4)).Because("the control has the corner radius of a button");
            await Assert.That(fillRadius).IsBetween(segmented.CornerRadius.TopLeft - inset, segmented.CornerRadius.TopLeft)
                .Because("a fill with a smaller radius reaches into the rounded corner of the control");
        }
    }

    [Test]
    public async Task Arrange_ThreeSegments_InsetsAndSpacesTheSegmentsAndPadsTheLabels()
    {
        // Arrange
        var segmented = CreateSegmented();

        // Act
        using var window = ControlWindow.Show(segmented);

        // Assert
        var first = segmented.ContainerFromIndex(0)!;
        var second = segmented.ContainerFromIndex(1)!;
        var paddings = segmented.GetRealizedContainers().Cast<SegmentedItem>().Select(MeasurePadding).ToList();
        using (Assert.Multiple())
        {
            await Assert.That(first.TranslatePoint(point: default, segmented)).IsEqualTo(new Point(2, 2)).Because("the padding places a segment 2 pixels inside the edge of the control");
            await Assert.That(second.Bounds.Left - first.Bounds.Right).IsEqualTo(2);
            await Assert.That(paddings.Min(padding => padding.Start)).IsEqualTo(12).Because("the segment with the longest label pads it with 12 pixels on each side");
            await Assert.That(paddings).All(padding => Math.Abs(padding.Start - padding.End) <= 1).Because("a shorter label is in the middle of its segment");
        }

        static (double Start, double End) MeasurePadding(SegmentedItem segment)
        {
            var label = FindLabel(segment);
            var start = label.TranslatePoint(point: default, segment)!.Value.X;

            return (start, segment.Bounds.Width - start - label.Bounds.Width);
        }
    }

    [Test]
    [MethodDataSource(nameof(SegmentStates))]
    public async Task Appearance_SegmentState_PaintsTheFillAndTheRegularLabelOfTheDesign(string variantName, string state, string? fillKey, string labelKey)
    {
        // Arrange
        var variant = variantName == "Dark" ? ThemeVariant.Dark : ThemeVariant.Light;
        using var colors = ThemeColors.Open(variant);
        var segmented = CreateSegmented();

        // Act
        var shown = ShowSegmentInState(segmented, variant, state);
        using var window = shown.Window;

        // Assert
        var track = colors.Paint("SegmentedBackground", Colors.White);
        var expectedFill = fillKey is null ? track : colors.Paint(fillKey, track);
        var label = FindLabel(shown.Segment);
        using (Assert.Multiple())
        {
            await Assert.That(IsClose(shown.Fill, expectedFill)).IsTrue().Because($"the segment paints {expectedFill} over the fill of the control, not {shown.Fill}");
            await Assert.That(((ISolidColorBrush)label.Foreground!).Color).IsEqualTo(colors.Resolve(labelKey).Color);
            await Assert.That(label.FontWeight).IsEqualTo(FontWeight.Normal);
        }
    }

    [Test]
    [Arguments("Light")]
    [Arguments("Dark")]
    public async Task Appearance_SelectedAndHoveredSegments_DrawsTheSelectedFillWithTheHigherContrast(string variantName)
    {
        // Arrange
        var variant = variantName == "Dark" ? ThemeVariant.Dark : ThemeVariant.Light;
        using var colors = ThemeColors.Open(variant);
        var segmented = CreateSegmented();
        using var window = ControlWindow.Show(segmented);
        window.Window.RequestedThemeVariant = variant;
        var selected = (SegmentedItem)segmented.ContainerFromIndex(0)!;
        var hovered = (SegmentedItem)segmented.ContainerFromIndex(1)!;

        // The test reads the end of the hover change.
        foreach (var border in hovered.GetVisualDescendants().OfType<Border>())
        {
            border.Transitions = null;
        }

        // Act
        ((IPseudoClasses)hovered.Classes).Add(":pointerover");
        Dispatcher.UIThread.RunJobs();
        var (pixels, stride) = window.Capture();

        // Assert
        var track = colors.Paint("SegmentedBackground", Colors.White);
        var selectedContrast = ThemeColors.ContrastRatio(ReadFill(window, pixels, stride, selected), track);
        var hoveredContrast = ThemeColors.ContrastRatio(ReadFill(window, pixels, stride, hovered), track);
        await Assert.That(selectedContrast).IsGreaterThan(hoveredContrast).Because("a hovered segment that stands out more from the track than the selected one looks selected");
    }

    [Test]
    public async Task FocusAdorner_ArrowKey_DrawsTheRingOfTheNewSegmentInsideTheControl()
    {
        // Arrange
        var segmented = CreateSegmented();
        using var window = ControlWindow.Show(segmented);
        segmented.ContainerFromIndex(0)!.Focus(NavigationMethod.Tab);

        // Act
        window.Press(Key.Right);

        // Assert
        var segment = segmented.ContainerFromIndex(1)!;
        var adorner = AdornerLayer.GetAdornerLayer(segment)!.Children.Single(child => AdornerLayer.GetAdornedElement(child) == segment);
        var ring = adorner.GetSelfAndVisualDescendants().OfType<Border>().First();
        var ringBounds = new Rect(ring.TranslatePoint(point: default, segmented)!.Value, ring.Bounds.Size);
        await Assert.That(new Rect(segmented.Bounds.Size).Contains(ringBounds)).IsTrue().Because($"the ring at {ringBounds} covers no control next to this one");
    }

    [Test]
    [Arguments(Orientation.Horizontal, FlowDirection.LeftToRight)]
    [Arguments(Orientation.Vertical, FlowDirection.LeftToRight)]
    [Arguments(Orientation.Horizontal, FlowDirection.RightToLeft)]
    public async Task SelectionIndicator_SelectedSegment_CoversTheSegment(Orientation orientation, FlowDirection flowDirection)
    {
        // Arrange
        var segmented = CreateSegmented();
        segmented.Orientation = orientation;
        segmented.FlowDirection = flowDirection;
        segmented.SelectedIndex = 2;

        // Act
        using var window = ControlWindow.Show(segmented);

        // Assert
        var indicator = FindSelectionIndicator(segmented);
        var segment = segmented.ContainerFromIndex(2)!;
        using (Assert.Multiple())
        {
            await Assert.That(indicator.IsVisible).IsTrue();
            await Assert.That(indicator.Bounds.Size).IsEqualTo(segment.Bounds.Size);
            await Assert.That(indicator.TranslatePoint(point: default, segmented)).IsEqualTo(segment.TranslatePoint(point: default, segmented));
        }
    }

    [Test]
    public async Task SelectionIndicator_RightToLeft_DrawsUnderTheMirroredFirstSegment()
    {
        // Arrange
        var segmented = CreateSegmented();
        segmented.FlowDirection = FlowDirection.RightToLeft;
        segmented.SelectedIndex = 0;

        // Act
        using var window = ControlWindow.Show(segmented);
        var (pixels, stride) = window.Capture();

        // Assert
        var size = segmented.Bounds.Size;
        const int aboveText = 5;
        var rightSegment = ReadColor(pixels, stride, (int)(size.Width * 5 / 6), aboveText);
        var leftSegment = ReadColor(pixels, stride, (int)(size.Width / 6), aboveText);
        await Assert.That(rightSegment.B).IsGreaterThan(leftSegment.B).Because("the first segment of a right-to-left control is at the right, over the white selected fill");
    }

    [Test]
    public async Task SelectionIndicator_ArrowKey_SlidesFromThePreviousSegmentToTheNewOne()
    {
        // Arrange
        var segmented = CreateSegmented();
        var easing = new ControlledEasing();
        segmented.SelectedIndex = 0;
        segmented.TemplateApplied += (_, eventArgs) => SetSelectionIndicatorEasing(eventArgs.NameScope, easing);
        using var window = ControlWindow.Show(segmented);
        segmented.ContainerFromIndex(0)!.Focus(NavigationMethod.Tab);
        var indicator = FindSelectionIndicator(segmented);
        var secondOrigin = segmented.ContainerFromIndex(1)!.TranslatePoint(point: default, segmented);

        // Act
        window.Press(Key.Right);
        var originAfterPress = indicator.TranslatePoint(point: default, segmented)!.Value;
        easing.RenderFrame(segmented, progress: 1);
        var originAtEnd = indicator.TranslatePoint(point: default, segmented);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(originAfterPress.X).IsLessThan(secondOrigin!.Value.X).Because("the indicator slides to the new segment instead of jumping");
            await Assert.That(originAtEnd).IsEqualTo(secondOrigin);
        }
    }

    [Test]
    [Arguments(Key.Right, 1)]
    [Arguments(Key.Left, 0)]
    public async Task SelectionIndicator_ArrowKeyBetweenSegmentsOfDifferentWidths_SlidesToTheBoundsOfTheNewSegment(Key key, int targetIndex)
    {
        // Arrange
        var segmented = CreateSegmentsOfDifferentLengths();
        segmented.ItemsPanel = CreateStackPanelTemplate();
        var easing = new ControlledEasing();
        var sourceIndex = 1 - targetIndex;
        segmented.SelectedIndex = sourceIndex;
        segmented.TemplateApplied += (_, eventArgs) => SetSelectionIndicatorEasing(eventArgs.NameScope, easing);
        using var window = ControlWindow.Show(segmented);
        segmented.ContainerFromIndex(sourceIndex)!.Focus(NavigationMethod.Tab);
        var indicator = FindSelectionIndicator(segmented);
        var source = segmented.ContainerFromIndex(sourceIndex)!;
        var target = segmented.ContainerFromIndex(targetIndex)!;
        var sourceOrigin = source.TranslatePoint(point: default, segmented)!.Value;
        var targetOrigin = target.TranslatePoint(point: default, segmented)!.Value;

        // Act
        window.Press(key);
        easing.RenderFrame(segmented, progress: 0.5);
        var originHalfway = indicator.TranslatePoint(point: default, segmented)!.Value;
        var widthHalfway = indicator.Bounds.Width;
        easing.RenderFrame(segmented, progress: 1);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(source.Bounds.Width).IsNotEqualTo(target.Bounds.Width);
            await Assert.That(originHalfway.X).IsEqualTo((sourceOrigin.X + targetOrigin.X) / 2).Within(1d).Because("the indicator slides from the previous segment to the new one");
            await Assert.That(widthHalfway).IsEqualTo((source.Bounds.Width + target.Bounds.Width) / 2).Within(1d).Because("the width of the indicator changes with the slide");
            await Assert.That(indicator.TranslatePoint(point: default, segmented)).IsEqualTo(targetOrigin);
            await Assert.That(indicator.Bounds.Size).IsEqualTo(target.Bounds.Size);
        }
    }

    [Test]
    public async Task SelectionIndicator_ResizedControl_FollowsTheSegmentWithoutSliding()
    {
        // Arrange
        var segmented = CreateSegmented();
        segmented.HorizontalAlignment = HorizontalAlignment.Stretch;
        segmented.ItemsPanel = new FuncTemplate<Panel?>(() => new EqualPanel { Spacing = 2 });
        segmented.Width = 300;
        segmented.SelectedIndex = 2;
        using var window = ControlWindow.Show(segmented);
        var indicator = FindSelectionIndicator(segmented);

        // Act
        segmented.Width = 360;
        Dispatcher.UIThread.RunJobs();

        // Assert
        var segment = segmented.ContainerFromIndex(2)!;
        using (Assert.Multiple())
        {
            await Assert.That(indicator.Bounds.Size).IsEqualTo(segment.Bounds.Size);
            await Assert.That(indicator.TranslatePoint(point: default, segmented)).IsEqualTo(segment.TranslatePoint(point: default, segmented));
        }
    }

    [Test]
    public async Task SelectionIndicator_LongerContentOfTheSelectedSegment_CoversTheSegment()
    {
        // Arrange
        var segmented = CreateSegmented();
        using var window = ControlWindow.Show(segmented);
        var segment = (SegmentedItem)segmented.ContainerFromIndex(0)!;
        var previousWidth = segment.Bounds.Width;

        // Act
        segment.Content = "Every day of the week";
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(segment.Bounds.Width).IsGreaterThan(previousWidth);
            await Assert.That(FindSelectionIndicator(segmented).Bounds.Size).IsEqualTo(segment.Bounds.Size);
        }
    }

    [Test]
    public async Task SelectionIndicator_ShorterContentOfTheOnlySegment_ShrinksWithTheControl()
    {
        // Arrange
        var segment = new SegmentedItem { Content = "Every day of the week" };
        var segmented = new Segmented { Items = { segment } };
        using var window = ControlWindow.Show(segmented);

        // Act
        segment.Content = "Day";
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(segmented.Bounds.Width).IsEqualTo(FindLabel(segment).Bounds.Width + 28).Because("the control adds only the paddings of the control and of the segment to the label");
            await Assert.That(FindSelectionIndicator(segmented).Bounds.Size).IsEqualTo(segment.Bounds.Size);
        }
    }

    [Test]
    public async Task SelectionIndicator_SegmentsSwapTheirContents_CoversTheSegment()
    {
        // Arrange
        var segmented = CreateSegmentsOfDifferentLengths();
        segmented.SelectedIndex = 1;
        using var window = ControlWindow.Show(segmented);
        var first = (SegmentedItem)segmented.ContainerFromIndex(0)!;
        var second = (SegmentedItem)segmented.ContainerFromIndex(1)!;
        var previousWidth = segmented.Bounds.Width;

        // Act
        (first.Content, second.Content) = (second.Content, first.Content);
        Dispatcher.UIThread.RunJobs();

        // Assert
        var indicator = FindSelectionIndicator(segmented);
        using (Assert.Multiple())
        {
            await Assert.That(segmented.Bounds.Width).IsEqualTo(previousWidth).Because("the layout of the control doesn't change with the layout of its segments");
            await Assert.That(indicator.Bounds.Size).IsEqualTo(second.Bounds.Size);
            await Assert.That(indicator.TranslatePoint(point: default, segmented)).IsEqualTo(second.TranslatePoint(point: default, segmented));
        }
    }

    [Test]
    public async Task SelectionIndicator_SelectedSegmentGivesItsPlaceToAnEqualSegment_HidesTheIndicator()
    {
        // Arrange
        var selected = new SegmentedItem { Content = "Day" };
        var replacement = new SegmentedItem { Content = "Day", IsVisible = false };
        var segmented = new Segmented { Items = { selected, replacement } };
        using var window = ControlWindow.Show(segmented);
        var previousWidth = segmented.Bounds.Width;

        // Act
        selected.IsVisible = false;
        replacement.IsVisible = true;
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(segmented.Bounds.Width).IsEqualTo(previousWidth).Because("the layout of the control doesn't change with the layout of its segments");
            await Assert.That(FindSelectionIndicator(segmented).IsVisible).IsFalse().Because("the selected segment is hidden");
        }
    }

    [Test]
    public async Task SelectionIndicator_SegmentsRemoved_HidesTheIndicator()
    {
        // Arrange
        var segmented = CreateSegmented();
        segmented.SelectedIndex = 1;
        using var window = ControlWindow.Show(segmented);

        // Act
        segmented.Items.Clear();
        Dispatcher.UIThread.RunJobs();

        // Assert
        await Assert.That(FindSelectionIndicator(segmented).IsVisible).IsFalse();
    }

    [Test]
    public async Task Background_SelectedSegment_ComesFromTheIndicatorInAControlAndFromAStandaloneSegmentItself()
    {
        // Arrange
        var segmented = CreateSegmented();
        segmented.SelectedIndex = 1;
        var standalone = new SegmentedItem { Content = "Week", IsSelected = true };

        // Act
        using var window = ControlWindow.Show(new StackPanel { Children = { segmented, standalone } });

        // Assert
        var hostedFill = FindStateFill((SegmentedItem)segmented.ContainerFromIndex(1)!);
        var standaloneFill = FindStateFill(standalone);
        using (Assert.Multiple())
        {
            await Assert.That(((ISolidColorBrush)hostedFill.Background!).Color.A).IsEqualTo((byte)0);
            await Assert.That(((ISolidColorBrush)standaloneFill.Background!).Color.A).IsGreaterThan((byte)0);
        }
    }

    public static IEnumerable<Func<(string VariantName, string State, string? FillKey, string LabelKey)>> SegmentStates()
    {
        foreach (var variantName in new[] { "Light", "Dark" })
        {
            (string State, string? FillKey, string LabelKey)[] states =
            [
                ("Rest", null, "TextFillColorPrimaryBrush"),
                ("PointerOver", "SubtleFillColorSecondaryBrush", "TextFillColorPrimaryBrush"),
                ("Pressed", "SubtleFillColorTertiaryBrush", "TextFillColorSecondaryBrush"),
                ("Disabled", null, "TextFillColorDisabledBrush"),
                ("Selected", "ControlSolidFillColorDefaultBrush", "TextFillColorPrimaryBrush"),
                ("SelectedPointerOver", "ControlSolidFillColorDefaultBrush", "TextFillColorPrimaryBrush"),
                ("SelectedPressed", "ControlSolidFillColorDefaultBrush", "TextFillColorSecondaryBrush"),
                ("SelectedDisabled", "ControlSolidFillColorDefaultBrush", "TextFillColorDisabledBrush")
            ];

            foreach (var (state, fillKey, labelKey) in states)
            {
                yield return () => (variantName, state, fillKey, labelKey);
            }
        }
    }

    [Test]
    public async Task Icon_WithContentInAHorizontalControl_ShowsA16PixelIconLeftOfTheContent()
    {
        // Arrange
        var segment = new SegmentedItem { Content = "Grid", Icon = new SymbolIcon { Symbol = Symbol.Grid } };
        var segmented = new Segmented { Items = { segment, new SegmentedItem { Content = "List" } } };

        // Act
        using var window = ControlWindow.Show(segmented);

        // Assert
        var icon = BoundsInSegment(FindIconBox(segment), segment);
        var label = BoundsInSegment(FindLabel(segment), segment);
        using (Assert.Multiple())
        {
            await Assert.That(segment.Classes).Contains(":icon-left");
            await Assert.That(icon.Size).IsEqualTo(new Size(16, 16));
            await Assert.That(label.Left - icon.Right).IsEqualTo(8d).Because("the icon is 8 pixels before the content");
            await Assert.That(icon.Center.Y).IsEqualTo(label.Center.Y).Within(0.5d);
        }
    }

    [Test]
    public async Task Icon_WithContentInAVerticalControl_ShowsA20PixelIconAboveTheContent()
    {
        // Arrange
        var segment = new SegmentedItem { Content = "Grid", Icon = new SymbolIcon { Symbol = Symbol.Grid } };
        var segmented = new Segmented { Orientation = Orientation.Vertical, Items = { segment, new SegmentedItem { Content = "List" } } };

        // Act
        using var window = ControlWindow.Show(segmented);

        // Assert
        var icon = BoundsInSegment(FindIconBox(segment), segment);
        var label = BoundsInSegment(FindLabel(segment), segment);
        using (Assert.Multiple())
        {
            await Assert.That(segment.Classes).Contains(":icon-top");
            await Assert.That(icon.Size).IsEqualTo(new Size(20, 20));
            await Assert.That(label.Top - icon.Bottom).IsEqualTo(1d).Because("the icon is 1 pixel above the content");
            await Assert.That(icon.Center.X).IsEqualTo(label.Center.X).Within(0.5d);
        }
    }

    [Test]
    public async Task Content_LongerThanTheSegment_EndsInAnEllipsisAfterTheIcon()
    {
        // Arrange
        var segment = new SegmentedItem { MaxWidth = 100, Content = "Last seven days", Icon = new SymbolIcon { Symbol = Symbol.Calendar } };

        // Act
        using var window = ControlWindow.Show(segment);

        // Assert
        var text = segment.GetVisualDescendants().OfType<TextBlock>().Single(textBlock => textBlock.Text == "Last seven days");
        var icon = BoundsInSegment(FindIconBox(segment), segment);
        var label = BoundsInSegment(text, segment);
        using (Assert.Multiple())
        {
            await Assert.That(text.TextLayout.TextLines.Count).IsEqualTo(1);
            await Assert.That(text.TextLayout.TextLines[0].HasCollapsed).IsTrue().Because("the label ends in an ellipsis");
            await Assert.That(text.TextLayout.Width).IsLessThanOrEqualTo(text.Bounds.Width);
            await Assert.That(icon.Size).IsEqualTo(new Size(16, 16));
            await Assert.That(label.Left - icon.Right).IsEqualTo(8d);
            await Assert.That(label.Right).IsLessThanOrEqualTo(segment.Bounds.Width);
        }
    }

    [Test]
    public async Task Icon_WithoutContent_TakesOnlyTheWidthOfTheIcon()
    {
        // Arrange
        var segment = new SegmentedItem { Icon = new SymbolIcon { Symbol = Symbol.Grid } };
        var segmented = new Segmented { Items = { segment, new SegmentedItem { Icon = new SymbolIcon { Symbol = Symbol.List } } } };

        // Act
        using var window = ControlWindow.Show(segmented);

        // Assert
        var contentHolder = segment.GetVisualDescendants().OfType<Panel>().Single(panel => panel.Name == "ContentHolder");
        using (Assert.Multiple())
        {
            await Assert.That(segment.Classes).Contains(":icon-only");
            await Assert.That(contentHolder.Bounds.Width).IsEqualTo(FindIconBox(segment).Bounds.Width).Because("a segment without content reserves no space for a label");
        }
    }

    /// <summary>
    ///     Shows the specified control with the second segment in the specified state and reads the fill of the segment.
    /// </summary>
    /// <remarks>
    ///     A state that starts with <c>Selected</c> selects the second segment.
    ///     A state that ends with <c>Disabled</c> disables the control.
    /// </remarks>
    private static (ControlWindow Window, SegmentedItem Segment, Color Fill) ShowSegmentInState(Segmented segmented, ThemeVariant variant, string state)
    {
        segmented.SelectedIndex = state.StartsWith("Selected", StringComparison.Ordinal) ? 1 : 0;
        segmented.IsEnabled = !state.EndsWith("Disabled", StringComparison.Ordinal);
        var window = ControlWindow.Show(segmented);
        window.Window.RequestedThemeVariant = variant;
        var segment = (SegmentedItem)segmented.ContainerFromIndex(1)!;

        // The test reads the end of each state change.
        foreach (var border in segment.GetVisualDescendants().OfType<Border>())
        {
            border.Transitions = null;
        }

        IPseudoClasses pseudoClasses = segment.Classes;
        if (state.EndsWith("PointerOver", StringComparison.Ordinal) || state.EndsWith("Pressed", StringComparison.Ordinal))
        {
            pseudoClasses.Add(":pointerover");
        }

        if (state.EndsWith("Pressed", StringComparison.Ordinal))
        {
            pseudoClasses.Add(":pressed");
        }

        Dispatcher.UIThread.RunJobs();
        var (pixels, stride) = window.Capture();

        return (window, segment, ReadFill(window, pixels, stride, segment));
    }

    private static Viewbox FindIconBox(SegmentedItem segment)
    {
        return segment.GetVisualDescendants().OfType<Viewbox>().Single(box => box.Name == "PART_IconBox");
    }

    private static Rect BoundsInSegment(Visual visual, SegmentedItem segment)
    {
        return new Rect(visual.TranslatePoint(point: default, segment)!.Value, visual.Bounds.Size);
    }

    private static Color ReadColor(byte[] pixels, int stride, int column, int row)
    {
        var offset = row * stride + column * 4;

        return Color.FromRgb(pixels[offset + 2], pixels[offset + 1], pixels[offset]);
    }

    /// <summary>
    ///     Reads the rendered fill of a segment at the middle of its width, between its top edge and its label.
    /// </summary>
    private static Color ReadFill(ControlWindow window, byte[] pixels, int stride, SegmentedItem segment)
    {
        var aboveLabel = segment.TranslatePoint(new Point(segment.Bounds.Width / 2, y: 3), window.Window)!.Value;

        return ReadColor(pixels, stride, (int)aboveLabel.X, (int)aboveLabel.Y);
    }

    /// <summary>
    ///     Gets a value indicating whether two colors differ by at most the rounding of the renderer in each channel.
    /// </summary>
    private static bool IsClose(Color actual, Color expected)
    {
        return Math.Abs(actual.R - expected.R) <= 1 && Math.Abs(actual.G - expected.G) <= 1 && Math.Abs(actual.B - expected.B) <= 1;
    }

    /// <summary>
    ///     Gives the transitions of the selected fill in the template the specified easing and <see cref="ControlledEasing.Duration" />.
    /// </summary>
    /// <remarks>
    ///     The control detaches the transitions of the template from the fill while the fill doesn't slide.
    ///     The test sets the easing when the template applies.
    /// </remarks>
    private static void SetSelectionIndicatorEasing(INameScope nameScope, ControlledEasing easing)
    {
        var indicator = nameScope.Find<Border>("PART_SelectionIndicator")!;
        foreach (var transition in indicator.Transitions!.OfType<TransitionBase>())
        {
            transition.Duration = ControlledEasing.Duration;
            transition.Easing = easing;
        }
    }

    /// <summary>
    ///     Creates a style that sets the panel of each segmented control.
    /// </summary>
    /// <remarks>A control without a logical parent has no styles of the window, and its panel changes to the default panel.</remarks>
    private static Style CreateEqualPanelStyle()
    {
        return new Style(static selector => selector.OfType<Segmented>())
        {
            Setters = { new Setter(ItemsControl.ItemsPanelProperty, new FuncTemplate<Panel?>(static () => new EqualPanel())) }
        };
    }

    private static FuncTemplate<Panel?> CreateStackPanelTemplate()
    {
        return new FuncTemplate<Panel?>(static () => new StackPanel { Orientation = Orientation.Horizontal, Spacing = 2 });
    }

    /// <summary>
    ///     Measures the space between the edges of the control and its first and last segment.
    /// </summary>
    private static Thickness FindMarginsAround(Segmented segmented, Control first, Control last)
    {
        var start = first.TranslatePoint(point: default, segmented)!.Value;
        var end = last.TranslatePoint(new Point(last.Bounds.Width, last.Bounds.Height), segmented)!.Value;

        return new Thickness(start.X, start.Y, segmented.Bounds.Width - end.X, segmented.Bounds.Height - end.Y);
    }

    private static int[] FindSelectedIndexes(Segmented segmented)
    {
        return [.. Enumerable.Range(0, segmented.ItemCount).Where(index => segmented.ContainerFromIndex(index) is SegmentedItem { IsSelected: true })];
    }

    private static Border FindSelectionIndicator(Segmented segmented)
    {
        return segmented.GetVisualDescendants().OfType<Border>().Single(border => border.Name == "PART_SelectionIndicator");
    }

    private static Border FindStateFill(SegmentedItem segment)
    {
        return segment.GetVisualDescendants().OfType<Border>().Single(border => border.Name == "StateFill");
    }

    private static ContentPresenter FindLabel(SegmentedItem segment)
    {
        return segment.GetVisualDescendants().OfType<ContentPresenter>().Single(presenter => presenter.Name == "PART_ContentPresenter");
    }

    private static Segmented CreateSegmentsOfDifferentLengths()
    {
        return new Segmented
        {
            Items =
            {
                new SegmentedItem { Content = "A" },
                new SegmentedItem { Content = "A much longer label" }
            }
        };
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
}
