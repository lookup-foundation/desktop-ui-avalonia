using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Templates;
using Avalonia.Layout;
using Avalonia.Threading;
using LookupFoundation.UI.Avalonia.Controls;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Controls;

[TestExecutor<HeadlessTestExecutor>]
internal sealed class CardTests
{
    [Test]
    public async Task Footer_SetAndCleared_ShowsTheFooterOnlyWhileItHasContent()
    {
        // Arrange
        var card = new Card { Width = 260, Content = "Content" };
        using var window = ControlWindow.Show(card);
        var footerBorder = card.GetTemplateDescendants().OfType<Border>().Single(part => part.Name == "FooterBorder");
        var isVisibleWithoutFooter = footerBorder.IsVisible;

        // Act
        card.Footer = "Footer";
        Dispatcher.UIThread.RunJobs();
        var isVisibleWithFooter = footerBorder.IsVisible;
        var hasFooter = card.HasFooter;
        card.Footer = null;
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(isVisibleWithoutFooter).IsFalse();
            await Assert.That(isVisibleWithFooter).IsTrue();
            await Assert.That(hasFooter).IsTrue();
            await Assert.That(footerBorder.IsVisible).IsFalse();
            await Assert.That(card.HasFooter).IsFalse();
        }
    }

    [Test]
    public async Task FooterTemplate_Set_RendersTheFooterWithTheTemplate()
    {
        // Arrange
        var card = new Card
        {
            Width = 260,
            Content = "Content",
            Footer = "Footer",
            FooterTemplate = new FuncDataTemplate<string>((footer, _) => new TextBlock { Text = $"{footer} from the template" })
        };

        // Act
        using var window = ControlWindow.Show(card);

        // Assert
        var presenter = card.GetTemplateDescendants().OfType<ContentPresenter>().Single(part => part.Name == "FooterContentPresenter");
        await Assert.That((presenter.Child as TextBlock)?.Text).IsEqualTo("Footer from the template");
    }

    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task Height_200_DrawsTheSurfaceOverTheWholeHeight(bool hasFooter)
    {
        // Arrange
        var card = new Card
        {
            Width = 400,
            Height = 200,
            Content = "Content",
            Footer = hasFooter ? "Footer" : null
        };

        // Act
        using var window = ControlWindow.Show(card);

        // Assert
        var contentBorder = FindBorder(card, "ContentBorder");
        var footerBorder = FindBorder(card, "FooterBorder");
        var footerHeight = footerBorder.IsVisible ? footerBorder.Bounds.Height : 0;
        using (Assert.Multiple())
        {
            await Assert.That(contentBorder.Bounds.Top).IsEqualTo(0);
            await Assert.That(contentBorder.Bounds.Height + footerHeight).IsEqualTo(200);
            await Assert.That(contentBorder.Bounds.Width).IsEqualTo(400);
        }
    }

    [Test]
    public async Task HorizontalAlignment_LeftWithAFooterWiderThanTheContent_DrawsTheContentAtTheWidthOfTheFooter()
    {
        // Arrange
        var card = new Card
        {
            HorizontalAlignment = HorizontalAlignment.Left,
            Content = "Content",
            Footer = new Border { Width = 300, Height = 20 }
        };

        // Act
        using var window = ControlWindow.Show(card);

        // Assert
        var contentBorder = FindBorder(card, "ContentBorder");
        var footerBorder = FindBorder(card, "FooterBorder");
        using (Assert.Multiple())
        {
            await Assert.That(contentBorder.Bounds.Left).IsEqualTo(footerBorder.Bounds.Left);
            await Assert.That(contentBorder.Bounds.Width).IsEqualTo(footerBorder.Bounds.Width);
        }
    }

    private static Border FindBorder(Card card, string name)
    {
        return card.GetTemplateDescendants().OfType<Border>().Single(part => part.Name == name);
    }
}
