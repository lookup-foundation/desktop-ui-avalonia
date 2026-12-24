using System.Collections;
using Avalonia.Collections;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Markup.Xaml.Styling;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace LookupFoundation.UI.Avalonia.Tests.Tabular;

// The namespace LookupFoundation.UI.Avalonia.DataGrid hides the control type of the same name.
using DataGrid = global::Avalonia.Controls.DataGrid;

/// <summary>
///     Provides methods that create a table view and a data grid with the same items in a window that includes the data grid theme.
/// </summary>
internal static class TabularFixtures
{
    /// <summary>
    ///     The styles entry point of the data grid theme package.
    /// </summary>
    public static readonly Uri DataGridStylesSource = new("avares://LookupFoundation.UI.Avalonia.DataGrid/Styles/Styles.axaml");

    /// <summary>
    ///     Opens a window that includes the data grid theme in its own styles and lays out the content.
    /// </summary>
    /// <param name="content">The controls of the window.</param>
    /// <param name="variant">The theme variant of the window, or <see langword="null" /> for the variant of the application.</param>
    /// <returns>The shown window.</returns>
    /// <remarks>The window includes the theme as an application does.</remarks>
    public static Window Show(Control content, ThemeVariant? variant = null)
    {
        var window = new Window
        {
            Width = 800,
            Height = 600,
            RequestedThemeVariant = variant,
            Styles =
            {
                new StyleInclude(DataGridStylesSource)
                {
                    Source = DataGridStylesSource
                }
            },
            Content = content
        };

        window.Show();
        Dispatcher.UIThread.RunJobs();

        return window;
    }

    /// <summary>
    ///     Creates two items of two groups.
    /// </summary>
    /// <returns>The items.</returns>
    public static List<TabularItem> CreateItems()
    {
        return
        [
            new TabularItem { Name = "Ada", Group = "Engineering" },
            new TabularItem { Name = "Grace", Group = "Research" }
        ];
    }

    /// <summary>
    ///     Creates a table view with a name and a group column.
    /// </summary>
    /// <param name="items">The items of the rows.</param>
    /// <returns>The table view.</returns>
    public static TableView CreateTableView(IEnumerable<TabularItem> items)
    {
        return new TableView
        {
            ItemsSource = items,
            Columns =
            {
                new TableViewColumn { Header = "Name", Binding = CompiledBinding.Create((TabularItem item) => item.Name) },
                new TableViewColumn { Header = "Group", Binding = CompiledBinding.Create((TabularItem item) => item.Group) }
            }
        };
    }

    /// <summary>
    ///     Creates a data grid with a name and a group column.
    /// </summary>
    /// <param name="items">The items of the rows, or a collection view that groups them.</param>
    /// <returns>The data grid.</returns>
    public static DataGrid CreateDataGrid(IEnumerable items)
    {
        return new DataGrid
        {
            ItemsSource = items,
            Columns =
            {
                new DataGridTextColumn { Header = "Name", Binding = CompiledBinding.Create((TabularItem item) => item.Name) },
                new DataGridTextColumn { Header = "Group", Binding = CompiledBinding.Create((TabularItem item) => item.Group) }
            }
        };
    }

    /// <summary>
    ///     Creates a view of the items grouped by <see cref="TabularItem.Group" />.
    /// </summary>
    /// <param name="items">The items to group.</param>
    /// <returns>The grouped view.</returns>
    public static DataGridCollectionView GroupByGroup(IEnumerable<TabularItem> items)
    {
        var view = new DataGridCollectionView(items);
        view.GroupDescriptions.Add(new DataGridGeneratedGroupDescription<TabularItem, string>(nameof(TabularItem.Group), item => item.Group));

        return view;
    }

    /// <summary>
    ///     Finds the first descendant of a type in the visual tree of a control.
    /// </summary>
    /// <param name="control">The control to search.</param>
    /// <typeparam name="T">The type of the descendant.</typeparam>
    /// <returns>The descendant.</returns>
    /// <exception cref="InvalidOperationException">The control contains no descendant of the type.</exception>
    public static T Find<T>(Control control) where T : Control
    {
        return control.GetVisualDescendants().OfType<T>().FirstOrDefault()
               ?? throw new InvalidOperationException($"The {control.GetType().Name} contains no {typeof(T).Name}.");
    }

    /// <summary>
    ///     Finds the template part of a control by its name.
    /// </summary>
    /// <param name="control">A templated control.</param>
    /// <param name="name">The name of the part.</param>
    /// <typeparam name="T">The type of the part.</typeparam>
    /// <returns>The part.</returns>
    /// <exception cref="InvalidOperationException">The template has no part of the name and the type.</exception>
    public static T FindPart<T>(Control control, string name) where T : Control
    {
        return control.GetVisualDescendants().OfType<T>().FirstOrDefault(part => part.Name == name)
               ?? throw new InvalidOperationException($"The template of the {control.GetType().Name} has no {typeof(T).Name} named {name}.");
    }
}
