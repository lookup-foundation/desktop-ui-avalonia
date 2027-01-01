using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;
using LookupFoundation.UI.Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Tests.Theme;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Controls;

[TestExecutor<HeadlessTestExecutor>]
public sealed class PropertySizerTests
{
    private const double InitialLength = 120;

    [Test]
    [Arguments(30)]
    [Arguments(-30)]
    public async Task Drag_VerticalBar_ChangesTheWidthByTheHorizontalMovement(double movement)
    {
        // Arrange
        var (content, pane, sizer) = CreatePane(Orientation.Vertical);
        using var window = ControlWindow.Show(content);

        // Act
        Drag(window, sizer, new Vector(movement, 7));

        // Assert
        await Assert.That(pane.Width).IsEqualTo(InitialLength + movement);
    }

    [Test]
    [Arguments(30)]
    [Arguments(-30)]
    public async Task Drag_HorizontalBar_ChangesTheHeightByTheVerticalMovement(double movement)
    {
        // Arrange
        var (content, pane, sizer) = CreatePane(Orientation.Horizontal);
        using var window = ControlWindow.Show(content);

        // Act
        Drag(window, sizer, new Vector(7, movement));

        // Assert
        await Assert.That(pane.Height).IsEqualTo(InitialLength + movement);
    }

    [Test]
    public async Task Drag_RightToLeft_IncreasesTheWidthWithAMovementToTheLeft()
    {
        // Arrange
        var (content, pane, sizer) = CreatePane(Orientation.Vertical);
        content.Width = 300;
        content.FlowDirection = FlowDirection.RightToLeft;
        using var window = ControlWindow.Show(content);

        // Act
        Drag(window, sizer, new Vector(-30, 0));

        // Assert
        await Assert.That(pane.Width).IsEqualTo(InitialLength + 30);
    }

    [Test]
    public async Task Drag_SeveralMovesBeforeALayout_FollowsThePointer()
    {
        // Arrange
        var (content, pane, sizer) = CreatePane(Orientation.Vertical);
        using var window = ControlWindow.Show(content);
        var start = Center(window.Window, sizer);

        // Act
        window.Window.MouseDown(start, MouseButton.Left);
        window.Window.MouseMove(start + new Vector(10, 0));
        window.Window.MouseMove(start + new Vector(20, 0));
        window.Window.MouseMove(start + new Vector(30, 0));
        window.Window.MouseUp(start + new Vector(30, 0), MouseButton.Left);

        // Assert
        await Assert.That(pane.Width).IsEqualTo(InitialLength + 30);
    }

    [Test]
    [Arguments(-200, 100)]
    [Arguments(200, 150)]
    public async Task Drag_PastALimit_StopsAtTheLimitUntilThePointerReturns(double movement, double limit)
    {
        // Arrange
        var (content, pane, sizer) = CreatePane(Orientation.Vertical);
        sizer.Minimum = 100;
        sizer.Maximum = 150;
        using var window = ControlWindow.Show(content, width: 600);
        var start = Center(window.Window, sizer);

        // Act
        window.Window.MouseDown(start, MouseButton.Left);
        window.Window.MouseMove(start + new Vector(movement, 0));
        Dispatcher.UIThread.RunJobs();
        var widthPastTheLimit = pane.Width;

        window.Window.MouseMove(start + new Vector(5, 0));
        Dispatcher.UIThread.RunJobs();
        var widthAfterTheReturn = pane.Width;
        window.Window.MouseUp(start + new Vector(5, 0), MouseButton.Left);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(widthPastTheLimit).IsEqualTo(limit);
            await Assert.That(widthAfterTheReturn).IsEqualTo(InitialLength + 5);
        }
    }

    [Test]
    public async Task Click_NumberAboveTheMaximum_RemainsUnchanged()
    {
        // Arrange
        var (content, pane, sizer) = CreatePane(Orientation.Vertical);
        sizer.Maximum = InitialLength - 20;
        using var window = ControlWindow.Show(content);

        // Act
        window.Click(sizer);

        // Assert
        await Assert.That(pane.Width).IsEqualTo(InitialLength);
    }

    [Test]
    public async Task PointerMove_AfterTheRelease_DoesNotChangeTheNumber()
    {
        // Arrange
        var (content, pane, sizer) = CreatePane(Orientation.Vertical);
        using var window = ControlWindow.Show(content);
        Drag(window, sizer, new Vector(30, 0));

        // Act
        window.Window.MouseMove(Center(window.Window, sizer) + new Vector(2, 0));
        Dispatcher.UIThread.RunJobs();

        // Assert
        await Assert.That(pane.Width).IsEqualTo(InitialLength + 30);
    }

    [Test]
    public async Task DragDelta_Raised_FindsTheChangedNumber()
    {
        // Arrange
        var (content, _, sizer) = CreatePane(Orientation.Vertical);
        var numbers = new List<double>();
        sizer.DragDelta += (_, _) => numbers.Add(sizer.Binding);
        using var window = ControlWindow.Show(content);

        // Act
        Drag(window, sizer, new Vector(30, 0));

        // Assert
        await Assert.That(numbers).IsEquivalentTo([InitialLength + 30]);
    }

    [Test]
    public async Task DoubleTapped_ApplicationSetsTheNumber_NextDragStartsFromIt()
    {
        // Arrange
        var (content, pane, sizer) = CreatePane(Orientation.Vertical);
        sizer.DoubleTapped += (_, _) => pane.Width = 80;
        using var window = ControlWindow.Show(content);
        Drag(window, sizer, new Vector(30, 0));

        // Act
        window.Click(sizer);
        window.Click(sizer);
        var widthAfterTheDoubleClick = pane.Width;
        Drag(window, sizer, new Vector(10, 0));

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(widthAfterTheDoubleClick).IsEqualTo(80d);
            await Assert.That(pane.Width).IsEqualTo(90d);
        }
    }

    [Test]
    public async Task DoubleTapped_PointerMovesBeforeTheRelease_PreservesTheNumberOfTheApplication()
    {
        // Arrange
        var (content, pane, sizer) = CreatePane(Orientation.Vertical);
        sizer.DoubleTapped += (_, _) => pane.Width = 80;
        using var window = ControlWindow.Show(content);

        // Act
        window.Click(sizer);
        Drag(window, sizer, new Vector(1, 0));

        // Assert
        await Assert.That(pane.Width).IsEqualTo(80d);
    }

    [Test]
    public async Task Drag_ApplicationLimitsTheNumber_FollowsThePointerBack()
    {
        // Arrange
        var (content, pane, sizer) = CreatePane(Orientation.Vertical);
        pane.PropertyChanged += (_, change) =>
        {
            if (change.Property == Layoutable.WidthProperty && pane.Width > 130)
            {
                pane.Width = 130;
            }
        };
        using var window = ControlWindow.Show(content);
        var start = Center(window.Window, sizer);

        // Act
        window.Window.MouseDown(start, MouseButton.Left);
        window.Window.MouseMove(start + new Vector(50, 0));
        var limitedWidth = pane.Width;
        window.Window.MouseMove(start + new Vector(5, 0));
        window.Window.MouseUp(start + new Vector(5, 0), MouseButton.Left);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(limitedWidth).IsEqualTo(130d);
            await Assert.That(pane.Width).IsEqualTo(InitialLength + 5);
        }
    }

    [Test]
    [Arguments(Orientation.Vertical, FlowDirection.LeftToRight, Key.Left, -5)]
    [Arguments(Orientation.Vertical, FlowDirection.LeftToRight, Key.Right, 5)]
    [Arguments(Orientation.Vertical, FlowDirection.RightToLeft, Key.Left, 5)]
    [Arguments(Orientation.Vertical, FlowDirection.RightToLeft, Key.Right, -5)]
    [Arguments(Orientation.Horizontal, FlowDirection.LeftToRight, Key.Up, -5)]
    [Arguments(Orientation.Horizontal, FlowDirection.LeftToRight, Key.Down, 5)]
    [Arguments(Orientation.Horizontal, FlowDirection.RightToLeft, Key.Down, 5)]
    public async Task KeyDown_ArrowKeyOfTheBar_ChangesTheNumberByTheIncrement(Orientation orientation, FlowDirection flowDirection, Key key, double change)
    {
        // Arrange
        var (content, _, sizer) = CreatePane(orientation);
        content.FlowDirection = flowDirection;
        sizer.KeyboardIncrement = 5;
        using var window = ControlWindow.Show(content);
        sizer.Focus(NavigationMethod.Tab);

        // Act
        window.Press(key);

        // Assert
        await Assert.That(sizer.Binding).IsEqualTo(InitialLength + change);
    }

    [Test]
    [Arguments(Key.Left, 116)]
    [Arguments(Key.Right, 124)]
    public async Task KeyDown_NearALimit_StopsAtTheLimit(Key key, double limit)
    {
        // Arrange
        var (content, _, sizer) = CreatePane(Orientation.Vertical);
        sizer.Minimum = 116;
        sizer.Maximum = 124;
        using var window = ControlWindow.Show(content);
        sizer.Focus(NavigationMethod.Tab);

        // Act
        window.Press(key);
        window.Press(key);

        // Assert
        await Assert.That(sizer.Binding).IsEqualTo(limit);
    }

    [Test]
    [Arguments(Key.Left, RawInputModifiers.None, false)]
    [Arguments(Key.Left, RawInputModifiers.Alt, true)]
    [Arguments(Key.Up, RawInputModifiers.None, true)]
    [Arguments(Key.Enter, RawInputModifiers.None, true)]
    public async Task KeyDown_OnlyAnArrowKeyOfTheBar_IsHandled(Key key, RawInputModifiers modifiers, bool isPassedOn)
    {
        // Arrange
        var (content, _, sizer) = CreatePane(Orientation.Vertical);
        var passedKeys = new List<Key>();
        content.KeyDown += (_, eventArgs) => passedKeys.Add(eventArgs.Key);
        using var window = ControlWindow.Show(content);
        sizer.Focus(NavigationMethod.Tab);

        // Act
        window.Press(key, modifiers);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(passedKeys).IsEquivalentTo(isPassedOn ? [key] : Array.Empty<Key>());
            await Assert.That(sizer.Binding).IsEqualTo(isPassedOn ? InitialLength : InitialLength - 8);
        }
    }

    [Test]
    public async Task KeyDown_DuringADrag_DoesNotChangeTheNumber()
    {
        // Arrange
        var (content, pane, sizer) = CreatePane(Orientation.Vertical);
        using var window = ControlWindow.Show(content);
        var start = Center(window.Window, sizer);
        window.Window.MouseDown(start, MouseButton.Left);
        window.Window.MouseMove(start + new Vector(30, 0));

        // Act
        window.Press(Key.Right);

        // Assert
        await Assert.That(pane.Width).IsEqualTo(InitialLength + 30);
    }

    [Test]
    [Arguments("Light")]
    [Arguments("Dark")]
    public async Task PointerOver_BesideAGridSplitter_HasTheSameFill(string variantName)
    {
        // Arrange
        using var colors = ThemeColors.Open(variantName == "Dark" ? ThemeVariant.Dark : ThemeVariant.Light);
        var sizer = new PropertySizer { Height = 40 };
        var splitter = new GridSplitter { Height = 40 };
        colors.Show(new StackPanel { Orientation = Orientation.Horizontal, Children = { sizer, splitter } });
        var window = (Window)TopLevel.GetTopLevel(sizer)!;

        // Act
        window.MouseMove(Center(window, sizer));
        Dispatcher.UIThread.RunJobs();
        var fill = ReadColor(sizer.Background);

        window.MouseMove(Center(window, splitter));
        Dispatcher.UIThread.RunJobs();
        var splitterFill = ReadColor(splitter.Background);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(fill).IsEqualTo(splitterFill);
            await Assert.That(fill).IsNotEqualTo(ReadColor(sizer.Background));
            await Assert.That(sizer.Bounds.Width).IsEqualTo(splitter.Bounds.Width);
        }
    }

    [Test]
    public async Task PointerOver_ReplacedKey_ChangesTheFillOfBothSplitters()
    {
        // Arrange
        Application.Current!.Resources["GridSplitterBackgroundPointerOver"] = Brushes.Green;
        var sizer = new PropertySizer { Height = 40 };
        var splitter = new GridSplitter { Height = 40 };
        using var window = ControlWindow.Show(new StackPanel { Orientation = Orientation.Horizontal, Children = { sizer, splitter } });

        // Act
        window.Window.MouseMove(Center(window.Window, sizer));
        Dispatcher.UIThread.RunJobs();
        var fill = sizer.Background;

        window.Window.MouseMove(Center(window.Window, splitter));
        Dispatcher.UIThread.RunJobs();
        var splitterFill = splitter.Background;

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(fill).IsEqualTo(Brushes.Green);
            await Assert.That(splitterFill).IsEqualTo(Brushes.Green);
        }
    }

    [Test]
    public async Task Focus_Keyboard_ShowsTheFrameOfAGridSplitter()
    {
        // Arrange
        var sizer = new PropertySizer { Height = 40, Margin = new Thickness(20) };
        var splitter = new GridSplitter { Height = 40, Margin = new Thickness(20) };
        using var window = ControlWindow.Show(new StackPanel { Orientation = Orientation.Horizontal, Children = { sizer, splitter } });

        // Act
        var frame = window.ReadFocusFrame(sizer, sizer);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(frame).Contains('#');
            await Assert.That(frame).IsEqualTo(window.ReadFocusFrame(splitter, splitter));
        }
    }

    /// <summary>
    ///     Creates a pane and a splitter at its right or bottom edge that changes its width or height.
    /// </summary>
    private static (StackPanel Content, Border Pane, PropertySizer Sizer) CreatePane(Orientation orientation)
    {
        var isVertical = orientation is Orientation.Vertical;
        var pane = new Border { Width = isVertical ? InitialLength : 40, Height = isVertical ? 40 : InitialLength };
        var sizer = new PropertySizer { Orientation = orientation };
        sizer[!PropertySizer.BindingProperty] = pane[!!(isVertical ? Layoutable.WidthProperty : Layoutable.HeightProperty)];

        var content = new StackPanel
        {
            Orientation = isVertical ? Orientation.Horizontal : Orientation.Vertical,
            Children = { pane, sizer }
        };

        return (content, pane, sizer);
    }

    private static void Drag(ControlWindow window, PropertySizer sizer, Vector movement)
    {
        var start = Center(window.Window, sizer);
        window.Window.MouseDown(start, MouseButton.Left);
        window.Window.MouseMove(start + movement);
        window.Window.MouseUp(start + movement, MouseButton.Left);
        Dispatcher.UIThread.RunJobs();
    }

    private static Point Center(Window window, Control control)
    {
        return control.TranslatePoint(new Point(control.Bounds.Width / 2, control.Bounds.Height / 2), window)!.Value;
    }

    private static Color ReadColor(IBrush? brush)
    {
        return brush is ISolidColorBrush solid ? solid.Color : throw new InvalidOperationException($"The splitter paints {brush?.GetType().Name ?? "no brush"} in place of a solid color brush.");
    }
}
