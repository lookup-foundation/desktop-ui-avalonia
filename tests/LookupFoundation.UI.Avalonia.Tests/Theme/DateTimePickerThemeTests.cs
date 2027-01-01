using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Theme;

[TestExecutor<HeadlessTestExecutor>]
public sealed class DateTimePickerThemeTests
{
    [Test]
    [Arguments("DatePicker")]
    [Arguments("TimePicker")]
    public async Task Show_PickerFlyout_InsetsTheFillsOfTheItemsAsTheHighlightBand(string pickerName)
    {
        // Arrange
        TemplatedControl presenter = pickerName switch
        {
            "DatePicker" => new DatePickerPresenter { Width = 420 },
            "TimePicker" => new TimePickerPresenter { Width = 420 },
            _ => throw new ArgumentOutOfRangeException(nameof(pickerName), pickerName, message: null)
        };

        // Act
        using var window = ControlWindow.Show(presenter, width: 500, height: 500);

        // Assert
        var band = presenter.GetTemplateDescendants().OfType<Border>().Single(border => border.Name == "HighlightRect");
        var bandBounds = new Rect(band.TranslatePoint(point: default, presenter)!.Value, band.Bounds.Size);
        var fillBounds = presenter.GetVisualDescendants()
            .OfType<ListBoxItem>()
            .Select(item => item.GetVisualDescendants().OfType<ContentPresenter>().First(fill => fill.Name == "PART_ContentPresenter"))
            .Select(fill => new Rect(fill.TranslatePoint(point: default, presenter)!.Value, fill.Bounds.Size))
            .ToList();

        await Assert.That((fillBounds.Min(bounds => bounds.Left), fillBounds.Max(bounds => bounds.Right))).IsEqualTo((bandBounds.Left, bandBounds.Right));
    }

    [Test]
    [MatrixDataSource]
    public async Task Open_Keyboard_ShowsTheFocusFrameInsideTheFirstColumn([Matrix("DatePicker", "TimePicker")] string pickerName, [Matrix(1, 2)] int openings)
    {
        // Arrange
        var picker = CreatePicker(pickerName);
        using var window = ControlWindow.Show(picker, width: 500, height: 600);
        var button = FindFlyoutButton(picker);

        // Act
        for (var opening = 1; opening <= openings; opening++)
        {
            // The closed flyout returns the focus to the button without a navigation method
            window.Press(Key.Escape);
            window.Window.FocusManager.Focus(null);
            button.Focus(NavigationMethod.Tab);
            window.Press(Key.Enter);
        }

        // Assert
        var column = FindFocusedColumn(window);
        using (Assert.Multiple())
        {
            await Assert.That(column.Name).IsEqualTo(pickerName == "DatePicker" ? "PART_MonthSelector" : "PART_HourSelector");
            await Assert.That(FindFocusFrames(window, column)).IsEquivalentTo([ReadBounds(window, column)]);
        }
    }

    [Test]
    [Arguments("DatePicker")]
    [Arguments("TimePicker")]
    public async Task Open_Click_ShowsNoFocusFrame(string pickerName)
    {
        // Arrange
        var picker = CreatePicker(pickerName);
        using var window = ControlWindow.Show(picker, width: 500, height: 600);

        // Act
        window.Click(FindFlyoutButton(picker));

        // Assert
        var column = FindFocusedColumn(window);
        await Assert.That(FindFocusFrames(window, column)).IsEmpty();
    }

    [Test]
    [Arguments("DatePicker", "PART_DaySelector")]
    [Arguments("TimePicker", "PART_MinuteSelector")]
    public async Task TabKey_OpenFlyout_MovesTheFocusFrameToTheSecondColumn(string pickerName, string expectedColumn)
    {
        // Arrange
        var picker = CreatePicker(pickerName);
        using var window = ControlWindow.Show(picker, width: 500, height: 600);
        window.Click(FindFlyoutButton(picker));

        // Act
        window.Press(Key.Tab);

        // Assert
        var column = FindFocusedColumn(window);
        using (Assert.Multiple())
        {
            await Assert.That(column.Name).IsEqualTo(expectedColumn);
            await Assert.That(FindFocusFrames(window, column)).IsEquivalentTo([ReadBounds(window, column)]);
        }
    }

    private static TemplatedControl CreatePicker(string pickerName)
    {
        return pickerName switch
        {
            "DatePicker" => new DatePicker { Margin = new Thickness(0, 250, 0, 0) },
            "TimePicker" => new TimePicker { Margin = new Thickness(0, 250, 0, 0) },
            _ => throw new ArgumentOutOfRangeException(nameof(pickerName), pickerName, message: null)
        };
    }

    private static Button FindFlyoutButton(TemplatedControl picker)
    {
        return picker.GetTemplateDescendants().OfType<Button>().Single(button => button.Name == "PART_FlyoutButton");
    }

    /// <summary>
    ///     Finds the column of the open flyout that the arrow keys change.
    /// </summary>
    /// <param name="window">The window with the flyout.</param>
    /// <returns>The focused column.</returns>
    private static DateTimePickerPanel FindFocusedColumn(ControlWindow window)
    {
        return (DateTimePickerPanel)window.Window.FocusManager.GetFocusedElement()!;
    }

    /// <summary>
    ///     Finds the focus frames of the open flyout.
    /// </summary>
    /// <param name="window">The window with the flyout.</param>
    /// <param name="column">A column of the flyout.</param>
    /// <returns>The bounds of each frame in the coordinates of the window.</returns>
    private static List<Rect> FindFocusFrames(ControlWindow window, DateTimePickerPanel column)
    {
        Dispatcher.UIThread.RunJobs();

        return [.. AdornerLayer.GetAdornerLayer(column)!.Children.Select(frame => ReadBounds(window, frame))];
    }

    private static Rect ReadBounds(ControlWindow window, Visual visual)
    {
        return new Rect(visual.TranslatePoint(point: default, window.Window)!.Value, visual.Bounds.Size);
    }
}
