using Avalonia;
using Avalonia.Animation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Styles;

[TestExecutor<HeadlessTestExecutor>]
public sealed class FocusFrameTests
{
    /// <summary>
    ///     The number of pixels outside the edge of a control that a test reads. The frame of a button takes the 2 nearest ones.
    /// </summary>
    private const int Outside = 4;

    [Test]
    [MatrixDataSource]
    public async Task KeyboardFocus_ControlWithAFrame_DrawsTheFrameOfAButton([Matrix("Light", "Dark")] string variantName, [Matrix("Button transparent", "ToggleButton", "ToggleButton transparent", "ComboBox", "ComboBox subtle", "DropDownButton", "DropDownButton subtle", "SplitButton", "SplitButton subtle", "ToggleSplitButton subtle")] string look)
    {
        // Act
        var buttonEdges = ReadFocusedEdges(CreateControl("Button"), variantName);
        var edges = ReadFocusedEdges(CreateControl(look), variantName);

        // Assert
        await Assert.That(edges).IsEqualTo(buttonEdges);
    }

    [Test]
    [Arguments("Light")]
    [Arguments("Dark")]
    public async Task KeyboardFocus_ComboBoxWithAnError_DrawsTheFrameOfAButtonAboveTheMessage(string variantName)
    {
        // Arrange
        var comboBox = CreateControl("ComboBox");
        DataValidationErrors.SetErrors(comboBox, ["Select a color"]);

        // Act
        var buttonEdges = ReadFocusedEdges(CreateControl("Button"), variantName);
        var edges = ReadFocusedEdges(comboBox, variantName);

        // Assert
        await Assert.That(edges).IsEqualTo(buttonEdges);
    }

    [Test]
    [MatrixDataSource]
    public async Task KeyboardFocus_ComboBoxAtTheEdgeOfItsHost_DrawsTheCompleteFrame([Matrix("Light", "Dark")] string variantName, [Matrix("ScrollViewer", "Toolbar")] string hostName)
    {
        // Arrange
        var comboBox = CreateControl("ComboBox");
        Control host = hostName == "ScrollViewer"
            ? new ScrollViewer { Height = 32, Content = new StackPanel { Children = { comboBox, new Border { Height = 200 } } } }
            : new Border { ClipToBounds = true, Child = comboBox };

        // Act
        var buttonEdges = ReadFocusedEdges(CreateControl("Button"), variantName);
        var edges = ReadFocusedEdges(comboBox, variantName, host: host);

        // Assert
        await Assert.That(edges).IsEqualTo(buttonEdges);
    }

    [Test]
    [MatrixDataSource]
    public async Task KeyboardFocus_EditableComboBox_LooksLikeAFocusedTextBox([Matrix("Light", "Dark")] string variantName, [Matrix(true, false)] bool hasError)
    {
        // Arrange
        var textBox = new TextBox { Text = "Text" };
        var comboBox = new ComboBox { IsEditable = true, Text = "Text" };
        if (hasError)
        {
            DataValidationErrors.SetErrors(textBox, ["Enter a number"]);
            DataValidationErrors.SetErrors(comboBox, ["Enter a number"]);
        }

        // Act
        var textBoxEdges = ReadFocusedEdges(textBox, variantName, inside: 3);
        var edges = ReadFocusedEdges(comboBox, variantName, inside: 3);

        // Assert
        await Assert.That(edges).IsEqualTo(textBoxEdges);
    }

    [Test]
    public async Task KeyboardFocus_BackButtonOfAPage_DrawsOnlyTheFrameOfAButton()
    {
        // Arrange
        var button = new Button { Content = "Text", Margin = new Thickness(Outside) };
        var page = new NavigationPage { Width = 320, Height = 120 };
        using var buttonWindow = ControlWindow.Show(button);
        using var window = ControlWindow.Show(page);
        await page.PushAsync(new ContentPage { Header = "First" });
        await page.PushAsync(new ContentPage { Header = "Second" });
        Dispatcher.UIThread.RunJobs();
        var backButton = page.GetVisualDescendants().OfType<Button>().First(part => part.Name == "PART_BackButton");

        // Act
        var buttonFrame = buttonWindow.ReadFocusFrame(button, button);
        var frame = window.ReadFocusFrame(backButton, backButton);

        // Assert
        await Assert.That(frame).IsEqualTo(buttonFrame);
    }

    [Test]
    public async Task KeyboardFocus_TabOfAPage_DrawsOnlyTheFrameOfAButton()
    {
        // Arrange
        var button = new Button { Content = "Text", Margin = new Thickness(Outside) };
        var page = new TabbedPage { Width = 320, Height = 120, Margin = new Thickness(Outside), Pages = [new ContentPage { Header = "Home" }, new ContentPage { Header = "Files" }] };
        using var buttonWindow = ControlWindow.Show(button);
        using var window = ControlWindow.Show(page);
        var tab = page.GetVisualDescendants().OfType<TabItem>().First();

        // Act
        var buttonFrame = buttonWindow.ReadFocusFrame(button, button);
        var frame = window.ReadFocusFrame(tab, tab);

        // Assert
        await Assert.That(frame).IsEqualTo(buttonFrame);
    }

    /// <summary>
    ///     Moves the keyboard focus to the specified control and reads the pixels across the middle of each edge of its box.
    /// </summary>
    /// <param name="control">The control to focus.</param>
    /// <param name="variantName">The name of the theme variant.</param>
    /// <param name="inside">The number of pixels inside the edge to read.</param>
    /// <param name="host">The element that contains the control, or <see langword="null" /> for a control without a host.</param>
    /// <returns>The colors of each edge, from the outside to the inside.</returns>
    private static string ReadFocusedEdges(Control control, string variantName, int inside = 0, Control? host = null)
    {
        var content = host ?? control;
        content.Margin = new Thickness(Outside);
        using var window = ControlWindow.Show(content);
        window.Window.RequestedThemeVariant = variantName == "Dark" ? ThemeVariant.Dark : ThemeVariant.Light;
        window.Window[!TemplatedControl.BackgroundProperty] = new DynamicResourceExtension("SolidBackgroundFillColorBaseBrush");

        // No time passes in the test: the fade to the color of a state never ends
        foreach (var part in control.GetVisualDescendants().OfType<Animatable>())
        {
            part.Transitions = null;
        }

        window.Press(Key.Tab);
        Dispatcher.UIThread.RunJobs();

        // The message of an error is a part of the control below its box
        var box = control.GetVisualDescendants().OfType<Border>().FirstOrDefault(part => part.Name is "Background" or "PART_BorderElement") ?? (Visual)control;
        var bounds = new Rect(box.Bounds.Size).TransformToAABB(box.TransformToVisual(window.Window)!.Value);
        var (left, top, right, bottom) = ((int)bounds.Left, (int)bounds.Top, (int)bounds.Right - 1, (int)bounds.Bottom - 1);
        var (pixels, stride) = window.Capture();
        var steps = Enumerable.Range(-Outside, Outside + inside).ToArray();

        return $"""
                Left {Read(step => (left + step, (top + bottom) / 2))}
                Top {Read(step => ((left + right) / 2, top + step))}
                Right {Read(step => (right - step, (top + bottom) / 2))}
                Bottom {Read(step => ((left + right) / 2, bottom - step))}
                """;

        string Read(Func<int, (int X, int Y)> locate)
        {
            return string.Join(' ', steps.Select(locate).Select(point => point.Y * stride + point.X * 4).Select(offset => Color.FromRgb(pixels[offset + 2], pixels[offset + 1], pixels[offset])));
        }
    }

    private static Control CreateControl(string look)
    {
        var names = look.Split(' ');
        Control control = names[0] switch
        {
            "Button" => new Button { Content = "Text" },
            "ToggleButton" => new ToggleButton { Content = "Text" },
            "ComboBox" => new ComboBox { Items = { "Text" }, SelectedIndex = 0 },
            "DropDownButton" => new DropDownButton { Content = "Text" },
            "SplitButton" => new SplitButton { Content = "Text" },
            "ToggleSplitButton" => new ToggleSplitButton { Content = "Text" },
            _ => throw new ArgumentOutOfRangeException(nameof(look), look, message: null)
        };

        control.Classes.AddRange(names.Skip(1));

        return control;
    }
}
