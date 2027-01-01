using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Markup.Xaml.Styling;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
using LookupFoundation.UI.Avalonia.Tests.Theme;
using LookupFoundation.UI.Avalonia.Theme;
using TreeDataGrid.Abstractions;
using TreeDataGrid.Abstractions.Models;
using TreeDataGrid.Controls.A.Primitives;
using GridLength = TreeDataGrid.Abstractions.GridLength;

namespace LookupFoundation.UI.Avalonia.Tests.TreeDataGrid;

using TreeDataGrid = global::TreeDataGrid.Controls.A.TreeDataGrid;

/// <summary>
///     Represents a window that includes the tree data grid theme and shows a tree data grid with a name and a check box column.
/// </summary>
internal sealed class TreeDataGridWindow : IDisposable
{
    /// <summary>
    ///     The styles entry point of the tree data grid theme package.
    /// </summary>
    public static readonly Uri StylesSource = new("avares://LookupFoundation.UI.Avalonia.TreeDataGrid/Styles/Styles.axaml");

    private readonly ControlWindow _window;

    private TreeDataGridWindow(ControlWindow window, TreeDataGrid grid, HierarchicalTreeDataGridSource<TreeItem> source)
    {
        _window = window;
        Grid = grid;
        Source = source;
    }

    /// <summary>
    ///     Gets the window that shows the tree data grid.
    /// </summary>
    public ControlWindow Window => _window;

    /// <summary>
    ///     Gets the tree data grid.
    /// </summary>
    public TreeDataGrid Grid { get; }

    /// <summary>
    ///     Gets the source of the rows and the columns.
    /// </summary>
    public HierarchicalTreeDataGridSource<TreeItem> Source { get; }

    /// <summary>
    ///     Gets the header of the first column.
    /// </summary>
    public TreeDataGridColumnHeader Header => Grid.GetVisualDescendants().OfType<TreeDataGridColumnHeader>().Single(header => header.ColumnIndex == 0);

    public void Dispose()
    {
        _window.Dispose();
    }

    /// <summary>
    ///     Shows a tree data grid with the specified items.
    /// </summary>
    /// <param name="items">The items of the first level.</param>
    /// <param name="density">The density of the application.</param>
    /// <param name="variant">The theme variant of the window, or <see langword="null" /> for the variant of the application.</param>
    /// <param name="isExpanded">A value indicating whether each row is expanded before the window opens.</param>
    /// <returns>The shown window.</returns>
    public static TreeDataGridWindow Show(IEnumerable<TreeItem> items, DensityStyle density = DensityStyle.Normal, ThemeVariant? variant = null, bool isExpanded = false)
    {
        ThemeLookup.FindTheme(Application.Current!).DensityStyle = density;

        var source = new HierarchicalTreeDataGridSource<TreeItem>(items)
        {
            Columns =
            {
                new HierarchicalExpanderColumn<TreeItem>(new TextColumn<TreeItem, string>("Name", item => item.Name, (item, name) => item.Name = name!, GridLength.Auto), item => item.Children),
                new CheckBoxColumn<TreeItem>("Active", item => item.IsActive, (item, isActive) => item.IsActive = isActive, new GridLength(100))
            }
        };

        if (isExpanded)
        {
            source.ExpandAll();
        }

        var grid = new TreeDataGrid
        {
            Width = 400,
            Height = 300,
            Model = source,
            Styles =
            {
                new StyleInclude(StylesSource)
                {
                    Source = StylesSource
                }
            }
        };

        var window = ControlWindow.Show(grid);
        window.Window.RequestedThemeVariant = variant;
        Dispatcher.UIThread.RunJobs();

        return new TreeDataGridWindow(window, grid, source);
    }

    /// <summary>
    ///     Finds the row at the specified index.
    /// </summary>
    /// <param name="index">The index among the shown rows.</param>
    /// <returns>The row.</returns>
    /// <exception cref="InvalidOperationException">The grid doesn't show the row.</exception>
    public TreeDataGridRow FindRow(int index)
    {
        return Grid.TryGetRow(index) ?? throw new InvalidOperationException($"The tree data grid shows no row {index}.");
    }

    /// <summary>
    ///     Finds the visible sticky rows from the root down.
    /// </summary>
    /// <returns>The sticky rows, or an empty list if no parent is at the top of the tree.</returns>
    public IReadOnlyList<TreeDataGridRow> FindStickyRows()
    {
        return
        [
            .. Grid.GetVisualDescendants().OfType<TreeDataGridRow>()
                .Where(row => row.IsVisible && !ReferenceEquals(row.GetVisualParent(), Grid.RowsPresenter))
                .OrderBy(row => row.RowIndex)
        ];
    }

    /// <summary>
    ///     Finds the text of the first column in the row at the specified index.
    /// </summary>
    /// <param name="index">The index among the shown rows.</param>
    /// <returns>The text block of the cell.</returns>
    public TextBlock FindText(int index)
    {
        return FindRow(index).GetVisualDescendants().OfType<TextBlock>().First();
    }

    /// <summary>
    ///     Finds the chevron of the row at the specified index.
    /// </summary>
    /// <param name="index">The index among the shown rows.</param>
    /// <returns>The button that expands and collapses the row.</returns>
    public ToggleButton FindChevron(int index)
    {
        return FindRow(index).GetVisualDescendants().OfType<TreeDataGridExpanderCell>().Single().GetVisualDescendants().OfType<ToggleButton>().First();
    }

    /// <summary>
    ///     Scrolls the rows to the specified offset.
    /// </summary>
    /// <param name="offset">The distance from the top of the first row to the top of the viewport.</param>
    public void Scroll(double offset)
    {
        Grid.Scroll!.Offset = new Vector(x: 0, offset);
        Dispatcher.UIThread.RunJobs();
    }

    /// <summary>
    ///     Clicks the center of the specified control with the left mouse button.
    /// </summary>
    /// <param name="target">A control of the window.</param>
    public void Click(Visual target)
    {
        _window.Click(target);
    }

    /// <summary>
    ///     Double-clicks the center of the specified control with the left mouse button.
    /// </summary>
    /// <param name="target">A control of the window.</param>
    public void DoubleClick(Visual target)
    {
        var center = target.TranslatePoint(new Point(target.Bounds.Width / 2, target.Bounds.Height / 2), _window.Window)!.Value;
        _window.Click(center);
        _window.Click(center);
    }

    /// <summary>
    ///     Clicks the center of the specified control with the right mouse button.
    /// </summary>
    /// <param name="target">A control of the window.</param>
    public void RightClick(Visual target)
    {
        var center = target.TranslatePoint(new Point(target.Bounds.Width / 2, target.Bounds.Height / 2), _window.Window)!.Value;
        _window.Window.MouseMove(center);
        _window.Window.MouseDown(center, MouseButton.Right);
        Dispatcher.UIThread.RunJobs();
        _window.Window.MouseUp(center, MouseButton.Right);
        Dispatcher.UIThread.RunJobs();
    }

    /// <summary>
    ///     Moves the pointer to the center of the specified control.
    /// </summary>
    /// <param name="target">A control of the window.</param>
    public void Hover(Visual target)
    {
        _window.Window.MouseMove(target.TranslatePoint(new Point(target.Bounds.Width / 2, target.Bounds.Height / 2), _window.Window)!.Value);
        Dispatcher.UIThread.RunJobs();
    }

    /// <summary>
    ///     Presses and releases the specified key.
    /// </summary>
    /// <param name="key">The key to press.</param>
    public void Press(Key key)
    {
        _window.Press(key);
    }

    /// <summary>
    ///     Finds the control that has the keyboard focus.
    /// </summary>
    /// <returns>The focused control, or <see langword="null" /> if no control has the focus.</returns>
    public Control? FindFocusedControl()
    {
        return _window.Window.FocusManager.GetFocusedElement() as Control;
    }

    /// <summary>
    ///     Finds the vertical position of a row in the viewport.
    /// </summary>
    /// <param name="row">The row.</param>
    /// <returns>The distance from the top of the viewport, negative if the row starts above it.</returns>
    public double FindTop(TreeDataGridRow row)
    {
        return row.TranslatePoint(default, row.FindAncestorOfType<ScrollContentPresenter>()!)!.Value.Y;
    }

    /// <summary>
    ///     Finds the horizontal position of a control in the window.
    /// </summary>
    /// <param name="control">A control of the window.</param>
    /// <returns>The distance from the left edge of the window.</returns>
    public double FindLeft(Visual control)
    {
        return control.TranslatePoint(default, _window.Window)!.Value.X;
    }
}
