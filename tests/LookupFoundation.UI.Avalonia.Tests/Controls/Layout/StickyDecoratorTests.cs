using Avalonia;
using Avalonia.Controls;
using Avalonia.Threading;
using LookupFoundation.UI.Avalonia.Controls;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Controls;

[TestExecutor<HeadlessTestExecutor>]
internal sealed class StickyDecoratorTests
{
    private const double SectionHeight = 300;
    private const double HeadingHeight = 20;
    private const double Padding = 8;

    [Test]
    [Arguments(0, Padding)]
    [Arguments(1, Padding)]
    [Arguments(SectionHeight - HeadingHeight - Padding * 2, Padding)]
    [Arguments(SectionHeight - HeadingHeight - Padding * 2 + 1, Padding - 1)]
    [Arguments(SectionHeight - Padding, -HeadingHeight)]
    public async Task Child_ScrolledSection_IsAtTheTopOfTheVisibleAreaUntilTheEndOfTheSection(double offset, double expectedTop)
    {
        // Arrange
        var heading = new Border { Height = HeadingHeight };
        var (scrollViewer, _) = CreateSections(heading);
        using var window = ControlWindow.Show(scrollViewer);

        // Act
        Scroll(scrollViewer, offset);

        // Assert
        await Assert.That(GetTop(heading, scrollViewer)).IsEqualTo(expectedTop);
    }

    [Test]
    public async Task Child_NextSection_IsAtItsPlaceUntilTheSectionScrolls()
    {
        // Arrange
        var heading = new Border { Height = HeadingHeight };
        var (scrollViewer, _) = CreateSections(new Border { Height = HeadingHeight }, heading);
        using var window = ControlWindow.Show(scrollViewer);

        // Act
        Scroll(scrollViewer, SectionHeight - 50);
        var topBelow = GetTop(heading, scrollViewer);
        Scroll(scrollViewer, SectionHeight + 50);
        var topInside = GetTop(heading, scrollViewer);

        // Assert
        await Assert.That(topBelow).IsEqualTo(50 + Padding);
        await Assert.That(topInside).IsEqualTo(Padding);
    }

    [Test]
    public async Task Child_SectionGrowsAtItsEnd_ReturnsToTheTopOfTheVisibleArea()
    {
        // Arrange
        var heading = new Border { Height = HeadingHeight };
        var (scrollViewer, sections) = CreateSections(heading);
        using var window = ControlWindow.Show(scrollViewer);
        Scroll(scrollViewer, SectionHeight - HeadingHeight);
        var topAtTheEnd = GetTop(heading, scrollViewer);

        // Act
        sections[0].Height = SectionHeight * 2;
        Dispatcher.UIThread.RunJobs();

        // Assert
        await Assert.That(topAtTheEnd).IsLessThan(Padding);
        await Assert.That(GetTop(heading, scrollViewer)).IsEqualTo(Padding);
    }

    [Test]
    public async Task Child_DefaultAlignment_HasItsDesiredHeight()
    {
        // Arrange
        var heading = new Border { Child = new Border { Height = HeadingHeight } };
        var (scrollViewer, _) = CreateSections(heading);

        // Act
        using var window = ControlWindow.Show(scrollViewer);

        // Assert
        await Assert.That(heading.Bounds.Height).IsEqualTo(HeadingHeight);
    }

    [Test]
    public async Task Child_AnotherChild_MovesAndThePreviousOneHasNoTransform()
    {
        // Arrange
        var previousHeading = new Border { Height = HeadingHeight };
        var heading = new Border { Height = HeadingHeight };
        var (scrollViewer, sections) = CreateSections(previousHeading);
        using var window = ControlWindow.Show(scrollViewer);
        Scroll(scrollViewer, offset: 100);

        // Act
        sections[0].Child = heading;
        Dispatcher.UIThread.RunJobs();

        // Assert
        await Assert.That(previousHeading.RenderTransform).IsNull();
        await Assert.That(GetTop(heading, scrollViewer)).IsEqualTo(Padding);
    }

    private static (ScrollViewer ScrollViewer, StickyDecorator[] Sections) CreateSections(params Control[] headings)
    {
        var sections = headings.Select(static heading => new StickyDecorator { Height = SectionHeight, Padding = new Thickness(Padding), Child = heading }).ToArray();
        var panel = new StackPanel();
        panel.Children.AddRange(sections);
        panel.Children.Add(new Border { Height = SectionHeight * 2 });

        return (new ScrollViewer { Width = 200, Height = 100, Content = panel }, sections);
    }

    private static void Scroll(ScrollViewer scrollViewer, double offset)
    {
        scrollViewer.Offset = new Vector(x: 0, offset);
        Dispatcher.UIThread.RunJobs();
    }

    private static double GetTop(Control heading, ScrollViewer scrollViewer)
    {
        return heading.TranslatePoint(new Point(x: 0, y: 0), scrollViewer)!.Value.Y;
    }
}
