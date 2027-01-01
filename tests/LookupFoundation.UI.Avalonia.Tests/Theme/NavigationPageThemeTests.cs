using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;
using LookupFoundation.UI.Avalonia.Navigation;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Theme;

[TestExecutor<HeadlessTestExecutor>]
internal sealed class NavigationPageThemeTests
{
    [Test]
    public async Task PageTransition_Default_IsADrillIn()
    {
        // Arrange
        var navigationPage = new NavigationPage();

        // Act
        using var window = ControlWindow.Show(navigationPage);

        // Assert
        await Assert.That(navigationPage.PageTransition).IsTypeOf<DrillInTransition>().Because("a pushed page drills in and drills out on a return");
    }
}
