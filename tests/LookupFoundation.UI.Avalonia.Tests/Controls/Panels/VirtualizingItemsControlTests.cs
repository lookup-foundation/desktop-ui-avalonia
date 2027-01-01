using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.VisualTree;
using LookupFoundation.UI.Avalonia.Controls;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Controls;

[TestExecutor<HeadlessTestExecutor>]
internal sealed class VirtualizingItemsControlTests
{
    [Test]
    public async Task ItemsPanel_Default_WrapsTheItemsIntoRowsThatScrollVertically()
    {
        // Arrange
        var itemsControl = new VirtualizingItemsControl
        {
            Width = 200,
            Height = 200,
            ItemsSource = Enumerable.Range(start: 0, count: 40).ToArray(),
            ItemTemplate = new FuncDataTemplate<int>((_, _) => new Border { Width = 50, Height = 50 })
        };

        // Act
        using var window = ControlWindow.Show(itemsControl);

        // Assert
        var scrollViewer = itemsControl.GetVisualDescendants().OfType<ScrollViewer>().First();
        using (Assert.Multiple())
        {
            await Assert.That(itemsControl.ContainerFromIndex(4)!.Bounds.Position).IsEqualTo(new Point(x: 0, y: 50)).Because("four items fill a row of 200 pixels");
            await Assert.That(scrollViewer.Extent).IsEqualTo(new Size(width: 200, height: 500)).Because("40 items fill ten rows");
        }
    }
}
