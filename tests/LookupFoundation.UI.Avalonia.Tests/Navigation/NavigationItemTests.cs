using LookupFoundation.UI.Avalonia.Navigation;

namespace LookupFoundation.UI.Avalonia.Tests.Navigation;

internal sealed class NavigationItemTests
{
    [Test]
    public async Task Children_NestedEntries_SetsTheParentOfEachEntry()
    {
        // Arrange
        var button = new NavigationItem { Header = "Button" };
        var toggleButton = new NavigationItem { Header = "ToggleButton" };

        // Act
        var category = new NavigationItem { Header = "Basic input", Children = [button, toggleButton] };
        var root = new NavigationItem { Header = "Controls", Children = [category] };

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(button.Parent).IsSameReferenceAs(category);
            await Assert.That(toggleButton.Parent).IsSameReferenceAs(category);
            await Assert.That(category.Parent).IsSameReferenceAs(root);
            await Assert.That(root.Parent).IsNull();
            await Assert.That(button.Depth).IsEqualTo(2);
        }
    }
}
