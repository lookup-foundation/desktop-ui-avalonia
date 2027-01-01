using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Media;
using Avalonia.Threading;
using LookupFoundation.UI.Avalonia.Controls;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Controls;

[TestExecutor<HeadlessTestExecutor>]
internal sealed class TrimmedTextTests
{
    private const string Text = "Conference room on the second floor";
    private const double NarrowWidth = 80;

    [Test]
    [Arguments(-1, true)]
    [Arguments(0, false)]
    [Arguments(1, false)]
    public async Task HasToolTip_WidthOfTheText_OpensTheTooltipOnlyOfATrimmedText(double additionalWidth, bool isOpen)
    {
        // Arrange
        var textBlock = CreateTextBlock();
        using var window = ControlWindow.Show(textBlock);

        // Act
        textBlock.Width = textBlock.Bounds.Width + additionalWidth;
        Dispatcher.UIThread.RunJobs();
        ToolTip.SetIsOpen(textBlock, value: true);

        // Assert
        await Assert.That(ToolTip.GetIsOpen(textBlock)).IsEqualTo(isOpen);
        await Assert.That(ToolTip.GetTip(textBlock)).IsEqualTo(Text);
    }

    [Test]
    [Arguments(1, true)]
    [Arguments(0, false)]
    public async Task HasToolTip_WrappedText_OpensTheTooltipOfATrimmedLastLine(int maxLines, bool isOpen)
    {
        // Arrange
        var textBlock = CreateTextBlock();
        textBlock.Width = NarrowWidth;
        textBlock.MaxLines = maxLines;
        textBlock.TextWrapping = TextWrapping.Wrap;
        using var window = ControlWindow.Show(textBlock);

        // Act
        ToolTip.SetIsOpen(textBlock, value: true);

        // Assert
        await Assert.That(ToolTip.GetIsOpen(textBlock)).IsEqualTo(isOpen);
    }

    [Test]
    public async Task HasToolTip_TextChanges_ShowsTheCurrentText()
    {
        // Arrange
        var textBlock = CreateTextBlock();
        textBlock.Width = NarrowWidth;
        using var window = ControlWindow.Show(textBlock);

        // Act
        textBlock.Text = $"{Text} with a projector";

        // Assert
        await Assert.That(ToolTip.GetTip(textBlock)).IsEqualTo(textBlock.Text);
    }

    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task HasToolTip_TooltipOfTheApplication_ShowsItsValue(bool isTipSetFirst)
    {
        // Arrange
        const string tip = "Room 214";
        var textBlock = new TextBlock { Width = NarrowWidth, TextTrimming = TextTrimming.CharacterEllipsis };
        textBlock.Inlines!.Add(new Run(Text));

        // Act
        TrimmedText.SetHasToolTip(textBlock, !isTipSetFirst);
        ToolTip.SetTip(textBlock, tip);
        TrimmedText.SetHasToolTip(textBlock, value: true);

        using var window = ControlWindow.Show(textBlock);
        ToolTip.SetIsOpen(textBlock, value: true);

        // Assert
        await Assert.That(ToolTip.GetTip(textBlock)).IsEqualTo(tip);
        await Assert.That(ToolTip.GetIsOpen(textBlock)).IsTrue();
    }

    [Test]
    public async Task HasToolTip_ChangesToFalse_RemovesTheTooltipAndItsCondition()
    {
        // Arrange
        const string tip = "Room 214";
        var textBlock = CreateTextBlock();
        using var window = ControlWindow.Show(textBlock);

        // Act
        TrimmedText.SetHasToolTip(textBlock, value: false);
        var removedTip = ToolTip.GetTip(textBlock);
        ToolTip.SetTip(textBlock, tip);
        ToolTip.SetIsOpen(textBlock, value: true);

        // Assert
        await Assert.That(removedTip).IsNull();
        await Assert.That(ToolTip.GetIsOpen(textBlock)).IsTrue().Because("the tooltip of the application also opens for a complete text");
    }

    private static TextBlock CreateTextBlock()
    {
        var textBlock = new TextBlock { Text = Text, TextTrimming = TextTrimming.CharacterEllipsis };
        TrimmedText.SetHasToolTip(textBlock, value: true);

        return textBlock;
    }
}
