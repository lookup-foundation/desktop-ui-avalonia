using System.ComponentModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Shapes;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
using LookupFoundation.UI.Avalonia.Tests.Theme;
using LookupFoundation.UI.Avalonia.Theme;
using TUnit.Assertions.Enums;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.DataGrid;

[TestExecutor<HeadlessTestExecutor>]
public sealed class DataGridThemeTests
{
    [Test]
    [Arguments(DensityStyle.Normal, 32d)]
    [Arguments(DensityStyle.Compact, 24d)]
    public async Task RowHeight_DensityChangesWhileShown_FollowsTheDensity(DensityStyle density, double expectedHeight)
    {
        // Arrange
        var theme = ThemeLookup.FindTheme(Application.Current!);
        var dataGrid = DataGridFixtures.CreateDataGrid(DataGridFixtures.CreateItems());
        var window = DataGridFixtures.Show(dataGrid);

        // Act
        theme.DensityStyle = density;
        Dispatcher.UIThread.RunJobs();

        // Assert
        try
        {
            await Assert.That(DataGridFixtures.Find<DataGridRow>(dataGrid).Bounds.Height).IsEqualTo(expectedHeight);
        }
        finally
        {
            window.Close();
            theme.DensityStyle = DensityStyle.Normal;
        }
    }

    [Test]
    [Arguments(DensityStyle.Normal, 32d)]
    [Arguments(DensityStyle.Compact, 24d)]
    public async Task RowGroupHeader_GroupedItems_ShowsEachKeyOnTheGroupFillAtTheRowHeight(DensityStyle density, double expectedHeight)
    {
        // Arrange
        var theme = ThemeLookup.FindTheme(Application.Current!);
        var dataGrid = DataGridFixtures.CreateDataGrid(DataGridFixtures.GroupByGroup(DataGridFixtures.CreateItems()));

        theme.DensityStyle = density;

        // Act
        var window = DataGridFixtures.Show(dataGrid, ThemeVariant.Dark);
        var groupFill = ((ISolidColorBrush)window.FindResource(ThemeVariant.Dark, "SubtleFillColorSecondaryBrush")!).Color;
        var groupHeaders = dataGrid.GetVisualDescendants().OfType<DataGridRowGroupHeader>().ToList();
        var shownTexts = groupHeaders
            .SelectMany(header => header.GetVisualDescendants().OfType<TextBlock>())
            .Where(text => text.IsEffectivelyVisible)
            .Select(text => text.Text)
            .ToList();

        // Assert
        try
        {
            using (Assert.Multiple())
            {
                await Assert.That(groupHeaders).Count().IsEqualTo(2);
                await Assert.That(shownTexts).Contains("Engineering");
                await Assert.That(shownTexts).Contains("Research");

                foreach (var groupHeader in groupHeaders)
                {
                    await Assert.That(((ISolidColorBrush)groupHeader.Background!).Color).IsEqualTo(groupFill);
                    await Assert.That(groupHeader.Bounds.Height).IsEqualTo(expectedHeight);
                }
            }
        }
        finally
        {
            window.Close();
            theme.DensityStyle = DensityStyle.Normal;
        }
    }

    [Test]
    public async Task RowGroupHeader_ItemsSortedAfterTheFirstLayout_KeepsTheRowsWithoutAnIndent()
    {
        // Arrange
        var view = DataGridFixtures.GroupByGroup(DataGridFixtures.CreateItems());
        var dataGrid = DataGridFixtures.CreateDataGrid(view);
        var window = DataGridFixtures.Show(dataGrid);
        var borderWidth = dataGrid.BorderThickness.Left;
        var firstLayoutOffset = FirstColumnOffset(dataGrid);

        // Act
        var header = dataGrid.GetVisualDescendants().OfType<DataGridColumnHeader>().First(columnHeader => Equals(columnHeader.Content, "Name"));
        var center = header.TranslatePoint(new Point(header.Bounds.Width / 2, header.Bounds.Height / 2), window)!.Value;
        window.MouseDown(center, MouseButton.Left);
        window.MouseUp(center, MouseButton.Left);
        Dispatcher.UIThread.RunJobs();
        var sortCount = view.SortDescriptions.Count;

        // Assert
        var sortedOffset = FirstColumnOffset(dataGrid);
        window.Close();
        using (Assert.Multiple())
        {
            await Assert.That(sortCount).IsEqualTo(1);
            await Assert.That(firstLayoutOffset).IsEqualTo(borderWidth);
            await Assert.That(sortedOffset).IsEqualTo(borderWidth).Because("a sort groups the rows again with the same indent: the row group header of the theme declares no indent");
        }
    }

    [Test]
    [Arguments(NavigationMethod.Tab, true)]
    [Arguments(NavigationMethod.Pointer, false)]
    public async Task CurrentCell_GridFocused_ShowsTheFocusVisualOnlyForKeyboardFocus(NavigationMethod navigationMethod, bool expectedVisible)
    {
        // Arrange
        var dataGrid = DataGridFixtures.CreateDataGrid(DataGridFixtures.CreateItems());
        var window = DataGridFixtures.Show(dataGrid);

        dataGrid.SelectedIndex = 0;
        dataGrid.CurrentColumn = dataGrid.Columns[0];

        // Act
        dataGrid.Focus(navigationMethod);
        Dispatcher.UIThread.RunJobs();

        var currentCell = dataGrid.GetVisualDescendants().OfType<DataGridCell>().First(cell => cell.Classes.Contains(":current"));

        // Assert
        await Assert.That(DataGridFixtures.FindPart<Border>(currentCell, "FocusVisual").IsVisible).IsEqualTo(expectedVisible);

        window.Close();
    }

    [Test]
    public async Task ColumnHeader_LongerThanTheColumn_EndsInAnEllipsisBeforeTheSortIcon()
    {
        // Arrange
        const string longHeader = "Country or region of the office";
        var dataGrid = DataGridFixtures.CreateDataGrid(DataGridFixtures.CreateItems());
        dataGrid.Columns[1].Header = longHeader;
        dataGrid.Columns[1].Width = new DataGridLength(120);

        // Act
        var window = DataGridFixtures.Show(dataGrid);

        // Assert
        try
        {
            var header = dataGrid.GetVisualDescendants().OfType<DataGridColumnHeader>().Single(columnHeader => Equals(columnHeader.Content, longHeader));
            var label = header.GetVisualDescendants().OfType<TextBlock>().Single(text => text.Text == longHeader);
            var sortIcon = header.GetVisualDescendants().OfType<Control>().Single(control => control.Name == "SortIcon");
            var labelEnd = label.TranslatePoint(new Point(label.Bounds.Width, 0), header)!.Value.X;
            var contentGrid = sortIcon.FindAncestorOfType<Grid>()!;
            var sortColumnStart = contentGrid.TranslatePoint(new Point(contentGrid.ColumnDefinitions[0].ActualWidth, 0), header)!.Value.X;
            using (Assert.Multiple())
            {
                await Assert.That(label.TextLayout.TextLines.Count).IsEqualTo(1);
                await Assert.That(label.TextLayout.TextLines[0].HasCollapsed).IsTrue().Because("the header ends in an ellipsis");
                await Assert.That(label.TextLayout.Width).IsLessThanOrEqualTo(label.Bounds.Width);
                await Assert.That(labelEnd).IsLessThanOrEqualTo(sortColumnStart).Because("the label of the header ends before the column of the sort icon");
            }
        }
        finally
        {
            window.Close();
        }
    }

    [Test]
    [Arguments(VerticalAlignment.Top)]
    [Arguments(VerticalAlignment.Center)]
    [Arguments(VerticalAlignment.Bottom)]
    public async Task ColumnHeader_VerticalContentAlignment_PutsTheSortIconBesideTheTextInThisPlace(VerticalAlignment alignment)
    {
        // Arrange
        var firstLine = new TextBlock { Text = "Name" };
        var middleLine = new TextBlock { Text = "3 offices" };
        var lastLine = new TextBlock { Text = "2 countries" };
        var dataGrid = DataGridFixtures.CreateDataGrid(DataGridFixtures.CreateItems());
        dataGrid.Columns[0].Header = new StackPanel { Children = { firstLine, middleLine, lastLine } };
        dataGrid.Columns[0].SortDirection = ListSortDirection.Ascending;
        dataGrid.Styles.Add(new Style(selector => selector.OfType<DataGridColumnHeader>())
        {
            Setters = { new Setter(ContentControl.VerticalContentAlignmentProperty, alignment) }
        });

        // Act
        var window = DataGridFixtures.Show(dataGrid);

        // Assert
        try
        {
            var header = dataGrid.GetVisualDescendants().OfType<DataGridColumnHeader>().Single(columnHeader => ReferenceEquals(columnHeader.Content, dataGrid.Columns[0].Header));
            var sortIcon = header.GetVisualDescendants().OfType<Control>().Single(control => control.Name == "SortIcon");
            var line = alignment switch
            {
                VerticalAlignment.Top => firstLine,
                VerticalAlignment.Bottom => lastLine,
                _ => middleLine
            };

            await Assert.That(FindCenter(sortIcon, header)).IsEqualTo(FindCenter(line, header)).Within(1);
        }
        finally
        {
            window.Close();
        }

        static double FindCenter(Control control, Visual header)
        {
            return control.TranslatePoint(new Point(0, control.Bounds.Height / 2), header)!.Value.Y;
        }
    }

    [Test]
    [Arguments(VerticalAlignment.Top, 1)]
    [Arguments(VerticalAlignment.Top, 2)]
    [Arguments(VerticalAlignment.Center, 1)]
    [Arguments(VerticalAlignment.Center, 2)]
    [Arguments(VerticalAlignment.Bottom, 1)]
    [Arguments(VerticalAlignment.Bottom, 2)]
    public async Task ColumnHeader_ColumnBecomesSorted_MovesNoTextAndHasTheSameHeight(VerticalAlignment alignment, int lineCount)
    {
        // Arrange
        // A text line of this size is lower than the sort icon in every font.
        const double fontSize = 11;
        var dataGrid = DataGridFixtures.CreateDataGrid(DataGridFixtures.CreateItems());
        dataGrid.Styles.Add(new Style(selector => selector.OfType<DataGridColumnHeader>())
        {
            Setters =
            {
                new Setter(TemplatedControl.FontSizeProperty, fontSize),
                new Setter(TemplatedControl.PaddingProperty, new Thickness(12)),
                new Setter(ContentControl.VerticalContentAlignmentProperty, alignment)
            }
        });
        if (lineCount > 1)
        {
            dataGrid.Columns[0].HeaderTemplate = new FuncDataTemplate<string>((name, _) => new StackPanel
            {
                Children = { new TextBlock { Text = name }, new TextBlock { Text = "2 offices" } }
            });
        }

        var window = DataGridFixtures.Show(dataGrid);
        var header = dataGrid.GetVisualDescendants().OfType<DataGridColumnHeader>().Single(columnHeader => Equals(columnHeader.Content, "Name"));
        var sortIcon = DataGridFixtures.FindPart<Control>(header, "SortIcon");
        var lines = header.GetVisualDescendants().OfType<TextBlock>().Where(text => !sortIcon.IsVisualAncestorOf(text)).ToList();
        var height = header.Bounds.Height;
        var offsets = FindOffsets();

        // Act
        dataGrid.Columns[0].SortDirection = ListSortDirection.Ascending;
        Dispatcher.UIThread.RunJobs();

        // Assert
        try
        {
            using (Assert.Multiple())
            {
                await Assert.That(sortIcon.IsEffectivelyVisible).IsTrue();
                await Assert.That(lines).Count().IsEqualTo(lineCount);
                await Assert.That(FindOffsets()).IsEquivalentTo(offsets, CollectionOrdering.Matching);
                await Assert.That(header.Bounds.Height).IsEqualTo(height);
            }
        }
        finally
        {
            window.Close();
        }

        List<double> FindOffsets()
        {
            return lines.Select(line => line.TranslatePoint(default, header)!.Value.Y).ToList();
        }
    }

    [Test]
    public async Task DataGrid_BoundToTypedItems_ShowsNoPlaceholderRow()
    {
        // Arrange
        var dataGrid = DataGridFixtures.CreateDataGrid(DataGridFixtures.CreateItems());

        // Act
        var window = DataGridFixtures.Show(dataGrid);

        // Assert
        await Assert.That(dataGrid.GetVisualDescendants().OfType<DataGridRow>().Any(row => row.IsPlaceholder)).IsFalse()
            .Because("the typed bindings of the columns can't read the placeholder item");

        window.Close();
    }

    [Test]
    [Arguments(DensityStyle.Normal, 32d)]
    [Arguments(DensityStyle.Compact, 24d)]
    public async Task CheckBoxColumn_Row_DrawsTheCheckBoxOfTheThemeAtTheRowHeight(DensityStyle density, double expectedHeight)
    {
        // Arrange
        var theme = ThemeLookup.FindTheme(Application.Current!);
        var dataGrid = DataGridFixtures.CreateDataGrid(DataGridFixtures.CreateItems());
        dataGrid.Columns.Add(new DataGridCheckBoxColumn { Header = "Active", Binding = CompiledBinding.Create((DataGridItem item) => item.IsActive) });
        var stockCheckBox = new CheckBox();

        theme.DensityStyle = density;

        // Act
        var window = DataGridFixtures.Show(new StackPanel { Children = { stockCheckBox, dataGrid } });

        // Assert
        try
        {
            using (Assert.Multiple())
            {
                await Assert.That(DataGridFixtures.Find<CheckBox>(dataGrid).CornerRadius).IsEqualTo(stockCheckBox.CornerRadius);
                await Assert.That(DataGridFixtures.Find<DataGridRow>(dataGrid).Bounds.Height).IsEqualTo(expectedHeight);
            }
        }
        finally
        {
            window.Close();
            theme.DensityStyle = DensityStyle.Normal;
        }
    }

    [Test]
    public async Task GridLines_GridReturnsToTheWindow_DrawsTheLineUnderEachRow()
    {
        // Arrange
        var dataGrid = DataGridFixtures.CreateDataGrid(DataGridFixtures.CreateItems());
        var window = DataGridFixtures.Show(dataGrid);

        // Act
        window.Content = null;
        Dispatcher.UIThread.RunJobs();
        window.Content = dataGrid;
        Dispatcher.UIThread.RunJobs();

        // Assert
        var rows = dataGrid.GetVisualDescendants().OfType<DataGridRow>().Where(row => row.IsVisible).ToList();
        var fills = rows
            .Select(row => row.GetVisualDescendants().OfType<Rectangle>().Single(line => line is { Name: "BottomGridLine" or "PART_BottomGridLine", Opacity: > 0 }).Fill)
            .ToList();
        var expectedFill = dataGrid.HorizontalGridLinesBrush;
        window.Close();
        using (Assert.Multiple())
        {
            await Assert.That(expectedFill).IsNotNull();
            await Assert.That(fills).Count().IsEqualTo(2);
            await Assert.That(fills.All(fill => ReferenceEquals(fill, expectedFill))).IsTrue();
        }
    }

    [Test]
    [Arguments("Light")]
    [Arguments("Dark")]
    public async Task BeginEdit_TextCell_DrawsTheBorderOfAFocusedTextBox(string variantName)
    {
        // Arrange
        var variant = variantName == "Dark" ? ThemeVariant.Dark : ThemeVariant.Light;
        var dataGrid = DataGridFixtures.CreateDataGrid(DataGridFixtures.CreateItems());
        var window = DataGridFixtures.Show(dataGrid, variant);
        var expectedColor = ((ISolidColorBrush)window.FindResource(variant, "ControlStrongStrokeColorDefaultBrush")!).Color;
        dataGrid.SelectedIndex = 0;
        dataGrid.CurrentColumn = dataGrid.Columns[0];
        dataGrid.Focus();

        // Act
        var isEditing = dataGrid.BeginEdit();
        Dispatcher.UIThread.RunJobs();

        // Assert
        try
        {
            var textBox = DataGridFixtures.Find<TextBox>(dataGrid);
            var border = DataGridFixtures.FindPart<Border>(textBox, "PART_BorderElement");

            using (Assert.Multiple())
            {
                await Assert.That(isEditing).IsTrue();
                await Assert.That(textBox.IsFocused).IsTrue();
                await Assert.That(border.BorderThickness).IsEqualTo(new Thickness(1));
                await Assert.That((border.BorderBrush as ISolidColorBrush)?.Color).IsEqualTo(expectedColor);
            }
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>
    ///     Reads the horizontal offset of the header of the first column from the left edge of the grid.
    /// </summary>
    /// <remarks>The offset includes the indent of the row groups.</remarks>
    private static double FirstColumnOffset(global::Avalonia.Controls.DataGrid dataGrid)
    {
        var header = dataGrid.GetVisualDescendants().OfType<DataGridColumnHeader>().First(columnHeader => Equals(columnHeader.Content, "Name"));

        return header.TranslatePoint(new Point(x: 0, y: 0), dataGrid)!.Value.X;
    }
}
