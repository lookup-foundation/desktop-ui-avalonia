using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Input.Platform;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using LookupFoundation.UI.Avalonia.Playground.Controls;

namespace LookupFoundation.UI.Avalonia.Playground.Tests.Controls;

internal sealed class ControlExampleTests
{
    [Test]
    [Arguments(ControlExample.NarrowWidth - 1)]
    [Arguments(480d)]
    public async Task Options_CardNarrowerThanTheBreakpoint_PlacesThePaneUnderTheControl(double cardWidth)
    {
        // Arrange
        var example = CreateExample(cardWidth);
        var window = Show(example);

        // Act
        var pane = FindPart<Border>(example, "PART_OptionsPane");
        var control = FindPart<ContentPresenter>(example, "PART_ExamplePresenter");

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(example.Classes.Contains(":narrow")).IsTrue();
            await Assert.That(pane.Bounds.Width).IsEqualTo(cardWidth - 2).Because("the pane spans the card inside its border");
            await Assert.That(pane.TranslatePoint(point: default, example)!.Value.Y).IsGreaterThanOrEqualTo(control.TranslatePoint(point: default, example)!.Value.Y + control.Bounds.Height);
        }

        window.Close();
    }

    [Test]
    [Arguments(ControlExample.NarrowWidth)]
    [Arguments(1200d)]
    public async Task Options_CardAtLeastAsWideAsTheBreakpoint_PlacesThePaneBesideTheControl(double cardWidth)
    {
        // Arrange
        var example = CreateExample(cardWidth);
        var window = Show(example);

        // Act
        var pane = FindPart<Border>(example, "PART_OptionsPane");
        var control = FindPart<ContentPresenter>(example, "PART_ExamplePresenter");

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(example.Classes.Contains(":narrow")).IsFalse();
            await Assert.That(pane.TranslatePoint(point: default, example)!.Value.X).IsGreaterThan(control.TranslatePoint(point: default, example)!.Value.X + control.Bounds.Width);
            await Assert.That(pane.Bounds.Width).IsLessThanOrEqualTo(320d).Because("the options pane of WinUI 3 Gallery is at most 320 pixels wide");
        }

        window.Close();
    }

    [Test]
    public async Task Options_ExampleHigherThanTheOptions_PlacesTheOptionsAtTheTop()
    {
        // Arrange
        var options = new Button();
        var example = new ControlExample { Width = ControlExample.NarrowWidth, ExampleContent = new Border { Height = 600 }, Options = options };
        var window = Show(example);

        // Act
        var pane = FindPart<Border>(example, "PART_OptionsPane");

        // Assert
        await Assert.That(options.TranslatePoint(point: default, pane)!.Value.Y).IsEqualTo(pane.Padding.Top);

        window.Close();
    }

    [Test]
    public async Task CopyButton_Click_PutsTheXamlOnTheClipboard()
    {
        // Arrange
        const string xamlCode = """<Button Content="Save" />""";
        var example = new ControlExample { ExampleContent = new Button(), XamlCode = xamlCode };
        var window = Show(example);
        var copyButton = FindPart<Button>(example, "PART_CopyButton");

        // Act
        copyButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Dispatcher.UIThread.RunJobs();
        var clipboardText = await window.Clipboard!.TryGetTextAsync();

        // Assert
        await Assert.That(clipboardText).IsEqualTo(xamlCode);

        window.Close();
    }

    [Test]
    [Arguments(null)]
    [Arguments("")]
    public async Task XamlCode_Empty_HidesTheXamlBlock(string? xamlCode)
    {
        // Arrange
        var example = new ControlExample { ExampleContent = new Button(), XamlCode = xamlCode };

        // Act
        var window = Show(example);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(FindPart<DockPanel>(example, "PART_CodeHeader").IsVisible).IsFalse();
            await Assert.That(FindPart<ScrollViewer>(example, "PART_CodeViewer").IsVisible).IsFalse();
        }

        window.Close();
    }

    [Test]
    public async Task CSharpCode_WithoutXamlCode_ShowsTheCSharpUnderACSharpHeader()
    {
        // Arrange
        const string csharpCode = "notificationService.Show(notification);";
        var example = new ControlExample { ExampleContent = new Button(), CSharpCode = csharpCode };

        // Act
        var window = Show(example);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(FindPart<TextBlock>(example, "PART_CodeLanguage").Text).IsEqualTo("C#");
            await Assert.That(FindPart<CodeBlock>(example, "PART_CodeBlock").Code).IsEqualTo(csharpCode);
            await Assert.That(FindPart<CodeBlock>(example, "PART_CodeBlock").Language).IsEqualTo(CodeLanguage.CSharp);
            await Assert.That(FindPart<ScrollViewer>(example, "PART_CodeViewer").IsVisible).IsTrue();
        }

        window.Close();
    }

    [Test]
    public async Task CSharpCode_WithXamlCode_ShowsTheCSharpUnderTheXaml()
    {
        // Arrange
        const string xamlCode = "<ui:ContentDialog Title=\"Add a comment\" />";
        const string csharpCode = "var result = await contentDialogService.ShowAsync(dialog);";
        var example = new ControlExample { ExampleContent = new Button(), XamlCode = xamlCode, CSharpCode = csharpCode };

        // Act
        var window = Show(example);

        // Assert
        var xamlViewer = FindPart<ScrollViewer>(example, "PART_CodeViewer");
        var csharpSection = FindPart<StackPanel>(example, "PART_CSharpCodeSection");
        using (Assert.Multiple())
        {
            await Assert.That(FindPart<TextBlock>(example, "PART_CodeLanguage").Text).IsEqualTo("XAML");
            await Assert.That(FindPart<CodeBlock>(example, "PART_CodeBlock").Code).IsEqualTo(xamlCode);
            await Assert.That(FindPart<CodeBlock>(example, "PART_CodeBlock").Language).IsEqualTo(CodeLanguage.Xaml);
            await Assert.That(csharpSection.IsEffectivelyVisible).IsTrue();
            await Assert.That(FindPart<CodeBlock>(example, "PART_CSharpCodeBlock").Code).IsEqualTo(csharpCode);
            await Assert.That(FindPart<CodeBlock>(example, "PART_CSharpCodeBlock").Language).IsEqualTo(CodeLanguage.CSharp);
            await Assert.That(csharpSection.TranslatePoint(point: default, example)!.Value.Y).IsGreaterThanOrEqualTo(xamlViewer.TranslatePoint(point: default, example)!.Value.Y + xamlViewer.Bounds.Height);
        }

        window.Close();
    }

    [Test]
    [Arguments("<Button />", null)]
    [Arguments(null, "var button = new Button();")]
    public async Task CSharpCode_WithoutTheOtherLanguage_HidesTheSecondCodeBlock(string? xamlCode, string? csharpCode)
    {
        // Arrange
        var example = new ControlExample { ExampleContent = new Button(), XamlCode = xamlCode, CSharpCode = csharpCode };

        // Act
        var window = Show(example);

        // Assert
        await Assert.That(FindPart<StackPanel>(example, "PART_CSharpCodeSection").IsVisible).IsFalse();

        window.Close();
    }

    [Test]
    public async Task CSharpToggle_Unchecked_HidesTheCSharpAndKeepsTheXaml()
    {
        // Arrange
        var example = new ControlExample { ExampleContent = new Button(), XamlCode = "<Button />", CSharpCode = "var button = new Button();" };
        var window = Show(example);

        // Act
        FindPart<ToggleButton>(example, "PART_CSharpToggle").IsChecked = false;
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(FindPart<ScrollViewer>(example, "PART_CSharpCodeViewer").IsVisible).IsFalse();
            await Assert.That(FindPart<ScrollViewer>(example, "PART_CodeViewer").IsVisible).IsTrue();
        }

        window.Close();
    }

    [Test]
    public async Task IsXamlExpanded_Collapsed_HidesOnlyTheCode()
    {
        // Arrange
        var example = new ControlExample { ExampleContent = new Button(), XamlCode = "<Button />" };
        var window = Show(example);

        // Act
        example.IsXamlExpanded = false;
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(FindPart<DockPanel>(example, "PART_CodeHeader").IsVisible).IsTrue();
            await Assert.That(FindPart<ScrollViewer>(example, "PART_CodeViewer").IsVisible).IsFalse();
        }

        window.Close();
    }

    private static ControlExample CreateExample(double width)
    {
        return new ControlExample
        {
            Width = width,
            ExampleContent = new Button { Content = "Save" },
            Options = new CheckBox { Content = "IsEnabled" },
            XamlCode = "<Button />"
        };
    }

    private static Window Show(ControlExample example)
    {
        var window = new Window
        {
            Width = 1400,
            Height = 900,
            Content = new StackPanel { Children = { example } }
        };

        window.Show();
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();

        return window;
    }

    private static T FindPart<T>(ControlExample example, string name) where T : Control
    {
        return example.GetVisualDescendants().OfType<T>().Single(control => control.Name == name);
    }
}
