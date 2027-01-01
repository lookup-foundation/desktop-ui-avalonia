using Avalonia;
using LookupFoundation.UI.Avalonia.Inspection;

namespace LookupFoundation.UI.Avalonia.Tests.Inspection;

internal sealed class LineExtensionsTests
{
    [Test]
    public async Task Dash_CornerInsideDash_ContainsCorner()
    {
        // Arrange
        Point[] line = [new(0, 0), new(6, 0), new(6, 6)];

        // Act
        var dash = line.Dash().Single();

        // Assert
        await Assert.That(dash).IsEquivalentTo(line);
    }
}
