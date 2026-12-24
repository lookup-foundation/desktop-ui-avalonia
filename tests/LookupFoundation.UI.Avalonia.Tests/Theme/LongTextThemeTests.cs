using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.VisualTree;
using LookupFoundation.UI.Avalonia.Icons;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Theme;

[TestExecutor<HeadlessTestExecutor>]
public sealed class LongTextThemeTests
{
    private const string LongText = "Download the quarterly report of the design team";
    private const string OverflowCommandBarButton = "CommandBarButton in overflow";
    private const string OverflowCommandBarToggleButton = "CommandBarToggleButton in overflow";

    [Test]
    [Arguments(nameof(Button))]
    [Arguments(nameof(ToggleButton))]
    [Arguments(nameof(RepeatButton))]
    [Arguments(nameof(HyperlinkButton))]
    [Arguments(nameof(DropDownButton))]
    [Arguments(nameof(SplitButton))]
    [Arguments(nameof(ComboBox))]
    [Arguments(nameof(ListBoxItem))]
    [Arguments(nameof(TabItem))]
    [Arguments(nameof(TabStripItem))]
    [Arguments(nameof(MenuItem))]
    [Arguments(nameof(Label))]
    [Arguments(nameof(Expander))]
    [Arguments(OverflowCommandBarButton)]
    [Arguments(OverflowCommandBarToggleButton)]
    public async Task Text_LongerThanTheControl_EndsInAnEllipsisOnOneLine(string kindName)
    {
        // Arrange
        var control = CreateControl(kindName);

        // Act
        using var window = ControlWindow.Show(control);

        // Assert
        var text = FindText(control);
        using (Assert.Multiple())
        {
            await Assert.That(text.TextLayout.TextLines.Count).IsEqualTo(1);
            await Assert.That(text.TextLayout.TextLines[0].HasCollapsed).IsTrue().Because("the text ends in an ellipsis");
            await Assert.That(text.TextLayout.Width).IsLessThanOrEqualTo(text.Bounds.Width).Because("the text draws nothing past its own bounds");
            await Assert.That(BoundsIn(text, control).Right).IsLessThanOrEqualTo(control.Bounds.Width);
        }
    }

    [Test]
    [Arguments(nameof(DropDownButton), "DropDownGlyph")]
    [Arguments(nameof(SplitButton), "PART_SecondaryButton")]
    [Arguments(nameof(ComboBox), "DropDownGlyph")]
    [Arguments(nameof(MenuItem), "PART_InputGestureText")]
    [Arguments(nameof(Expander), "ExpandCollapseChevronBorder")]
    public async Task Glyph_ControlWithALongText_StaysAfterTheTextInsideTheControl(string kindName, string glyphName)
    {
        // Arrange
        var control = CreateControl(kindName);

        // Act
        using var window = ControlWindow.Show(control);

        // Assert
        var text = BoundsIn(FindText(control), control);
        var glyph = BoundsIn(FindPart<Control>(control, glyphName), control);
        using (Assert.Multiple())
        {
            await Assert.That(glyph.Width).IsGreaterThan(0d);
            await Assert.That(glyph.Left).IsGreaterThanOrEqualTo(text.Right);
            await Assert.That(glyph.Right).IsLessThanOrEqualTo(control.Bounds.Width);
        }
    }

    [Test]
    [Arguments(OverflowCommandBarButton)]
    [Arguments(OverflowCommandBarToggleButton)]
    public async Task Icon_OverflowCommandWithALongLabel_StaysBeforeTheLabel(string kindName)
    {
        // Arrange
        var control = CreateControl(kindName);

        // Act
        using var window = ControlWindow.Show(control);

        // Assert
        var icon = BoundsIn(FindPart<Viewbox>(control, "ContentViewbox"), control);
        var label = BoundsIn(FindText(control), control);
        using (Assert.Multiple())
        {
            await Assert.That(icon.Size).IsEqualTo(new Size(16, 16));
            await Assert.That(label.Left - icon.Right).IsEqualTo(12d).Because("the label is 12 pixels after the icon");
        }
    }

    [Test]
    [Arguments(nameof(CommandBarButton))]
    [Arguments(nameof(CommandBarToggleButton))]
    public async Task Layout_CompactCommand_TakesTheHeightOfTheIcon(string kindName)
    {
        // Arrange
        Control control = kindName == nameof(CommandBarButton)
            ? new CommandBarButton { Label = "Share", Icon = new SymbolIcon { Symbol = Symbol.Share }, IsCompact = true }
            : new CommandBarToggleButton { Label = "Share", Icon = new SymbolIcon { Symbol = Symbol.Share }, IsCompact = true };

        // Act
        using var window = ControlWindow.Show(control);

        // Assert
        var layoutRoot = FindPart<Control>(control, "PART_LayoutRoot");
        var icon = FindPart<Viewbox>(control, "ContentViewbox");
        await Assert.That(layoutRoot.Bounds.Height).IsEqualTo(icon.Bounds.Height).Because("a compact command hides its label and the space before it");
    }

    [Test]
    public async Task Header_LongerThanTheToggleSwitch_WrapsInsideTheControl()
    {
        // Arrange
        var toggleSwitch = new ToggleSwitch { MaxWidth = 160, Content = LongText };

        // Act
        using var window = ControlWindow.Show(toggleSwitch);

        // Assert
        var header = FindText(toggleSwitch);
        using (Assert.Multiple())
        {
            await Assert.That(header.TextLayout.TextLines.Count).IsGreaterThan(1);
            await Assert.That(header.TextLayout.TextLines.Any(line => line.HasCollapsed)).IsFalse().Because("the header shows every word");
            await Assert.That(header.TextLayout.Width).IsLessThanOrEqualTo(header.Bounds.Width);
            await Assert.That(BoundsIn(header, toggleSwitch).Right).IsLessThanOrEqualTo(toggleSwitch.Bounds.Width);
        }
    }

    private static Control CreateControl(string kindName)
    {
        return kindName switch
        {
            nameof(Button) => new Button { MaxWidth = 160, Content = LongText },
            nameof(ToggleButton) => new ToggleButton { MaxWidth = 160, Content = LongText },
            nameof(RepeatButton) => new RepeatButton { MaxWidth = 160, Content = LongText },
            nameof(HyperlinkButton) => new HyperlinkButton { MaxWidth = 160, Content = LongText },
            nameof(DropDownButton) => new DropDownButton { MaxWidth = 160, Content = LongText },
            nameof(SplitButton) => new SplitButton { MaxWidth = 160, Content = LongText },
            nameof(ComboBox) => new ComboBox { Width = 160, Items = { new ComboBoxItem { Content = LongText } }, SelectedIndex = 0 },
            nameof(ListBoxItem) => new ListBoxItem { Width = 160, Content = LongText },
            nameof(TabItem) => new TabItem { MaxWidth = 160, Header = LongText },
            nameof(TabStripItem) => new TabStripItem { MaxWidth = 160, Content = LongText },
            nameof(MenuItem) => new MenuItem { MaxWidth = 200, Header = LongText, InputGesture = new KeyGesture(Key.E, KeyModifiers.Control) },
            nameof(Label) => new Label { MaxWidth = 160, Content = LongText },
            nameof(Expander) => new Expander { Width = 200, Header = LongText },
            OverflowCommandBarButton => new CommandBarButton
            {
                Width = 160,
                Label = LongText,
                Icon = new SymbolIcon { Symbol = Symbol.Share },
                LabelPosition = CommandBarDefaultLabelPosition.Right,
                IsInOverflow = true
            },
            OverflowCommandBarToggleButton => new CommandBarToggleButton
            {
                Width = 160,
                Label = LongText,
                Icon = new SymbolIcon { Symbol = Symbol.Share },
                LabelPosition = CommandBarDefaultLabelPosition.Right,
                IsInOverflow = true
            },
            _ => throw new ArgumentOutOfRangeException(nameof(kindName), kindName, "The test creates no control of this kind")
        };
    }

    private static TextBlock FindText(Control control)
    {
        return control.GetVisualDescendants().OfType<TextBlock>().Single(text => text.Text == LongText);
    }

    private static T FindPart<T>(Control control, string name) where T : Control
    {
        return control.GetVisualDescendants().OfType<T>().Single(part => part.Name == name);
    }

    private static Rect BoundsIn(Visual visual, Visual ancestor)
    {
        return new Rect(visual.TranslatePoint(point: default, ancestor)!.Value, visual.Bounds.Size);
    }
}
