using System.ComponentModel;
using System.Globalization;
using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using LookupFoundation.UI.Avalonia.Playground.Controls;
using TUnit.Assertions.Enums;

namespace LookupFoundation.UI.Avalonia.Playground.Tests.Controls;

internal sealed class OptionSliderTests
{
    /// <summary>
    ///     The smallest width of a slider in the options pane of a <see cref="ControlExample" />.
    /// </summary>
    private const int OptionsPaneWidth = 207;

    [Test]
    [Arguments(1d, 123.4, 123d)]
    [Arguments(1d, 123.5, 124d)]
    [Arguments(1d, -0.4, 0d)]
    [Arguments(1d, -0.5, 0d)]
    [Arguments(0.01, 0.294, 0.29)]
    [Arguments(0.01, -0.004, 0d)]
    [Arguments(0.1, 0.32, 0.3)]
    [Arguments(0.1, 77.31, 77.3)]
    [Arguments(0.5, 0.7, 0.5)]
    [Arguments(20d, 71d, 80d)]
    public async Task Value_ThumbBetweenTwoSteps_IsTheNearestMultipleOfTheStep(double step, double position, double expectedValue)
    {
        // Arrange
        var option = new OptionSlider { Header = "Size", Minimum = -200, Maximum = 200, SmallChange = step };
        var window = Show(option);

        // Act
        FindSlider(option).Value = position;
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(option.Value).IsEqualTo(expectedValue);
            await Assert.That(double.IsNegative(option.Value)).IsFalse();
            await Assert.That(GetLabel(option)).IsEqualTo(string.Create(CultureInfo.InvariantCulture, $"Size: {expectedValue}"));
            await Assert.That(FindSlider(option).Value).IsEqualTo(position);
        }

        window.Close();
    }

    [Test]
    public async Task Drag_BetweenTwoMarks_MovesTheThumbWithThePointer()
    {
        // Arrange
        var viewModel = new OptionViewModel { Value = 2 };
        var option = new OptionSlider { Header = "Openings", Maximum = 3, TickFrequency = 1, DataContext = viewModel };
        var window = Show(option);
        var thumb = option.GetVisualDescendants().OfType<Thumb>().Single();
        var start = GetCenter(thumb, window);

        // Act
        window.MouseMove(start);
        window.MouseDown(start, MouseButton.Left);
        var thumbPositions = new List<double>();
        for (var distance = 0; distance >= -60; distance -= 10)
        {
            window.MouseMove(start.WithX(start.X + distance));
            Dispatcher.UIThread.RunJobs();
            window.UpdateLayout();
            thumbPositions.Add(GetCenter(thumb, window).X - start.X);
        }

        window.MouseUp(start.WithX(start.X - 60), MouseButton.Left);

        // Assert
        using (Assert.Multiple())
        {
            foreach (var (index, position) in thumbPositions.Index())
            {
                await Assert.That(position).IsEqualTo(-10 * index).Within(1);
            }

            await Assert.That(viewModel.AssignedValues).IsEquivalentTo([2d, 1d]).Because("the binding receives only whole numbers");
        }

        window.Close();
    }

    [Test]
    [Arguments(-1d, 1d, 0.02)]
    [Arguments(-30000d, 30000d, 500d)]
    [Arguments(0d, 4000d, 50d)]
    [Arguments(0d, 1000d, 10d)]
    [Arguments(0d, 500d, 5d)]
    [Arguments(0d, 100d, 1d)]
    [Arguments(0d, 10d, 0.1)]
    [Arguments(0d, 1d, 0.01)]
    [Arguments(90d, 280d, 2d)]
    [Arguments(90d, 330d, 2d)]
    [Arguments(90d, 270d, 1d)]
    [Arguments(140d, 440d, 2d)]
    [Arguments(200d, 600d, 5d)]
    [Arguments(240d, 600d, 2d)]
    public async Task Drag_WidthOfTheOptionsPane_SelectsEachMultipleOfTheStep(double minimum, double maximum, double step)
    {
        // Arrange
        var option = new OptionSlider
        {
            Width = OptionsPaneWidth,
            Minimum = minimum,
            Maximum = maximum,
            SmallChange = step
        };

        var window = Show(option);
        var slider = FindSlider(option);
        var start = slider.TranslatePoint(new Point(0, slider.Bounds.Height / 2), window)!.Value;
        var stepCount = (int)Math.Round((maximum - minimum) / step);
        var values = new HashSet<double>();

        // Act
        window.MouseMove(start);
        window.MouseDown(start, MouseButton.Left);
        for (var distance = 0; distance <= OptionsPaneWidth; distance++)
        {
            window.MouseMove(start.WithX(start.X + distance));
            Dispatcher.UIThread.RunJobs();
            values.Add(option.Value);
        }

        // Assert
        var expectedValues = Enumerable.Range(start: 0, stepCount + 1).Select(index => Math.Round(minimum + index * step, digits: 2));
        await Assert.That(values).IsEquivalentTo(expectedValues, CollectionOrdering.Matching);

        window.Close();
    }

    [Test]
    public async Task ArrowKeys_AtAMultiple_ChangeTheValueByOneStep()
    {
        // Arrange
        var option = new OptionSlider { Minimum = -1, Maximum = 1, SmallChange = 0.01 };
        var window = Show(option);
        FindSlider(option).Focus();

        // Act
        var values = new List<double>();
        foreach (var key in new[] { Key.Right, Key.Right, Key.Right, Key.Left, Key.Down, Key.Up })
        {
            Press(window, key);
            values.Add(option.Value);
        }

        // Assert
        await Assert.That(values).IsEquivalentTo([0.01, 0.02, 0.03, 0.02, 0.01, 0.02], CollectionOrdering.Matching);

        window.Close();
    }

    [Test]
    [Arguments(122.5)]
    [Arguments(-0.5)]
    [Arguments(-7.3)]
    public async Task ArrowKeys_ThumbBetweenTwoSteps_ChangeTheValueByOneStep(double position)
    {
        // Arrange
        var option = new OptionSlider { Minimum = -200, Maximum = 200 };
        var window = Show(option);
        FindSlider(option).Focus();
        FindSlider(option).Value = position;
        var start = option.Value;

        // Act
        Press(window, Key.Right);
        var next = option.Value;
        Press(window, Key.Left);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(next).IsEqualTo(start + 1);
            await Assert.That(option.Value).IsEqualTo(start);
        }

        window.Close();
    }

    [Test]
    public async Task PageKeys_Pressed_ChangeTheValueByOneTickMark()
    {
        // Arrange
        var option = new OptionSlider { Maximum = 1, SmallChange = 0.01, TickFrequency = 0.1, Value = 0.5 };
        var window = Show(option);
        FindSlider(option).Focus();

        // Act
        Press(window, Key.PageUp);
        var next = option.Value;
        Press(window, Key.PageDown);
        Press(window, Key.PageDown);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(next).IsEqualTo(0.6);
            await Assert.That(option.Value).IsEqualTo(0.4);
        }

        window.Close();
    }

    [Test]
    public async Task Value_ChangedByTheViewModel_MovesTheThumb()
    {
        // Arrange
        var viewModel = new OptionViewModel { Value = 120 };
        var option = new OptionSlider { Header = "Width", Minimum = 90, Maximum = 150, DataContext = viewModel };
        var window = Show(option);

        // Act
        viewModel.Value = 140;
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(FindSlider(option).Value).IsEqualTo(140);
            await Assert.That(GetLabel(option)).IsEqualTo("Width: 140");
        }

        window.Close();
    }

    [Test]
    [Arguments(120.4, 120d)]
    [Arguments(500d, 150d)]
    [Arguments(0d, 90d)]
    public async Task Value_NotAvailableOnTheSlider_ReturnsTheNearestValueToTheViewModel(double value, double expectedValue)
    {
        // Arrange
        var viewModel = new OptionViewModel { Value = 130 };
        var option = new OptionSlider { Minimum = 90, Maximum = 150, DataContext = viewModel };
        var window = Show(option);

        // Act
        viewModel.Value = value;
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(option.Value).IsEqualTo(expectedValue);
            await Assert.That(viewModel.Value).IsEqualTo(expectedValue);
            await Assert.That(FindSlider(option).Value).IsEqualTo(expectedValue);
        }

        window.Close();
    }

    [Test]
    [Arguments(Key.Home, 90d)]
    [Arguments(Key.End, 150d)]
    public async Task Value_ThumbAtAnEnd_IsTheEndOfTheRange(Key key, double expectedValue)
    {
        // Arrange
        var option = new OptionSlider { Header = "Width", Minimum = 90, Maximum = 150, Value = 120 };
        var window = Show(option);
        FindSlider(option).Focus();

        // Act
        Press(window, key);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(option.Value).IsEqualTo(expectedValue);
            await Assert.That(GetLabel(option)).IsEqualTo(string.Create(CultureInfo.InvariantCulture, $"Width: {expectedValue}"));
        }

        window.Close();
    }

    [Test]
    public async Task Maximum_BelowTheValue_MovesTheValueAndTheThumb()
    {
        // Arrange
        var viewModel = new OptionViewModel { Value = 280 };
        var option = new OptionSlider { Minimum = 90, Maximum = 280, DataContext = viewModel };
        var window = Show(option);

        // Act
        option.Maximum = 170;
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(option.Value).IsEqualTo(170);
            await Assert.That(viewModel.Value).IsEqualTo(170);
            await Assert.That(FindSlider(option).Value).IsEqualTo(170);
        }

        window.Close();
    }

    [Test]
    public async Task SmallChange_Changed_RoundsTheValueToTheOtherStep()
    {
        // Arrange
        var option = new OptionSlider { Maximum = 1, SmallChange = 0.01, Value = 0.37 };
        var window = Show(option);

        // Act
        option.SmallChange = 0.1;

        // Assert
        await Assert.That(option.Value).IsEqualTo(0.4);

        window.Close();
    }

    [Test]
    public async Task ValueChanged_ThumbMoved_IsRaisedOnceForEachValue()
    {
        // Arrange
        var option = new OptionSlider { Maximum = 10 };
        var window = Show(option);
        var values = new List<double>();
        option.ValueChanged += (_, eventArgs) => values.Add(eventArgs.NewValue);

        // Act
        foreach (var position in new[] { 0.2, 0.6, 0.9, 1.4, 1.6 })
        {
            FindSlider(option).Value = position;
        }

        // Assert
        await Assert.That(values).IsEquivalentTo([1d, 2d], CollectionOrdering.Matching);

        window.Close();
    }

    [Test]
    public async Task Label_CultureWithADecimalComma_WritesTheValueAsTheXaml()
    {
        // Arrange
        var culture = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("de-DE");

        try
        {
            // Act
            var option = new OptionSlider { Header = "SurfaceOpacity", Maximum = 1, SmallChange = 0.01, Value = 0.8 };
            var window = Show(option);

            // Assert
            await Assert.That(GetLabel(option)).IsEqualTo("SurfaceOpacity: 0.8");

            window.Close();
        }
        finally
        {
            CultureInfo.CurrentCulture = culture;
        }
    }

    [Test]
    public async Task Label_Clicked_FocusesTheSlider()
    {
        // Arrange
        var option = new OptionSlider { Header = "Width" };
        var window = Show(option);
        var center = GetCenter(FindLabel(option), window);

        // Act
        window.MouseMove(center);
        window.MouseDown(center, MouseButton.Left);
        window.MouseUp(center, MouseButton.Left);
        Dispatcher.UIThread.RunJobs();

        // Assert
        await Assert.That(FindSlider(option).IsFocused).IsTrue();

        window.Close();
    }

    [Test]
    public async Task AutomationName_Slider_IsTheHeader()
    {
        // Arrange
        var option = new OptionSlider { Header = "Width", Value = 40 };
        var window = Show(option);

        // Act
        var peer = ControlAutomationPeer.CreatePeerForElement(FindSlider(option));

        // Assert
        await Assert.That(peer.GetName()).IsEqualTo("Width");

        window.Close();
    }

    private static Window Show(OptionSlider option)
    {
        if (option.DataContext is OptionViewModel)
        {
            option.Bind(RangeBase.ValueProperty, new ReflectionBinding(nameof(OptionViewModel.Value)));
        }

        var window = new Window
        {
            Width = 240,
            Height = 200,
            Content = new StackPanel { Children = { option } }
        };

        window.Show();
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();

        return window;
    }

    private static void Press(Window window, Key key)
    {
        window.KeyPress(key, RawInputModifiers.None, PhysicalKey.None, keySymbol: null);
        window.KeyRelease(key, RawInputModifiers.None, PhysicalKey.None, keySymbol: null);
        Dispatcher.UIThread.RunJobs();
    }

    private static Point GetCenter(Visual visual, Window window)
    {
        return visual.TranslatePoint(new Point(visual.Bounds.Width / 2, visual.Bounds.Height / 2), window)!.Value;
    }

    private static string? GetLabel(OptionSlider option)
    {
        return FindLabel(option).Content as string;
    }

    private static Label FindLabel(OptionSlider option)
    {
        return option.GetVisualDescendants().OfType<Label>().Single();
    }

    private static Slider FindSlider(OptionSlider option)
    {
        return option.GetVisualDescendants().OfType<Slider>().Single();
    }

    /// <summary>
    ///     Represents a view model that records each value that a binding assigns.
    /// </summary>
    private sealed class OptionViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        public List<double> AssignedValues { get; } = [];

        public double Value
        {
            get;
            set
            {
                field = value;
                AssignedValues.Add(value);
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Value)));
            }
        }
    }
}
