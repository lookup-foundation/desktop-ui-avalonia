using Avalonia;
using LookupFoundation.UI.Avalonia.Inspection;

namespace LookupFoundation.UI.Avalonia.Tests.Inspection;

internal sealed class LineExtensionsTests
{
    [Test]
    [Arguments(42, new[] { "0-12", "15-27", "30-42" })]
    [Arguments(27, new[] { "0-12", "15-27" })]
    [Arguments(12, new[] { "0-12" })]
    [Arguments(5, new[] { "0-5" })]
    public async Task Dash_Line_BeginsAndFinishesWithDash(double length, string[] expectedDashes)
    {
        // Arrange
        Point[] line = [new(0, 0), new(length, 0)];

        // Act
        var dashes = line.Dash().Select(static dash => $"{dash[0].X:0.##}-{dash[^1].X:0.##}").ToArray();

        // Assert
        await Assert.That(dashes).IsEquivalentTo(expectedDashes);
    }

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
