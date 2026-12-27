using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Markup.Xaml.Styling;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
using LookupFoundation.UI.Avalonia.Tests.Theme;
using LookupFoundation.UI.Avalonia.Theme;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.DataGrid;

// The namespace LookupFoundation.UI.Avalonia.DataGrid hides the control type of the same name.
using DataGrid = global::Avalonia.Controls.DataGrid;

[TestExecutor<HeadlessTestExecutor>]
public sealed class DataGridSubtleClassTests
{
    private const int PaneWidth = 240;
    private const int PaneHeight = 200;
    private const int ColumnWidth = 160;

    private static readonly Point PaneCenter = new(PaneWidth / 2d, PaneHeight / 2d);

    [Test]
    [Arguments("Light")]
    [Arguments("Dark")]
    public async Task SubtleDataGrid_Shown_DrawsNoFrame(string variantName)
    {
        // Arrange
        var dataGrid = CreateDataGrid();

        // Act
        using var window = ShowInPane(dataGrid, variantName);

        // Assert
        var border = DataGridFixtures.FindPart<Border>(dataGrid, "DataGridBorder");
        using (Assert.Multiple())
        {
            await Assert.That(((ISolidColorBrush)border.Background!).Color.A).IsEqualTo((byte)0);
            await Assert.That(border.BorderThickness).IsEqualTo(new Thickness(0));
            await Assert.That(border.CornerRadius).IsEqualTo(new CornerRadius(0));
        }
    }

    [Test]
    [Arguments("Light")]
    [Arguments("Dark")]
    public async Task SubtleDataGrid_SelectedRow_HasAnotherFillThanThePane(string variantName)
    {
        // Arrange
        var dataGrid = CreateDataGrid();
        using var window = ShowInPane(dataGrid, variantName);

        // Act
        dataGrid.SelectedIndex = 0;
        Dispatcher.UIThread.RunJobs();

        // Assert
        var rows = dataGrid.GetVisualDescendants().OfType<DataGridRow>().OrderBy(row => row.Index).ToList();
        await Assert.That(CaptureRowFill(window, rows[0])).IsNotEqualTo(CaptureRowFill(window, rows[1]));
    }

    [Test]
    [Arguments(DensityStyle.Normal, DensityStyle.Compact, 24d)]
    [Arguments(DensityStyle.Compact, DensityStyle.Normal, 32d)]
    public async Task SubtleDataGrid_DensityChangesWhileShown_RowsTakeTheHeightOfTheDensity(DensityStyle density, DensityStyle otherDensity, double expectedHeight)
    {
        // Arrange
        var theme = ThemeLookup.FindTheme(Application.Current!);
        theme.DensityStyle = density;
        var dataGrid = CreateDataGrid();
        using var window = ShowInPane(dataGrid, "Light");

        // Act
        theme.DensityStyle = otherDensity;
        Dispatcher.UIThread.RunJobs();

        // Assert
        await Assert.That(DataGridFixtures.Find<DataGridRow>(dataGrid).Bounds.Height).IsEqualTo(expectedHeight);
    }

    [Test]
    [Arguments("Light")]
    [Arguments("Dark")]
    public async Task SubtleDataGrid_ScrolledHorizontally_DrawsNothingUnderTheFrozenColumn(string variantName)
    {
        // Arrange
        var dataGrid = CreateDataGrid();
        dataGrid.FrozenColumnCount = 1;
        using var window = ShowInPane(dataGrid, variantName);
        window.Window.MouseMove(PaneCenter);
        var frozenColumn = new PixelRect(x: 0, y: 0, ColumnWidth - 1, PaneHeight - 20);
        var scrolledColumn = new PixelRect(ColumnWidth, y: 0, PaneWidth - ColumnWidth, PaneHeight - 20);
        var frozenBefore = CapturePixels(window, frozenColumn);
        var scrolledBefore = CapturePixels(window, scrolledColumn);

        // Act
        window.Window.MouseWheel(PaneCenter, new Vector(-1, 0));
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(CapturePixels(window, frozenColumn).SequenceEqual(frozenBefore)).IsTrue();
            await Assert.That(CapturePixels(window, scrolledColumn).SequenceEqual(scrolledBefore)).IsFalse();
        }
    }

    [Test]
    [Arguments("Light")]
    [Arguments("Dark")]
    public async Task SubtleDataGrid_ScrolledVertically_DrawsNothingUnderTheHeaders(string variantName)
    {
        // Arrange
        var dataGrid = CreateDataGrid();
        using var window = ShowInPane(dataGrid, variantName);
        window.Window.MouseMove(PaneCenter);
        var headers = new PixelRect(x: 0, y: 0, PaneWidth, height: 31);
        var rows = new PixelRect(x: 0, y: 32, PaneWidth, PaneHeight - 32);
        var headersBefore = CapturePixels(window, headers);
        var rowsBefore = CapturePixels(window, rows);

        // Act
        window.Window.MouseWheel(PaneCenter, new Vector(0, -1));
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(CapturePixels(window, headers).SequenceEqual(headersBefore)).IsTrue();
            await Assert.That(CapturePixels(window, rows).SequenceEqual(rowsBefore)).IsFalse();
        }
    }

    private static DataGrid CreateDataGrid()
    {
        var items = Enumerable.Range(1, 40).Select(number => new DataGridItem { Name = $"Name {number}", Group = $"Group {number}" }).ToList();
        var dataGrid = DataGridFixtures.CreateDataGrid(items);
        dataGrid.Classes.Add("subtle");
        dataGrid.Width = PaneWidth;
        dataGrid.Height = PaneHeight;
        foreach (var column in dataGrid.Columns)
        {
            column.Width = new DataGridLength(ColumnWidth);
        }

        return dataGrid;
    }

    private static ControlWindow ShowInPane(DataGrid dataGrid, string variantName)
    {
        var pane = new ThemeVariantScope
        {
            RequestedThemeVariant = variantName == "Dark" ? ThemeVariant.Dark : ThemeVariant.Light,
            Styles =
            {
                new StyleInclude(DataGridFixtures.DataGridStylesSource)
                {
                    Source = DataGridFixtures.DataGridStylesSource
                }
            },
            Child = new Border
            {
                Background = variantName == "Dark" ? Brushes.Black : Brushes.White,
                Child = dataGrid
            }
        };

        return ControlWindow.Show(pane);
    }

    private static uint CaptureRowFill(ControlWindow window, DataGridRow row)
    {
        var point = row.TranslatePoint(new Point(ColumnWidth - 8, 4), window.Window)!.Value;

        return CapturePixels(window, new PixelRect((int)point.X, (int)point.Y, width: 1, height: 1)).Single();
    }

    private static List<uint> CapturePixels(ControlWindow window, PixelRect area)
    {
        var (pixels, stride) = window.Capture();

        return Enumerable.Range(area.Y, area.Height)
            .SelectMany(y => Enumerable.Range(area.X, area.Width).Select(x => BitConverter.ToUInt32(pixels, y * stride + x * 4)))
            .ToList();
    }
}
