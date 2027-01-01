using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;
using LookupFoundation.UI.Avalonia.Controls;
using TUnit.Assertions.Enums;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Controls;

[TestExecutor<HeadlessTestExecutor>]
internal sealed class AlternatingPanelTests
{
    [Test]
    public async Task AlternationBrushes_RowHidden_AlternatesOverTheVisibleRowsOnly()
    {
        // Arrange
        var panel = CreatePanel(rowCount: 4);
        using var window = ControlWindow.Show(panel);

        // Act
        panel.Children[1].IsVisible = false;
        Dispatcher.UIThread.RunJobs();

        // Assert
        await Assert.That(ReadBackgrounds(panel, 0, 2, 3)).IsEquivalentTo(new IBrush?[] { Brushes.White, Brushes.Gray, Brushes.White }, CollectionOrdering.Matching);
    }

    [Test]
    public async Task AlternationBrushes_RowRemoved_AlternatesTheRemainingRowsAgain()
    {
        // Arrange
        var panel = CreatePanel(rowCount: 3);
        using var window = ControlWindow.Show(panel);

        // Act
        panel.Children.RemoveAt(0);
        Dispatcher.UIThread.RunJobs();

        // Assert
        await Assert.That(ReadBackgrounds(panel, 0, 1)).IsEquivalentTo(new IBrush?[] { Brushes.White, Brushes.Gray }, CollectionOrdering.Matching);
    }

    [Test]
    public async Task AlternationBrushes_Replaced_AlternatesTheNewBrushes()
    {
        // Arrange
        var panel = CreatePanel(rowCount: 3);
        using var window = ControlWindow.Show(panel);

        // Act
        panel.AlternationBrushes = [Brushes.Red, Brushes.Blue];

        // Assert
        await Assert.That(ReadBackgrounds(panel, 0, 1, 2)).IsEquivalentTo(new IBrush?[] { Brushes.Red, Brushes.Blue, Brushes.Red }, CollectionOrdering.Matching);
    }

    [Test]
    public async Task AlternationBrushes_SetToNull_RemovesTheBackgrounds()
    {
        // Arrange
        var panel = CreatePanel(rowCount: 2);
        using var window = ControlWindow.Show(panel);

        // Act
        panel.AlternationBrushes = null;

        // Assert
        await Assert.That(ReadBackgrounds(panel, 0, 1)).IsEquivalentTo(new IBrush?[] { null, null }, CollectionOrdering.Matching);
    }

    private static AlternatingPanel CreatePanel(int rowCount)
    {
        var panel = new AlternatingPanel { AlternationBrushes = [Brushes.White, Brushes.Gray] };
        for (var row = 0; row < rowCount; row++)
        {
            panel.Children.Add(new StackPanel { Height = 20, Width = 100 });
        }

        return panel;
    }

    private static List<IBrush?> ReadBackgrounds(AlternatingPanel panel, params int[] rowIndexes)
    {
        return rowIndexes.Select(index => ((Panel)panel.Children[index]).Background).ToList();
    }
}
