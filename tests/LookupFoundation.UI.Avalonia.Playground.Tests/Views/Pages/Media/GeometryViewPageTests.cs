using Avalonia.Controls;
using Avalonia.Threading;
using Avalonia.VisualTree;
using LookupFoundation.UI.Avalonia.Playground.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Media;
using LookupFoundation.UI.Avalonia.Playground.Views.Pages.Media;

namespace LookupFoundation.UI.Avalonia.Playground.Tests.Views.Pages.Media;

public sealed class GeometryViewPageTests
{
    [Test]
    public async Task SelectedKind_LargestSize_ShowsLargestSizeOfTheKind()
    {
        // Arrange
        var viewModel = new GeometryViewViewModel();
        var window = new Window { Content = new GeometryViewPage(viewModel) };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        var slider = window.GetVisualDescendants().OfType<OptionSlider>().First();
        viewModel.Size = viewModel.MaximumSize;

        foreach (var kind in viewModel.Kinds.Concat(viewModel.Kinds.Reverse()))
        {
            // Act
            viewModel.SelectedKind = kind;
            Dispatcher.UIThread.RunJobs();

            // Assert
            await Assert.That(viewModel.Size).IsEqualTo(kind.LargestSize);
            await Assert.That(slider.Value).IsEqualTo(kind.LargestSize).Because($"the slider shows the size of {kind.Name}");
        }

        window.Close();
    }
}
