using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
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
}
