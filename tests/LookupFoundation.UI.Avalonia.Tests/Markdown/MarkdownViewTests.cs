using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
using LookupFoundation.UI.Avalonia.Tests.Theme;
using ProMarkdown.Controls;
using TUnit.Assertions.Enums;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Markdown;

[TestExecutor<HeadlessTestExecutor>]
public sealed class MarkdownViewTests
{
    private const string EachElement = """
                                       # First level

                                       Text with **bold**, *italic*, ~~removed~~ words, and `code`.<br>Second line

                                       ![Large picture](LargePicture)

                                       ## Second level

                                       - Item
                                           - Nested item
                                       - [Link](https://example.com)

                                       ### Third level

                                       1. First
                                       2. Second

                                       #### Fourth level

                                       - [x] First
                                       - [x] Second
                                       - [ ] Third

                                       ##### Fifth level

                                       | Left | Right |
                                       |:-----|------:|
                                       | Text | 10    |

                                       ###### Sixth level

                                       > Quote

                                       > [!WARNING]
                                       > Text

                                       ```csharp
                                       var names = items.Select(item => item.Name);
                                       ```

                                       ![Small picture](SmallPicture)

                                       ---
                                       """;

    [Test]
    public async Task Markdown_EachElement_ShowsIt(CancellationToken cancellationToken)
    {
        // Act
        using var window = new MarkdownWindow(EachElement
            .Replace("(LargePicture)", $"({MarkdownWindow.CreatePictureAddress(width: 1600, height: 900)})", StringComparison.Ordinal)
            .Replace("(SmallPicture)", $"({MarkdownWindow.CreatePictureAddress(width: 96, height: 48)})", StringComparison.Ordinal));
        await MarkdownWindow.WaitAsync(() => !window.Text.IsRendering, cancellationToken);

        // Assert
        var texts = window.ReadTexts();
        using (Assert.Multiple())
        {
            await Assert.That(window.Find<TextBlock>().Where(static text => text.FontWeight == FontWeight.SemiBold && MarkdownWindow.ReadText(text).EndsWith("level", StringComparison.Ordinal)).Select(static text => text.FontSize)).IsEquivalentTo([20.0, 18, 16, 14, 13, 12], CollectionOrdering.Matching);
            await Assert.That(texts.Count(static text => text.TrimStart().StartsWith('•'))).IsEqualTo(3);
            await Assert.That(window.Find<CheckBox>().Select(static checkBox => checkBox.IsChecked)).IsEquivalentTo(new bool?[] { true, true, false }, CollectionOrdering.Matching);
            await Assert.That(texts).Contains("Warning").And.Contains("C#");
            await Assert.That(window.Find<Image>()).Count().IsEqualTo(2);
            await Assert.That(texts.Where(static text => text.Contains('<', StringComparison.Ordinal))).IsEmpty();
        }
    }

    [Test]
    [Arguments(null)]
    [Arguments("")]
    public async Task Markdown_NoText_ShowsEmptyView(string? markdown)
    {
        // Act
        using var window = new MarkdownWindow(markdown);

        // Assert
        await Assert.That(window.ReadTexts()).IsEmpty();
    }

    [Test]
    public async Task Markdown_Change_ShowsNewText()
    {
        // Arrange
        using var window = new MarkdownWindow("First");

        // Act
        window.View.Markdown = "Second";
        Dispatcher.UIThread.RunJobs();

        // Assert
        await Assert.That(window.ReadTexts()).IsEquivalentTo(["Second"]);
    }

    [Test]
    public async Task IsEnabled_False_DimsTextAndCheckBoxesEqually()
    {
        // Arrange
        using var window = new MarkdownWindow("- [x] Completed task\n- [ ] Open task");
        var parts = window.Find<Border>().Where(static border => border.Name is "NormalRectangle").ToArray();
        var enabledColors = parts.Select(static part => $"{part.Background} {part.BorderBrush}").ToArray();

        // Act
        window.View.IsEnabled = false;
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(window.View.Opacity).IsLessThan(1);
            await Assert.That(parts.Select(static part => $"{part.Background} {part.BorderBrush}")).IsEquivalentTo(enabledColors, CollectionOrdering.Matching);
        }
    }

    [Test]
    public async Task Theme_Change_RendersTextOnce()
    {
        // Arrange
        using var window = new MarkdownWindow("Text");
        var counter = window.CountRenders();

        // Act
        window.Window.RequestedThemeVariant = ThemeVariant.Dark;
        Dispatcher.UIThread.RunJobs();

        // Assert
        await Assert.That(counter.Count).IsEqualTo(1);
    }

    [Test]
    public async Task View_RemovedFromWindow_RendersNothingUntilReturn()
    {
        // Arrange
        using var window = new MarkdownWindow("Text");
        var counter = window.CountRenders();
        var content = window.Window.Content;

        // Act
        window.Window.Content = null;
        Dispatcher.UIThread.RunJobs();
        var removedCount = counter.Count;
        window.Window.Content = content;
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(removedCount).IsEqualTo(0);
            await Assert.That(counter.Count).IsEqualTo(1);
            await Assert.That(window.ReadTexts()).Contains("Text");
        }
    }

    [Test]
    [Arguments("First<br>Second")]
    [Arguments("First<br/>Second")]
    [Arguments("First</br>Second")]
    [Arguments("First\nSecond")]
    [Arguments("| First<br>Second |\n|---|")]
    public async Task Markdown_LineBreak_HasTwoLines(string markdown)
    {
        // Act
        using var window = new MarkdownWindow(markdown);

        // Assert
        var lines = window.Find<SelectableTextBlock>().Where(static line => line.Inlines is { Count: > 0 }).ToArray();
        await Assert.That(lines.Select(MarkdownWindow.ReadText)).IsEquivalentTo(["First", "Second"], CollectionOrdering.Matching);
        await Assert.That(window.GetBounds(lines[1]).Top).IsGreaterThan(window.GetBounds(lines[0]).Top);
    }

    [Test]
    [Arguments("<!-- Hidden -->\n\nText")]
    [Arguments("<!-- Hidden\n\nHidden -->\nText")]
    [Arguments("<!-- Hidden -->Text")]
    [Arguments("Text<!-- Hidden -->")]
    [Arguments("Text\n\n<!-- Hidden")]
    public async Task Markdown_Comment_IsHidden(string markdown)
    {
        // Act
        using var window = new MarkdownWindow(markdown);

        // Assert
        await Assert.That(window.ReadTexts()).IsEquivalentTo(["Text"]);
    }

    [Test]
    [Arguments("<kbd>Ctrl</kbd> + <kbd>&uarr;</kbd>")]
    [Arguments("<kbd><kbd>Ctrl</kbd> + <kbd>&uarr;</kbd></kbd>")]
    public async Task Markdown_Key_HasFontOfCode(string markdown)
    {
        // Act
        using var window = new MarkdownWindow(markdown);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(window.ReadTexts()).IsEquivalentTo(["Ctrl + ↑"]);
            await Assert.That(window.FindRuns("Ctrl").Single().Background).IsNotNull();
            await Assert.That(window.FindRuns("↑").Single().Background).IsNotNull();
        }
    }

    [Test]
    [Arguments("\"Text\" -- 1.0.0...1.1.0")]
    [Arguments("Text :) x^2 + y^2")]
    [Arguments("First\n\n---\n\n**Second**\n\n---")]
    public async Task Markdown_SyntaxThatGitHubLacks_IsUnchanged(string markdown)
    {
        // Act
        using var window = new MarkdownWindow(markdown);

        // Assert
        var expectedTexts = markdown.Replace("**", string.Empty, StringComparison.Ordinal).Split('\n').Where(static line => line is { Length: > 0 } and not "---");
        await Assert.That(window.ReadTexts().Where(static text => !text.StartsWith('─'))).IsEquivalentTo(expectedTexts, CollectionOrdering.Matching);
    }

    [Test]
    [Arguments("`code`", 13.0)]
    [Arguments("## `code`", 18.0)]
    [Arguments("- `code`", 13.0)]
    [Arguments("> `code`", 13.0)]
    [Arguments("| `code` |\n|---|", 13.0)]
    [Arguments("```\ncode\n```", 13.0)]
    public async Task Markdown_Code_HasFontOfThemeAndHeightOfText(string markdown, double textSize)
    {
        // Act
        using var window = new MarkdownWindow(markdown);

        // Assert
        var code = window.FindRuns("code").Single();
        using (Assert.Multiple())
        {
            await Assert.That(code.FontFamily.Name).IsEqualTo("CommitMono");
            await Assert.That(code.FontSize * 0.54).IsEqualTo(textSize * 0.5).Within(0.01).Because("the small letters have the height of the letters of Segoe UI");
        }
    }

    [Test]
    [Arguments("- {0}\n- {0}")]
    [Arguments("9. {0}\n10. {0}")]
    [Arguments("- [ ] {0}\n- [x] {0}")]
    [Arguments("- Parent\n  - {0}")]
    [Arguments("- First<br>{0}")]
    public async Task Markdown_LongListItem_StartsEachLineAtSamePlace(string format)
    {
        // Act
        using var window = new MarkdownWindow(string.Format(CultureInfo.InvariantCulture, format, string.Join(' ', Enumerable.Repeat("[text](https://example.com)", 100))));

        // Assert
        var text = window.Find<SelectableTextBlock>().Last(static text => text.TextLayout.TextLines.Count > 1);
        var bounds = window.GetBounds(text);
        using (Assert.Multiple())
        {
            await Assert.That(text.Padding.Left).IsGreaterThan(0).Because("the marker is in the padding of the text");
            await Assert.That(text.TextLayout.TextLines.Select(static line => line.Start).Distinct()).IsEquivalentTo([0.0]);
            await Assert.That(bounds.Right).IsLessThanOrEqualTo(window.GetBounds(window.Text).Right);

            window.Window.MouseMove(new Point(bounds.Left + text.Padding.Left + 4, bounds.Bottom - 4));
            await Assert.That($"{window.Text.Cursor}").IsEqualTo(nameof(StandardCursorType.Hand)).Because("the last line starts with a link");
        }
    }

    [Test]
    [Arguments("- Text<br>![Picture]({0})")]
    [Arguments("- Text<br/>\n  ![Picture]({0})")]
    [Arguments("- Text\n\n  ![Picture]({0})")]
    [Arguments("1. Parent\n   - Text<br>![Picture]({0})")]
    public async Task Markdown_PictureInListItem_IsBelowText(string format, CancellationToken cancellationToken)
    {
        // Act
        using var window = new MarkdownWindow(string.Format(CultureInfo.InvariantCulture, format, MarkdownWindow.CreatePictureAddress(width: 48, height: 48)));
        await MarkdownWindow.WaitAsync(() => window.Find<Image>().Any(static image => image.Source is not null), cancellationToken);

        // Assert
        var text = window.Find<SelectableTextBlock>().Single(static text => MarkdownWindow.ReadText(text).Trim() is "Text");
        var card = window.Find<Image>().Single().FindAncestorOfType<Border>()!;
        await Assert.That(window.GetBounds(card).Left).IsEqualTo(window.GetBounds(text).Left + text.Padding.Left).Within(1);
        await Assert.That(window.GetBounds(card).Right).IsLessThanOrEqualTo(window.GetBounds(window.Text).Right);
    }

    [Test]
    public async Task Markdown_Task_AlignsCheckBoxWithFirstLine()
    {
        // Act
        using var window = new MarkdownWindow("- [x] Text");

        // Assert
        var box = window.GetBounds(window.Find<Border>().Single(static border => border.Name is "NormalRectangle"));
        var text = window.Find<SelectableTextBlock>().Single(static text => MarkdownWindow.ReadText(text) is "Text");
        using (Assert.Multiple())
        {
            await Assert.That(box.Center.Y).IsEqualTo(window.GetBounds(text).Top + (text.TextLayout.TextLines[0].Height / 2)).Within(1);
            await Assert.That(window.GetBounds(text).Left + text.Padding.Left - box.Right).IsBetween(4, 8);
        }
    }

    [Test]
    public async Task Markdown_LineBreak_HasDistanceOfWrappedLine()
    {
        // Act
        using var window = new MarkdownWindow($"First<br>Second<br>{string.Join(' ', Enumerable.Repeat("text", 200))}");

        // Assert
        var bounds = window.Find<SelectableTextBlock>().Where(static text => text.Inlines is { Count: > 0 } && text is not MarkdownTextBlock).Select(window.GetBounds).ToArray();
        var wrappedText = window.Find<SelectableTextBlock>().Single(static text => text is not MarkdownTextBlock && text.TextLayout.TextLines.Count > 1);
        await Assert.That(bounds[1].Top - bounds[0].Top).IsEqualTo(wrappedText.TextLayout.TextLines[0].Height).Within(1).Because("the layout rounds the height of a line to a whole pixel");
    }

    [Test]
    [Arguments(2, false)]
    [Arguments(12, true)]
    public async Task Markdown_Table_PreservesWordsOfNarrowColumn(int columnCount, bool isScrollable)
    {
        // Arrange
        var row = $"|{string.Concat(Enumerable.Repeat("Parameter value|", columnCount))}";

        // Act
        using var window = new MarkdownWindow($"{row}\n|{string.Concat(Enumerable.Repeat("---|", columnCount))}\n{row}");

        // Assert
        var view = window.Find<ScrollViewer>().Single();
        var cells = window.Find<SelectableTextBlock>().Where(static text => MarkdownWindow.ReadText(text) is "Parameter value").ToArray();
        using (Assert.Multiple())
        {
            await Assert.That(cells).Count().IsEqualTo(columnCount * 2);
            await Assert.That(cells.Max(static cell => cell.TextLayout.TextLines.Count)).IsLessThanOrEqualTo(2);
            await Assert.That(view.Extent.Width > view.Viewport.Width).IsEqualTo(isScrollable);
            await Assert.That(window.GetBounds(view).Right).IsLessThanOrEqualTo(window.GetBounds(window.Text).Right);
        }
    }

    [Test]
    public async Task Copy_List_PutsMarkersOnClipboard()
    {
        // Arrange
        using var window = new MarkdownWindow("- First\n- Second\n  1. Third\n\n- [x] Fourth");

        // Act
        var text = await window.CopyAsync();

        // Assert
        var lines = text!.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
        await Assert.That(lines.Select(static line => line.Trim())).IsEquivalentTo(["• First", "• Second", "1. Third", "☑ Fourth"], CollectionOrdering.Matching);
    }

    [Test]
    [Arguments("First<br>Second")]
    [Arguments("<!-- Comment -->")]
    [Arguments("<img src=\"https://example.com/picture.png\">")]
    [Arguments("https://github.com/octocat/Hello-World/issues/12")]
    public async Task Markdown_Code_PreservesText(string code)
    {
        // Act
        using var window = new MarkdownWindow($"`{code}`\n\n```\n{code}\n```");

        // Assert
        await Assert.That(window.ReadTexts().Count(text => text == code)).IsEqualTo(2);
    }

    [Test]
    [Arguments("https://github.com/octocat/Hello-World/issues/12", "#12")]
    [Arguments("https://github.com/octocat/Hello-World/pull/12", "#12")]
    [Arguments("https://github.com/octocat/Hello-World/discussions/12", "#12")]
    [Arguments("https://github.com/octocat/Hello-World/compare/1.0.0...1.1.0", "1.0.0...1.1.0")]
    [Arguments("[Name](https://github.com/octocat/Hello-World/issues/12)", "Name")]
    [Arguments("https://github.com/octocat/Hello-World", "https://github.com/octocat/Hello-World")]
    public async Task Markdown_Link_HasTextOfGitHub(string markdown, string expectedText)
    {
        // Arrange
        using var window = new MarkdownWindow(markdown);

        // Act
        var text = await window.CopyAsync();
        var bounds = window.GetBounds(window.Find<SelectableTextBlock>().Last());
        window.Window.MouseMove(new Point(bounds.Left + 4, bounds.Center.Y));

        // Assert
        await Assert.That(text).IsEqualTo(expectedText);
        await Assert.That($"{window.Text.Cursor}").IsEqualTo(nameof(StandardCursorType.Hand)).Because("the view opens the link under the pointer");
    }

    [Test]
    [Arguments("![Picture]({0}/picture.png)")]
    [Arguments("<img width=\"96\" alt=\"Picture\" src=\"{0}/picture.png\" />")]
    [Arguments("<img alt='Picture' src={0}/picture.png>")]
    [Arguments("- Text<br/>\n  <img width=\"96\" alt=\"Picture\" src=\"{0}/picture.png\" />")]
    public async Task Markdown_PictureFromNetwork_ShowsIt(string format, CancellationToken cancellationToken)
    {
        // Arrange
        using var server = new PictureServer(MarkdownWindow.CreatePicture(width: 48, height: 48));

        // Act
        using var window = new MarkdownWindow(string.Format(CultureInfo.InvariantCulture, format, server.Address), loadsPictures: true);
        await MarkdownWindow.WaitAsync(() => window.Find<Image>().Any(), cancellationToken);

        // Assert
        await Assert.That(window.Find<Image>().Single().Bounds.Width).IsGreaterThan(0);
        await Assert.That(window.ReadTexts()).Contains("Picture");
    }

    [Test]
    public async Task Markdown_PictureOfTheme_FollowsTheme()
    {
        // Arrange
        const string markdown = """
                                <picture>
                                  <source media="(prefers-color-scheme: dark)" srcset="https://example.com/dark.png 2x">
                                  <source media="(prefers-color-scheme: light)" srcset="https://example.com/light.png">
                                  <img alt="Picture" src="https://example.com/other.png">
                                </picture>
                                """;

        // Act
        using var window = new MarkdownWindow(markdown);
        var lightTexts = window.ReadTexts();
        window.Window.RequestedThemeVariant = ThemeVariant.Dark;
        Dispatcher.UIThread.RunJobs();

        // Assert
        await Assert.That(lightTexts).Contains("https://example.com/light.png").And.Contains("Picture");
        await Assert.That(window.ReadTexts()).Contains("https://example.com/dark.png").And.DoesNotContain("https://example.com/light.png");
    }

    [Test]
    public async Task Markdown_PictureWithoutSourceOfTheme_ShowsImage()
    {
        // Act
        using var window = new MarkdownWindow("<picture><source media=\"(prefers-color-scheme: dark)\" srcset=\"https://example.com/dark.png\"><img alt=\"Picture\" src=\"https://example.com/other.png\"></picture>");

        // Assert
        await Assert.That(window.ReadTexts()).Contains("https://example.com/other.png").And.DoesNotContain("https://example.com/dark.png");
    }

    [Test]
    public async Task Markdown_SmallPicture_HasItsSize(CancellationToken cancellationToken)
    {
        // Act
        using var window = new MarkdownWindow($"![Picture]({MarkdownWindow.CreatePictureAddress(width: 96, height: 48)})");
        await MarkdownWindow.WaitAsync(() => window.Find<Image>().Any(), cancellationToken);

        // Assert
        await Assert.That(window.Find<Image>().Single().Bounds.Size).IsEqualTo(new Size(96, 48));
    }

    [Test]
    public async Task Markdown_LargePicture_FitsWidth(CancellationToken cancellationToken)
    {
        // Act
        using var window = new MarkdownWindow($"![Picture]({MarkdownWindow.CreatePictureAddress(width: 1600, height: 200)})");
        await MarkdownWindow.WaitAsync(() => window.Find<Image>().Any(), cancellationToken);

        // Assert
        var size = window.Find<Image>().Single().Bounds.Size;
        await Assert.That(size.Width).IsLessThan(window.Text.Bounds.Width);
        await Assert.That(size.AspectRatio).IsEqualTo(8).Within(0.1);
    }

    [Test]
    [Arguments(true, "Unable to load image (the server returned error 404).")]
    [Arguments(false, "Unable to load image (the connection failed).")]
    public async Task Markdown_FailedPicture_ShowsDescriptionAddressAndReason(bool isServerRunning, string expectedReason, CancellationToken cancellationToken)
    {
        // Arrange
        using var server = new PictureServer([]);
        var address = $"{server.Address}/missing";
        if (!isServerRunning)
        {
            server.Dispose();
        }

        // Act
        using var window = new MarkdownWindow($"![Description of the picture]({address})", loadsPictures: true);
        await MarkdownWindow.WaitAsync(() => window.ReadTexts().Any(static text => text.StartsWith("Unable", StringComparison.Ordinal)), cancellationToken);

        // Assert
        await Assert.That(window.ReadTexts()).Contains("Description of the picture").And.Contains(address).And.Contains(expectedReason);
    }

    [Test]
    [Arguments("![Picture]({0})")]
    [Arguments("- ![Picture]({0})")]
    [Arguments("> ![Picture]({0})")]
    [Arguments("| ![Picture]({0}) |\n|---|")]
    public async Task Markdown_FailedPicture_ShowsAddressInFontOfCode(string format, CancellationToken cancellationToken)
    {
        // Arrange
        const string address = "https://example.com/picture.png";

        // Act
        using var window = new MarkdownWindow(string.Format(CultureInfo.InvariantCulture, format, address));
        await MarkdownWindow.WaitAsync(() => window.ReadTexts().Any(static text => text.StartsWith("Unable", StringComparison.Ordinal)), cancellationToken);

        // Assert
        await Assert.That(window.Find<TextBlock>().Single(static text => MarkdownWindow.ReadText(text) == address).FontFamily.Name).IsEqualTo("CommitMono");
    }

    [Test]
    public async Task Markdown_Heading_HasFontOfWindow()
    {
        // Act
        using var window = new MarkdownWindow("# Heading\n\nText");

        // Assert
        var fonts = window.Find<SelectableTextBlock>().Select(static text => text.FontFamily).ToArray();
        await Assert.That(fonts).Count().IsEqualTo(2);
        await Assert.That(fonts.Distinct()).IsEquivalentTo([window.Window.FontFamily]);
    }

    [Test]
    public async Task Copy_SelectedText_PutsEachParagraphOnClipboard()
    {
        // Arrange
        using var window = new MarkdownWindow("**First** paragraph\n\nSecond paragraph");
        var canCopyWithoutSelection = window.Text.CopySelectionCommand.CanExecute(parameter: null);

        // Act
        var text = await window.CopyAsync();

        // Assert
        await Assert.That(canCopyWithoutSelection).IsFalse();
        await Assert.That(text).Contains("First paragraph").And.Contains("Second paragraph");
    }

    [Test]
    [Arguments("Light")]
    [Arguments("Dark")]
    public async Task Alert_Title_HasEnoughContrast(string theme)
    {
        // Arrange
        string[] titles = ["Note", "Tip", "Important", "Warning", "Caution"];
        var variant = theme is "Dark" ? ThemeVariant.Dark : ThemeVariant.Light;
        using var colors = ThemeColors.Open(variant);

        // Act
        using var window = new MarkdownWindow(string.Join("\n\n", titles.Select(static title => $"> [!{title.ToUpperInvariant()}]\n> Text")), theme: variant);

        // Assert
        using (Assert.Multiple())
        {
            foreach (var title in titles)
            {
                var text = window.Find<TextBlock>().Single(text => MarkdownWindow.ReadText(text) == title);
                var background = text.GetVisualAncestors().OfType<Border>().Select(static border => border.Background).OfType<ISolidColorBrush>().First(static brush => brush.Color.A > 0);
                await Assert.That(ThemeColors.ContrastRatio(((ISolidColorBrush)text.Foreground!).Color, ThemeColors.Paint(background, colors.Page))).IsGreaterThanOrEqualTo(4.5).Because(title);
            }
        }
    }
}
