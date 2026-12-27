using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Collections;
using ProCharts.Avalonia;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.Collections;

/// <summary>
///     Represents the page with the examples of the chart.
/// </summary>
public sealed partial class ProChartViewPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="ProChartViewPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public ProChartViewPage()
    {
        InitializeComponent();
        WeekdayChart.ItemClicked += OnWeekdayClicked;
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="ProChartViewPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public ProChartViewPage(ProChartViewViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }

    private void OnWeekdayClicked(object? sender, ChartItemClickedEventArgs eventArgs)
    {
        (DataContext as ProChartViewViewModel)?.ReportClick(eventArgs.Hit);
    }
}
