using Avalonia.Media;
using CommunityToolkit.Mvvm.Input;
using LookupFoundation.UI.Avalonia.Inspection;

namespace LookupFoundation.UI.Avalonia.Tests.Inspection;

internal sealed class FormattedValueTests
{
    [Test]
    [MethodDataSource(nameof(GetTexts))]
    public async Task Text_EachType_ReturnsTheTextToCopy(FormattedValue value, string expectedText)
    {
        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(value.Text).IsEqualTo(expectedText);
            await Assert.That(value.ToString()).IsEqualTo(expectedText);
        }
    }

    [Test]
    [Arguments("", "", 0)]
    [Arguments("One line", "One line", 0)]
    [Arguments("First\nSecond", "First", 1)]
    [Arguments("First\r\nSecond\r\nThird", "First", 2)]
    [Arguments("First\rSecond", "First", 1)]
    [Arguments("\nSecond", "", 1)]
    public async Task FirstLine_TextWithLineBreaks_SeparatesTheOtherLines(string text, string expectedFirstLine, int expectedHiddenLineCount)
    {
        // Arrange
        var value = new TextValue(text);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(value.FirstLine).IsEqualTo(expectedFirstLine);
            await Assert.That(value.HiddenLineCount).IsEqualTo(expectedHiddenLineCount);
        }
    }

    [Test]
    [Arguments(@"C:\Manuals\Door.pdf", @"C:\Manuals\", "Door.pdf")]
    [Arguments("/srv/shared/door.pdf", "/srv/shared/", "door.pdf")]
    [Arguments(@"C:\Manuals\", @"C:\", @"Manuals\")]
    [Arguments("door.pdf", "", "door.pdf")]
    [Arguments("/", "", "/")]
    [Arguments("", "", "")]
    public async Task Folder_PathOfAFileOrAFolder_EndsBeforeTheName(string path, string expectedFolder, string expectedName)
    {
        // Arrange
        var value = new PathValue(path);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(value.Folder).IsEqualTo(expectedFolder);
            await Assert.That(value.Name).IsEqualTo(expectedName);
        }
    }

    public static IEnumerable<Func<(FormattedValue, string)>> GetTexts()
    {
        yield return () => (new QuantityValue { Number = "5000", Unit = "mm" }, "5000 mm");
        yield return () => (new QuantityValue { Number = "42", Unit = string.Empty }, "42");
        yield return () => (new VectorValue { X = "0", Y = "-1", Z = "0" }, "0, -1, 0");
        yield return () => (new NullValue(), "null");
        yield return () => (new NullValue(NullValueKind.Color), "null");
        yield return () => (new ErrorValue { Type = "InvalidOperationException", Message = "The door is open." }, "InvalidOperationException: The door is open.");
        yield return () => (new LinkValue { Name = "Entrance door", Detail = "Product", Command = new RelayCommand(() => { }) }, "Entrance door");
        yield return () => (new TextValue("First\nSecond"), "First\nSecond");
        yield return () => (new PathValue(@"C:\Manuals\Door.pdf"), @"C:\Manuals\Door.pdf");
        yield return () => (new ColorValue(Color.FromRgb(r: 30, g: 144, b: 255)), "#1E90FF");
        yield return () => (new ColorValue(Color.FromArgb(a: 128, r: 30, g: 144, b: 255)), "#801E90FF");
        yield return () => (new StateValue { State = "Not evaluated", Reason = "The call changes the document." }, "Not evaluated");
    }
}
