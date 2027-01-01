using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
using CommunityToolkit.Mvvm.Input;
using LookupFoundation.UI.Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Icons;
using LookupFoundation.UI.Avalonia.Inspection;
using LookupFoundation.UI.Avalonia.Tests.Theme;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Inspection;

[TestExecutor<HeadlessTestExecutor>]
internal sealed class ValueTemplatesTests
{
    /// <summary>
    ///     The height of a table row in the compact density.
    /// </summary>
    private const double CompactRowHeight = 24;

    [Test]
    [MethodDataSource(nameof(GetVisibleTexts))]
    public async Task Content_EachType_ShowsItsTextWithoutATooltip(FormattedValue value, string expectedText)
    {
        // Arrange
        var control = CreateControl(value);

        // Act
        using var window = ControlWindow.Show(control);

        // Assert
        await Assert.That(ReadVisibleText(control)).IsEqualTo(expectedText);
    }

    [Test]
    [Arguments(1000, 1000)]
    [Arguments(1001, 1001)]
    [Arguments(1_000_000, 1001)]
    public async Task Content_LongLine_ShowsItsStart(int length, int expectedLength)
    {
        // Arrange
        var text = new string('a', length);
        var control = CreateControl(new TextValue(text));

        // Act
        using var window = ControlWindow.Show(control);

        // Assert
        var textBlock = FindAll<TextBlock>(control).Single();
        using (Assert.Multiple())
        {
            await Assert.That(textBlock.Text!.Length).IsEqualTo(expectedLength);
            await Assert.That(textBlock.Text.EndsWith('…')).IsEqualTo(length > 1000);
            await Assert.That(ToolTip.GetTip(textBlock)).IsEqualTo(text);
        }
    }

    [Test]
    [Arguments("First\nSecond", "+1 line", "+1 Zeile")]
    [Arguments("First\nSecond\nThird", "+2 lines", "+2 Zeilen")]
    public async Task Content_SeveralLines_ShowsTheirNumberInTheLanguageOfTheApplication(string text, string expectedText, string expectedTranslation)
    {
        // Arrange
        var control = CreateControl(new TextValue(text));
        using var window = ControlWindow.Show(control);
        var defaultText = ReadVisibleText(control);

        // Act
        Application.Current!.Resources["TextValueOneHiddenLineFormat"] = "+{0} Zeile";
        Application.Current.Resources["TextValueHiddenLinesFormat"] = "+{0} Zeilen";
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(defaultText).IsEqualTo($"{expectedText} First");
            await Assert.That(ReadVisibleText(control)).IsEqualTo($"{expectedTranslation} First");
        }
    }

    [Test]
    public async Task Content_ThousandsOfLines_SeparatesTheThousands()
    {
        // Arrange
        var control = CreateControl(new TextValue($"First{new string('\n', 1500)}"));

        // Act
        using var window = ControlWindow.Show(control);

        // Assert
        await Assert.That(ReadVisibleText(control)).IsEqualTo($"+{1500:N0} lines First");
    }

    [Test]
    public async Task Content_MissingValue_HasTheLookOfItsKind()
    {
        // Arrange
        var missingObject = CreateControl(new NullValue());
        var missingText = CreateControl(new NullValue(NullValueKind.Text));
        var missingColor = CreateControl(new NullValue(NullValueKind.Color));

        // Act
        using var window = ControlWindow.Show(new StackPanel { Children = { missingObject, missingText, missingColor } });

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(FindAll<Badge>(missingObject)).Count().IsEqualTo(1);
            await Assert.That(FindAll<Badge>(missingText)).IsEmpty();
            await Assert.That(FindAll<ColorSwatch>(missingColor).Single().Color).IsNull();
        }
    }

    [Test]
    [Arguments("Light")]
    [Arguments("Dark")]
    public async Task Content_Quantity_DrawsTheUnitInTheSecondaryColor(string variantName)
    {
        // Arrange
        var control = CreateControl(new QuantityValue { Number = "5000", Unit = "mm" });

        // Act
        using var window = ControlWindow.Show(control);
        SetVariant(window, variantName);

        // Assert
        var runs = FindAll<TextBlock>(control).Single().Inlines!.OfType<Run>().ToList();
        using (Assert.Multiple())
        {
            await Assert.That(runs[0].Foreground).IsEqualTo(window.Window.Foreground);
            await Assert.That(runs[1].Foreground).IsEqualTo(FindBrush(control, "TextFillColorSecondaryBrush"));
        }
    }

    [Test]
    [MethodDataSource(nameof(GetNumbers))]
    public async Task Content_NumbersInANarrowCell_EndsWithAnEllipsisAndATooltip(FormattedValue value)
    {
        // Arrange
        var control = CreateControl(value);
        using var window = ControlWindow.Show(control);
        var textBlock = FindAll<TextBlock>(control).Single();
        var completeWidth = textBlock.Bounds.Width;

        // Act
        control.Width = completeWidth - 1;
        Dispatcher.UIThread.RunJobs();
        ToolTip.SetIsOpen(textBlock, value: true);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(textBlock.TextLayout.TextLines.Single().HasCollapsed).IsTrue();
            await Assert.That(textBlock.TextLayout.Width).IsLessThan(completeWidth);
            await Assert.That(ToolTip.GetIsOpen(textBlock)).IsTrue();
            await Assert.That(ToolTip.GetTip(textBlock)).IsEqualTo(value.Text);
        }
    }

    [Test]
    [MethodDataSource(nameof(GetNumbers))]
    public async Task Content_CompleteNumbers_OpenNoTooltip(FormattedValue value)
    {
        // Arrange
        var control = CreateControl(value);
        using var window = ControlWindow.Show(control);
        var textBlock = FindAll<TextBlock>(control).Single();

        // Act
        ToolTip.SetIsOpen(textBlock, value: true);

        // Assert
        await Assert.That(ToolTip.GetIsOpen(textBlock)).IsFalse();
    }

    [Test]
    public async Task Content_Error_ShowsTheMessageInTheTooltip()
    {
        // Arrange
        var control = CreateControl(new ErrorValue { Type = "InvalidOperationException", Message = "The door is open." });

        // Act
        using var window = ControlWindow.Show(control);

        // Assert
        await Assert.That(ToolTip.GetTip(FindAll<Badge>(control).Single())).IsEqualTo("The door is open.");
    }

    [Test]
    public async Task Command_ClickAndEnterOnALink_OpensTheObject()
    {
        // Arrange
        var openCount = 0;
        var control = CreateControl(new LinkValue { Name = "Entrance door", Detail = "Product", Command = new RelayCommand(() => openCount++) });
        using var window = ControlWindow.Show(control);
        var link = FindAll<Button>(control).Single();

        // Act
        window.Click(link);
        link.Focus(NavigationMethod.Tab);
        window.Press(Key.Enter);

        // Assert
        await Assert.That(openCount).IsEqualTo(2);
    }

    [Test]
    public async Task Command_PointerOverAndPressed_ChangesTheLink()
    {
        // Arrange
        var control = CreateControl(new LinkValue { Name = "Entrance door", Command = new RelayCommand(() => { }) });
        using var window = ControlWindow.Show(control);
        var link = FindAll<Button>(control).Single();
        var center = link.GetBoundsIn(window.Window).Center;

        // Act
        var restBackground = link.Background;
        window.Window.MouseMove(center);
        Dispatcher.UIThread.RunJobs();
        var pointerOverBackground = link.Background;
        window.Window.MouseDown(center, MouseButton.Left);
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(restBackground).IsEqualTo(FindBrush(control, "BadgeBackground"));
            await Assert.That(pointerOverBackground).IsEqualTo(FindBrush(control, "ControlAltFillColorQuarternaryBrush"));
            await Assert.That(link.Foreground).IsEqualTo(FindBrush(control, "TextFillColorSecondaryBrush"));
        }
    }

    [Test]
    public async Task Command_DisabledCommand_DisablesTheLink()
    {
        // Arrange
        var control = CreateControl(new LinkValue { Name = "Entrance door", Command = new RelayCommand(() => { }, () => false) });

        // Act
        using var window = ControlWindow.Show(control);

        // Assert
        var link = FindAll<Button>(control).Single();
        using (Assert.Multiple())
        {
            await Assert.That(link.IsEffectivelyEnabled).IsFalse();
            await Assert.That(link.Foreground).IsEqualTo(FindBrush(control, "TextFillColorDisabledBrush"));
        }
    }

    [Test]
    [Arguments(1d)]
    [Arguments(1.5)]
    [Arguments(2d)]
    public async Task Content_EachType_FitsACompactRow(double scaling)
    {
        // Arrange
        var controls = GetVisibleTexts().Select(create => CreateControl(create().Item1)).ToList();
        var panel = new StackPanel { Width = 160 };
        panel.Children.AddRange(controls);

        // Act
        using var window = ControlWindow.Show(panel, height: 600, scaling: scaling);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(controls.Select(control => control.Bounds.Height)).All().Satisfy(height => height.IsLessThanOrEqualTo(CompactRowHeight));
            await Assert.That(controls.SelectMany(FindAll<TextBlock>).Select(text => text.TranslatePoint(new Point(text.Bounds.Width, y: 0), panel)!.Value.X)).All().Satisfy(right => right.IsLessThanOrEqualTo(panel.Width));
        }
    }

    [Test]
    public async Task Content_AnotherTypeAndBack_ReusesTheView()
    {
        // Arrange
        var control = CreateControl(new QuantityValue { Number = "900", Unit = "mm" });
        using var window = ControlWindow.Show(control);
        var firstView = FindAll<TextBlock>(control)[0];

        // Act
        control.Content = new ErrorValue { Type = "InvalidOperationException", Message = "The door is open." };
        Dispatcher.UIThread.RunJobs();
        var errorText = ReadVisibleText(control);
        control.Content = new QuantityValue { Number = "42", Unit = "kg" };
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(errorText).IsEqualTo("InvalidOperationException");
            await Assert.That(ReadVisibleText(control)).IsEqualTo("42 kg");
            await Assert.That(FindAll<TextBlock>(control)[0]).IsSameReferenceAs(firstView);
        }
    }

    [Test]
    public async Task Content_AnotherTypeAfterALink_ReleasesTheOpenedObject()
    {
        // Arrange
        var control = CreateControl(value: null);
        using var window = ControlWindow.Show(control);
        var openedObject = ShowLink(control);

        // Act
        control.Content = new QuantityValue { Number = "900", Unit = "mm" };
        Dispatcher.UIThread.RunJobs();
        for (var attempt = 0; attempt < 10 && openedObject.IsAlive; attempt++)
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
            Dispatcher.UIThread.RunJobs();
        }

        // Assert
        await Assert.That(openedObject.IsAlive).IsFalse();
    }

    [Test]
    public async Task Match_ValueOfTheApplication_SelectsTheTemplateOfTheApplication()
    {
        // Arrange
        var templates = new ValueTemplates();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(templates.Match(new QuantityValue { Number = "900", Unit = "mm" })).IsTrue();
            await Assert.That(templates.Match(new ApplicationValue())).IsFalse();
            await Assert.That(templates.Match("900 mm")).IsFalse();
        }
    }

    public static IEnumerable<Func<FormattedValue>> GetNumbers()
    {
        yield return () => new QuantityValue { Number = "5000.25", Unit = "mm" };
        yield return () => new VectorValue { X = "0.3420201433", Y = "-0.9396926208", Z = "0" };
    }

    public static IEnumerable<Func<(FormattedValue, string)>> GetVisibleTexts()
    {
        yield return () => (new QuantityValue { Number = "5000", Unit = "mm" }, "5000 mm");
        yield return () => (new VectorValue { X = "0", Y = "-1", Z = "0" }, "X 0   Y -1   Z 0");
        yield return () => (new NullValue(), "null");
        yield return () => (new NullValue(NullValueKind.Text), "null");
        yield return () => (new NullValue(NullValueKind.Color), "null");
        yield return () => (new ErrorValue { Type = "InvalidOperationException", Message = "The door is open." }, "InvalidOperationException");
        yield return () => (new LinkValue { Name = "Entrance door", Detail = "Product", Command = new RelayCommand(() => { }) }, "Entrance door Product");
        yield return () => (new TextValue("The entrance door of the ground floor"), "The entrance door of the ground floor");
        yield return () => (new TextValue(string.Empty), "\"\"");
        yield return () => (new TextValue("The entrance door of the ground floor\nSecond\nThird"), "+2 lines The entrance door of the ground floor");
        yield return () => (new PathValue("/srv/shared/projects/house/door.pdf"), "/srv/shared/projects/house/door.pdf");
        yield return () => (new ColorValue(Colors.DodgerBlue), "#1E90FF");
        yield return () => (new StateValue { State = "Not evaluated" }, "Not evaluated");
    }

    private static ContentControl CreateControl(FormattedValue? value)
    {
        return new ContentControl
        {
            DataTemplates = { new ValueTemplates() },
            Content = value
        };
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference ShowLink(ContentControl control)
    {
        var openedObject = new object();
        control.Content = new LinkValue { Name = "Entrance door", Command = new RelayCommand<object>(_ => GC.KeepAlive(openedObject)) };
        Dispatcher.UIThread.RunJobs();

        return new WeakReference(openedObject);
    }

    private static string ReadVisibleText(ContentControl control)
    {
        return string.Join(separator: ' ', FindAll<TextBlock>(control).Where(textBlock => textBlock.FindAncestorOfType<SymbolIcon>() is null).Select(ReadText).Where(text => text.Length > 0));
    }

    private static string ReadText(TextBlock textBlock)
    {
        return textBlock.Inlines is { Count: > 0 } inlines ? string.Concat(inlines.OfType<Run>().Select(run => run.Text)) : textBlock.Text ?? string.Empty;
    }

    private static List<T> FindAll<T>(Control control) where T : Visual
    {
        return [.. control.GetVisualDescendants().OfType<T>().Where(visual => visual.IsEffectivelyVisible)];
    }

    private static IBrush FindBrush(Control control, string key)
    {
        return (IBrush)control.FindResource(control.ActualThemeVariant, key)!;
    }

    private static void SetVariant(ControlWindow window, string variantName)
    {
        window.Window.RequestedThemeVariant = ThemeVariant.Parse(variantName);
        Dispatcher.UIThread.RunJobs();
    }

    private sealed record ApplicationValue : FormattedValue
    {
        public override string Text => string.Empty;
    }
}
