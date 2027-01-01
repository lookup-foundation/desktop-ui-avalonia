using Avalonia.Controls;
using Avalonia.Logging;
using Avalonia.VisualTree;
using LookupFoundation.UI.Avalonia.Logging;
using LookupFoundation.UI.Avalonia.Tests.Logging;
using Microsoft.Extensions.Logging;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.DataGrid;

[TestExecutor<HeadlessTestExecutor>]
internal sealed class DataGridLayoutTests
{
    [Test]
    [Arguments(double.PositiveInfinity)]
    [Arguments(360d)]
    public async Task Show_ContentSizedInAScrollViewer_SettlesWithoutALayoutCycle(double maxHeight)
    {
        // Arrange
        var loggerFactory = new RecordingLoggerFactory(LogLevel.Warning);
        var previousSink = Logger.Sink;
        var dataGrid = DataGridFixtures.CreateDataGrid(DataGridFixtures.CreateItems());
        dataGrid.MaxHeight = maxHeight;

        Logger.Sink = new LoggerFactoryLogSink(loggerFactory);

        // Act
        var window = DataGridFixtures.Show(new ScrollViewer { Content = new StackPanel { Children = { dataGrid } } });
        var rowCount = dataGrid.GetVisualDescendants().OfType<DataGridRow>().Count(row => row is { IsVisible: true, IsPlaceholder: false });
        window.Close();
        Logger.Sink = previousSink;

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(loggerFactory.Entries.Select(entry => entry.Message)).IsEmpty()
                .Because("ProDataGrid pull request 441 skips the measure of a rows presenter arranged at its desired height: without it, every arrange of the grid requests a measure until Avalonia logs a layout cycle");

            await Assert.That(rowCount).IsEqualTo(2);
        }
    }
}
