using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Threading;
using Avalonia.VisualTree;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Theme;

[TestExecutor<HeadlessTestExecutor>]
public sealed class AutoCompleteBoxThemeTests
{
    [Test]
    public async Task OpenDropDown_SelectedSuggestion_FillStaysInsideTheBorderOfTheDropDown()
    {
        // Arrange
        var box = new AutoCompleteBox
        {
            Width = 280,
            MinimumPrefixLength = 0,
            ItemsSource = new[] { "Lisbon", "London", "Lyon" }
        };

        using var window = ControlWindow.Show(box);
        var container = (Border)box.GetVisualDescendants().OfType<Popup>().Single().Child!;
        var list = (ListBox)container.Child!;

        // Act
        box.Focus();
        box.Text = "L";
        box.IsDropDownOpen = true;
        Dispatcher.UIThread.RunJobs();
        list.SelectedIndex = 1;
        Dispatcher.UIThread.RunJobs();

        // Assert
        var fill = list.ContainerFromIndex(1)!.GetVisualDescendants().OfType<ContentPresenter>().First(presenter => presenter.Name == "PART_ContentPresenter");
        var fillBounds = new Rect(fill.TranslatePoint(point: default, container)!.Value, fill.Bounds.Size);
        var innerBounds = new Rect(container.Bounds.Size).Deflate(container.BorderThickness);
        await Assert.That(innerBounds.Contains(fillBounds)).IsTrue();
    }
}
