using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Threading;
using Avalonia.VisualTree;
using LookupFoundation.UI.Avalonia.Theme;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Theme;

[TestExecutor<HeadlessTestExecutor>]
public sealed class ThemeMetricsTests
{
    /// <summary>
    ///     The height of a capital letter of the test font, as a part of the font size.
    /// </summary>
    private const double CapitalHeight = 1434d / 2048d;

    /// <summary>
    ///     The largest distance of a text from the center: a layout on whole pixels centers an odd height only to half a pixel.
    /// </summary>
    private const double HalfPixel = 0.55;

    [Test]
    [Arguments(nameof(TextBox), DensityStyle.Normal, 32d)]
    [Arguments(nameof(TextBox), DensityStyle.Compact, 24d)]
    [Arguments("FocusedTextBoxWithClearButton", DensityStyle.Normal, 32d)]
    [Arguments("FocusedTextBoxWithClearButton", DensityStyle.Compact, 24d)]
    [Arguments(nameof(ComboBox), DensityStyle.Normal, 32d)]
    [Arguments(nameof(ComboBox), DensityStyle.Compact, 24d)]
    [Arguments("EditableComboBox", DensityStyle.Normal, 32d)]
    [Arguments("EditableComboBox", DensityStyle.Compact, 24d)]
    [Arguments(nameof(NumericUpDown), DensityStyle.Normal, 32d)]
    [Arguments(nameof(NumericUpDown), DensityStyle.Compact, 24d)]
    [Arguments(nameof(CalendarDatePicker), DensityStyle.Normal, 32d)]
    [Arguments(nameof(CalendarDatePicker), DensityStyle.Compact, 24d)]
    [Arguments(nameof(DropDownButton), DensityStyle.Normal, 32d)]
    [Arguments(nameof(DropDownButton), DensityStyle.Compact, 28d)]
    [Arguments(nameof(SplitButton), DensityStyle.Normal, 32d)]
    [Arguments(nameof(SplitButton), DensityStyle.Compact, 28d)]
    [Arguments(nameof(CheckBox), DensityStyle.Normal, 32d)]
    [Arguments(nameof(CheckBox), DensityStyle.Compact, 24d)]
    [Arguments(nameof(RadioButton), DensityStyle.Normal, 32d)]
    [Arguments(nameof(RadioButton), DensityStyle.Compact, 24d)]
    public async Task ControlHeight_EachDensity_FollowsTheRowRhythm(string controlName, DensityStyle density, double expectedHeight)
    {
        // Arrange
        var theme = ThemeLookup.FindTheme(Application.Current!);
        var control = CreateControl(controlName);
        var window = new Window
        {
            Content = new StackPanel
            {
                Children = { control }
            }
        };

        theme.DensityStyle = density;

        // Act
        window.Show();
        if (controlName == "FocusedTextBoxWithClearButton")
        {
            control.Focus();
        }

        Dispatcher.UIThread.RunJobs();

        // Assert
        await Assert.That(control.Bounds.Height).IsEqualTo(expectedHeight);

        window.Close();
        theme.DensityStyle = DensityStyle.Normal;
    }

    [Test]
    [MatrixDataSource]
    public async Task Text_EachDensity_IsVerticallyCentered(
        [Matrix("Button", "TextBox", "ComboBox", "PlaceholderComboBox", "EditableComboBox", "CheckBox", "RadioButton", "DatePicker", "TimePicker", "TreeViewItem")] string controlName,
        [Matrix(DensityStyle.Normal, DensityStyle.Compact)] DensityStyle density)
    {
        // Arrange
        var theme = ThemeLookup.FindTheme(Application.Current!);
        var control = CreateTextControl(controlName);
        var window = new Window
        {
            Content = new StackPanel
            {
                Children = { control }
            }
        };

        theme.DensityStyle = density;

        // Act
        window.Show();
        Dispatcher.UIThread.RunJobs();

        // Assert
        var (text, layout, topPadding, fontSize) = control.GetVisualDescendants()
            .Where(visual => visual.IsEffectivelyVisible)
            .Select(visual => visual switch
            {
                TextBlock { Text.Length: > 0 } textBlock when textBlock.FontFamily.ToString() == HeadlessApplication.TestFontFamilyName => (Visual: visual, Layout: textBlock.TextLayout, textBlock.Padding.Top, textBlock.FontSize),
                TextPresenter { Text.Length: > 0 } presenter => (Visual: visual, Layout: presenter.TextLayout, 0d, presenter.FontSize),
                _ => default
            })
            .First(candidate => candidate.Layout is not null);

        var baseline = text.TranslatePoint(new Point(x: 0, topPadding + layout.TextLines[0].Baseline), control)!.Value.Y;
        var capitalCenter = baseline - fontSize * CapitalHeight / 2;
        await Assert.That(capitalCenter).IsEqualTo(control.Bounds.Height / 2).Within(HalfPixel);

        window.Close();
        theme.DensityStyle = DensityStyle.Normal;
    }

    [Test]
    [Arguments(DensityStyle.Normal)]
    [Arguments(DensityStyle.Compact)]
    public async Task CalendarDatePicker_TallerFont_HasTheHeightOfATextBox(DensityStyle density)
    {
        // Arrange
        var theme = ThemeLookup.FindTheme(Application.Current!);
        var textBox = new TextBox
        {
            Text = "Text",
            FontSize = 20
        };

        var picker = new CalendarDatePicker
        {
            SelectedDate = new DateTime(2026, 3, 14),
            FontSize = 20
        };

        var window = new Window
        {
            Content = new StackPanel
            {
                Children = { textBox, picker }
            }
        };

        theme.DensityStyle = density;

        // Act
        window.Show();
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(textBox.Bounds.Height).IsGreaterThan(textBox.MinHeight).Because("the line of the larger font is taller than the minimum height of the density");
            await Assert.That(picker.Bounds.Height).IsEqualTo(textBox.Bounds.Height);
        }

        window.Close();
        theme.DensityStyle = DensityStyle.Normal;
    }

    [Test]
    [Arguments(DensityStyle.Normal, 40d)]
    [Arguments(DensityStyle.Compact, 24d)]
    public async Task ListBoxItem_EachDensity_TakesTheMinimumHeightOfTheDensity(DensityStyle density, double expectedHeight)
    {
        // Arrange
        var theme = ThemeLookup.FindTheme(Application.Current!);
        var item = new ListBoxItem
        {
            Content = "Item"
        };

        var window = new Window
        {
            Content = new StackPanel
            {
                Children =
                {
                    new ListBox
                    {
                        Items = { item }
                    }
                }
            }
        };

        theme.DensityStyle = density;

        // Act
        window.Show();
        Dispatcher.UIThread.RunJobs();

        // Assert
        await Assert.That(item.Bounds.Height).IsEqualTo(expectedHeight);

        window.Close();
        theme.DensityStyle = DensityStyle.Normal;
    }

    [Test]
    [Arguments(DensityStyle.Normal, 28d)]
    [Arguments(DensityStyle.Compact, 24d)]
    public async Task TreeViewItem_EachDensity_TakesTheItemHeightOfTheDensity(DensityStyle density, double expectedHeight)
    {
        // Arrange
        var theme = ThemeLookup.FindTheme(Application.Current!);
        var (window, item) = CreateTreeViewWindow();
        theme.DensityStyle = density;

        // Act
        window.Show();
        Dispatcher.UIThread.RunJobs();

        // Assert
        await Assert.That(FindTreeViewItemLayoutRoot(item).Bounds.Height).IsEqualTo(expectedHeight);

        window.Close();
        theme.DensityStyle = DensityStyle.Normal;
    }

    [Test]
    [Arguments(DensityStyle.Normal, 15d)]
    [Arguments(DensityStyle.Compact, 8d)]
    public async Task MenuItem_InAFlyout_InsetsTheHeaderByTheSidePaddingOfTheDensity(DensityStyle density, double expectedInset)
    {
        // Arrange
        var theme = ThemeLookup.FindTheme(Application.Current!);
        var item = new MenuItem
        {
            Header = "Item"
        };

        var window = new Window
        {
            Content = new MenuFlyoutPresenter
            {
                Items = { item }
            }
        };

        theme.DensityStyle = density;

        // Act
        window.Show();
        Dispatcher.UIThread.RunJobs();

        // Assert
        var header = item.GetVisualDescendants().OfType<ContentPresenter>().First(presenter => presenter.Name == "PART_HeaderPresenter");
        await Assert.That(header.TranslatePoint(default, item)!.Value.X).IsEqualTo(expectedInset)
            .Because("the header starts after the 4-pixel item margin and the left padding of the density, 11 pixels in the normal density and 4 in the compact one");

        window.Close();
        theme.DensityStyle = DensityStyle.Normal;
    }

    [Test]
    [Arguments(DensityStyle.Normal)]
    [Arguments(DensityStyle.Compact)]
    public async Task ControlContentFontSize_EachDensity_Is13(DensityStyle density)
    {
        // Arrange
        var theme = ThemeLookup.FindTheme(Application.Current!);
        var text = new TextBlock
        {
            Text = "Body"
        };

        var window = new Window
        {
            Content = text
        };

        theme.DensityStyle = density;

        // Act
        window.Show();
        Dispatcher.UIThread.RunJobs();

        // Assert
        await Assert.That(text.FontSize).IsEqualTo(13d);

        window.Close();
        theme.DensityStyle = DensityStyle.Normal;
    }

    [Test]
    [Arguments(DensityStyle.Normal)]
    [Arguments(DensityStyle.Compact)]
    public async Task TextBoxBorder_Focused_DrawsTheBottomLineWithoutMovingTheText(DensityStyle density)
    {
        // Arrange
        var theme = ThemeLookup.FindTheme(Application.Current!);
        var textBox = new TextBox
        {
            Text = "Text"
        };

        var window = new Window
        {
            Content = new StackPanel
            {
                Children = { textBox }
            }
        };

        theme.DensityStyle = density;
        window.Show();
        Dispatcher.UIThread.RunJobs();

        var border = textBox.GetVisualDescendants().OfType<Border>().First(element => element.Name == "PART_BorderElement");
        var (restLineTop, _) = FindTextLine(textBox);
        var restHeight = textBox.Bounds.Height;

        // Act
        textBox.Focus();
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(border.BorderThickness).IsEqualTo(new Thickness(1, 1, 1, 2));
            await Assert.That(FindTextLine(textBox).Top).IsEqualTo(restLineTop).Because("the thicker bottom line draws on the background border, outside the layout of the text");
            await Assert.That(textBox.Bounds.Height).IsEqualTo(restHeight);
        }

        window.Close();
        theme.DensityStyle = DensityStyle.Normal;
    }

    private static (double Top, double Height) FindTextLine(Control control)
    {
        var (textVisual, layout) = control.GetVisualDescendants()
            .Select(visual => (Visual: visual, Layout: visual switch
            {
                TextPresenter presenter => presenter.TextLayout,
                TextBlock textBlock when !string.IsNullOrEmpty(textBlock.Text) => textBlock.TextLayout,
                _ => null
            }))
            .First(candidate => candidate.Layout is not null && candidate.Visual.IsEffectivelyVisible);

        return (textVisual.TranslatePoint(default, control)!.Value.Y, layout!.TextLines[0].Height);
    }

    private static (Window Window, TreeViewItem Item) CreateTreeViewWindow()
    {
        var item = new TreeViewItem
        {
            Header = "Guides",
            Items = { new TreeViewItem { Header = "Layout" } }
        };

        var window = new Window
        {
            Content = new TreeView
            {
                Items = { item }
            }
        };

        return (window, item);
    }

    private static Border FindTreeViewItemLayoutRoot(TreeViewItem item)
    {
        return item.GetVisualDescendants().OfType<Border>().First(border => border.Name == "PART_LayoutRoot");
    }

    private static Control CreateControl(string controlName)
    {
        return controlName switch
        {
            nameof(TextBox) => new TextBox { Text = "Text" },
            "FocusedTextBoxWithClearButton" => new TextBox { Text = "Text", Classes = { "clearButton" } },
            nameof(ComboBox) => new ComboBox { ItemsSource = new[] { "Item" }, SelectedIndex = 0 },
            "ComboBoxWithPlaceholder" => new ComboBox { ItemsSource = new[] { "Item" }, PlaceholderText = "Placeholder" },
            "EditableComboBox" => new ComboBox { ItemsSource = new[] { "Item" }, IsEditable = true, Text = "Item" },
            nameof(NumericUpDown) => new NumericUpDown { Value = 1 },
            nameof(CalendarDatePicker) => new CalendarDatePicker { SelectedDate = new DateTime(2026, 3, 14) },
            nameof(Button) => new Button { Content = "Button" },
            nameof(DropDownButton) => new DropDownButton { Content = "Button" },
            nameof(SplitButton) => new SplitButton { Content = "Button" },
            nameof(CheckBox) => new CheckBox { Content = "Check" },
            nameof(RadioButton) => new RadioButton { Content = "Radio" },
            _ => throw new ArgumentOutOfRangeException(nameof(controlName), controlName, message: null)
        };
    }

    private static Control CreateTextControl(string controlName)
    {
        return controlName switch
        {
            "Button" => new Button { Content = "Text" },
            "TextBox" => new TextBox { Text = "Text" },
            "ComboBox" => new ComboBox { Items = { "Text" }, SelectedIndex = 0 },
            "PlaceholderComboBox" => new ComboBox { PlaceholderText = "Text" },
            "EditableComboBox" => new ComboBox { IsEditable = true, Text = "Text" },
            "CheckBox" => new CheckBox { Content = "Text" },
            "RadioButton" => new RadioButton { Content = "Text" },
            "DatePicker" => new DatePicker { SelectedDate = new DateTimeOffset(2026, 3, 14, 0, 0, 0, TimeSpan.Zero) },
            "TimePicker" => new TimePicker { SelectedTime = new TimeSpan(9, 30, 0) },
            "TreeViewItem" => new TreeViewItem { Header = "Text" },
            _ => throw new ArgumentOutOfRangeException(nameof(controlName), controlName, message: null)
        };
    }
}
