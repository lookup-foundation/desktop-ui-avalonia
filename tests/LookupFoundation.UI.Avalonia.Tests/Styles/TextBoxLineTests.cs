using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Headless;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.TextFormatting;
using Avalonia.Threading;
using Avalonia.VisualTree;
using LookupFoundation.UI.Avalonia.Icons;
using LookupFoundation.UI.Avalonia.Tests.Theme;
using LookupFoundation.UI.Avalonia.Theme;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Styles;

[TestExecutor<HeadlessTestExecutor>]
public sealed class TextBoxLineTests
{
    /// <summary>
    ///     The height of a row that is taller than each of its controls.
    /// </summary>
    private const double TallRowHeight = 40;

    /// <summary>
    ///     The largest distance of two baselines that the renderer draws on the same row of pixels.
    /// </summary>
    private const double SameLine = 0.01;

    [Test]
    [MatrixDataSource]
    public async Task Text_StretchedByTheRow_IsOnTheLineOfAButton(
        [Matrix("TextBox", "PlaceholderTextBox", "TextBoxWithIcon", "TextBoxWithClearButton", "PasswordBox", "AutoCompleteBox", "NumericUpDown")] string controlName,
        [Matrix(DensityStyle.Normal, DensityStyle.Compact)] DensityStyle density,
        [Matrix(1d, 1.25, 1.5)] double scaling,
        [Matrix(false, true)] bool isTallRow)
    {
        // Arrange
        ThemeLookup.FindTheme(Application.Current!).DensityStyle = density;
        var control = CreateControl(controlName);
        control.VerticalAlignment = VerticalAlignment.Stretch;
        var button = new Button { Content = "Text" };
        var row = CreateRow(control, button);
        row.Height = isTallRow ? TallRowHeight : double.NaN;

        // Act
        using var window = ShowScaled(row, scaling);
        control.Focus();
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(control.Bounds.Height).IsEqualTo(row.Bounds.Height);
            await Assert.That(FindBaseline(control, row)).IsEqualTo(FindBaseline(button, row)).Within(SameLine);
        }
    }

    [Test]
    [MatrixDataSource]
    public async Task Text_EditableComboBox_IsOnTheLineOfAComboBox(
        [Matrix(DensityStyle.Normal, DensityStyle.Compact)] DensityStyle density,
        [Matrix(1d, 1.25, 1.5)] double scaling)
    {
        // Arrange
        ThemeLookup.FindTheme(Application.Current!).DensityStyle = density;
        var editableComboBox = new ComboBox { IsEditable = true, Text = "Text" };
        var comboBox = new ComboBox { Items = { "Text" }, SelectedIndex = 0 };
        var row = CreateRow(editableComboBox, comboBox);

        // Act
        using var window = ShowScaled(row, scaling);

        // Assert
        await Assert.That(FindBaseline(editableComboBox, row)).IsEqualTo(FindBaseline(comboBox, row)).Within(SameLine);
    }

    [Test]
    [Arguments(true, TextWrapping.NoWrap)]
    [Arguments(false, TextWrapping.Wrap)]
    [Arguments(false, TextWrapping.WrapWithOverflow)]
    public async Task Text_TextBoxForSeveralLines_StartsAtTheTop(bool acceptsReturn, TextWrapping wrapping)
    {
        // Arrange
        var textBox = new TextBox { Text = "Text", Width = 160 };
        using var window = ControlWindow.Show(textBox);
        var naturalBaseline = FindBaseline(textBox, textBox);
        textBox.Height = 96;
        Dispatcher.UIThread.RunJobs();
        var singleLineBaseline = FindBaseline(textBox, textBox);

        // Act
        textBox.AcceptsReturn = acceptsReturn;
        textBox.TextWrapping = wrapping;
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(singleLineBaseline).IsEqualTo(naturalBaseline + 32).Because("the box is 64 pixels taller than its natural height");
            await Assert.That(FindBaseline(textBox, textBox)).IsEqualTo(naturalBaseline);
        }
    }

    [Test]
    [Arguments(VerticalAlignment.Top, 0d)]
    [Arguments(VerticalAlignment.Center, 32d)]
    [Arguments(VerticalAlignment.Bottom, 64d)]
    public async Task Text_AlignmentSetByTheApplication_HasThatAlignment(VerticalAlignment alignment, double expectedOffset)
    {
        // Arrange
        var textBox = new TextBox { Text = "Text", Width = 160, VerticalContentAlignment = alignment };
        using var window = ControlWindow.Show(textBox);
        var naturalBaseline = FindBaseline(textBox, textBox);

        // Act
        textBox.Height = 96;
        Dispatcher.UIThread.RunJobs();

        // Assert
        await Assert.That(FindBaseline(textBox, textBox)).IsEqualTo(naturalBaseline + expectedOffset);
    }

    [Test]
    [Arguments("TextBoxWithClearButton")]
    [Arguments("PasswordBox")]
    public async Task InnerButton_StretchedTextBox_FillsTheHeightOfTheBox(string controlName)
    {
        // Arrange
        var control = CreateControl(controlName);
        using var window = ControlWindow.Show(control);
        control.Focus();
        Dispatcher.UIThread.RunJobs();
        var naturalHeight = FindInnerButton(control).Bounds.Height;

        // Act
        control.Height = 96;
        Dispatcher.UIThread.RunJobs();

        // Assert
        await Assert.That(FindInnerButton(control).Bounds.Height).IsEqualTo(naturalHeight + 64);
    }

    [Test]
    [Arguments(10d)]
    [Arguments(48d)]
    [Arguments(86d)]
    public async Task Click_AboveOnAndBelowTheLineOfAStretchedTextBox_MovesTheCaret(double clickedHeight)
    {
        // Arrange
        var textBox = new TextBox { Text = "Text", Width = 160, Height = 96 };
        using var window = ControlWindow.Show(textBox);

        // Act
        window.Click(new Point(x: 120, clickedHeight));

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(textBox.IsFocused).IsTrue();
            await Assert.That(textBox.CaretIndex).IsEqualTo("Text".Length);
        }
    }

    private static StackPanel CreateRow(params Control[] controls)
    {
        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
        row.Children.AddRange(controls);

        return row;
    }

    private static ControlWindow ShowScaled(Control content, double scaling)
    {
        var window = ControlWindow.Show(content);
        window.Window.SetRenderScaling(scaling);
        Dispatcher.UIThread.RunJobs();

        return window;
    }

    /// <summary>
    ///     Gets the vertical position of the baseline of the text that a control shows.
    /// </summary>
    /// <param name="control">The control with a single text.</param>
    /// <param name="ancestor">The visual whose top edge is the origin of the position.</param>
    /// <returns>The distance from the top edge of the ancestor to the baseline.</returns>
    private static double FindBaseline(Control control, Visual ancestor)
    {
        var (text, layout) = control.GetVisualDescendants()
            .Where(visual => visual.IsEffectivelyVisible)
            .Select(visual => (Text: visual, Layout: FindTextLayout(visual)))
            .First(candidate => candidate.Layout is not null);

        return text.TranslatePoint(new Point(x: 0, layout!.TextLines[0].Baseline), ancestor)!.Value.Y;
    }

    private static TextLayout? FindTextLayout(Visual visual)
    {
        return visual switch
        {
            TextPresenter { Text.Length: > 0 } presenter => presenter.TextLayout,
            TextBlock { Text.Length: > 0 } textBlock when textBlock.FontFamily.ToString() == HeadlessApplication.TestFontFamilyName => textBlock.TextLayout,
            _ => null
        };
    }

    private static Button FindInnerButton(Control control)
    {
        return control.GetVisualDescendants().OfType<Button>().Single(button => button.IsEffectivelyVisible);
    }

    private static Control CreateControl(string controlName)
    {
        return controlName switch
        {
            "TextBox" => new TextBox { Width = 160, Text = "Text" },
            "PlaceholderTextBox" => new TextBox { Width = 160, PlaceholderText = "Text" },
            "TextBoxWithIcon" => new TextBox { Width = 160, Text = "Text", InnerLeftContent = new SymbolIcon { Symbol = Symbol.Search } },
            "TextBoxWithClearButton" => new TextBox { Width = 160, Text = "Text", Classes = { "clearButton" } },
            "PasswordBox" => new TextBox { Width = 160, Text = "Text", PasswordChar = '•', Classes = { "revealPasswordButton" } },
            "AutoCompleteBox" => new AutoCompleteBox { Width = 160, Text = "Text" },
            "NumericUpDown" => new NumericUpDown { Width = 160, Value = 1 },
            _ => throw new ArgumentOutOfRangeException(nameof(controlName), controlName, message: null)
        };
    }
}
