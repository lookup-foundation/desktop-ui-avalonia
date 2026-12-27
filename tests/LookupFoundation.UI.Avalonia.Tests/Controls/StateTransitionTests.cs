using Avalonia.Animation;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.VisualTree;
using LookupFoundation.UI.Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Tests.Theme;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Controls;

[TestExecutor<HeadlessTestExecutor>]
public sealed class StateTransitionTests
{
    /// <summary>
    ///     The progress of each frame that the test samples between the two ends.
    /// </summary>
    private static readonly double[] FrameProgress = [0.1, 0.2, 0.3, 0.4, 0.5, 0.6, 0.7, 0.8, 0.9];

    [Test]
    [MethodDataSource(nameof(StatePairs))]
    public async Task BrushTransition_StateChange_StaysBetweenTheTwoEndsOverTheSurface(string variantName, string fromKey, string toKey)
    {
        // Arrange
        using var colors = ThemeColors.Open(variantName == "Dark" ? ThemeVariant.Dark : ThemeVariant.Light);
        var surface = colors.Page;
        var from = colors.Resolve(fromKey);
        var to = colors.Resolve(toKey);
        var easing = new ControlledEasing();
        var border = new Border
        {
            Width = 40,
            Height = 20,
            Background = from,
            Transitions = [new BrushTransition { Property = Border.BackgroundProperty, Duration = ControlledEasing.Duration, Easing = easing }]
        };

        colors.Show(border);
        var fromColor = ThemeColors.Paint(from, surface);
        var toColor = ThemeColors.Paint(to, surface);

        // Act
        border.Background = to;
        var frames = SampleFrames(border, easing).Select(frame => ThemeColors.Paint(frame, surface)).ToArray();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(frames[^1]).IsNotEqualTo(frames[0]).Because("the transition moves from one end toward the other over its frames");
            await Assert.That(frames).All(frame => IsBetween(frame, fromColor, toColor))
                .Because($"every frame from {fromColor} to {toColor} stays between the two ends, without a flash");
        }
    }

    [Test]
    public async Task Transitions_TemplatesOfTheLibrary_UseTheStockBrushTransition()
    {
        // Arrange
        var card = new SettingsCard { Header = "Clickable card", IsClickEnabled = true };
        var segmented = new Segmented { ItemsSource = new[] { "Day", "Week" } };
        var expander = new SettingsExpander { Header = "Expander", Items = { new SettingsCard { Header = "Nested", IsClickEnabled = true } }, IsExpanded = true };
        using var window = ControlWindow.Show(new StackPanel { Width = 520, Children = { segmented, card, expander } }, width: 600, height: 400);

        // Act
        var transitions = window.Window.GetVisualDescendants()
            .OfType<Animatable>()
            .SelectMany(visual => visual.Transitions ?? [])
            .OfType<TransitionBase>()
            .Where(transition => transition.Property == Border.BackgroundProperty)
            .ToArray();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(transitions).IsNotEmpty();
            await Assert.That(transitions).All(transition => transition.GetType() == typeof(BrushTransition));
        }
    }

    public static IEnumerable<Func<(string VariantName, string FromKey, string ToKey)>> StatePairs()
    {
        (string From, string To)[] pairs =
        [
            ("SegmentedItemBackground", "SegmentedItemBackgroundPointerOver"),
            ("SegmentedItemBackgroundPointerOver", "SegmentedItemBackgroundPressed"),
            ("SegmentedItemBackgroundPressed", "SegmentedItemBackground"),
            ("SegmentedItemBackground", "SegmentedItemBackgroundSelected"),
            ("SegmentedItemBackgroundSelected", "SegmentedItemBackground"),
            ("SettingsCardBackground", "SettingsCardBackgroundPointerOver"),
            ("SettingsCardBackgroundPointerOver", "SettingsCardBackgroundPressed"),
            ("SettingsCardBackgroundPressed", "SettingsCardBackgroundPointerOver"),
            ("SettingsCardBackgroundPointerOver", "SettingsCardBackground"),
            ("ToggleButtonBackground", "ToggleButtonBackgroundPointerOver"),
            ("ToggleButtonBackgroundPointerOver", "ToggleButtonBackgroundPressed"),
            ("ToggleButtonBackgroundPressed", "ToggleButtonBackgroundPointerOver"),
            ("ComboBoxBackground", "ComboBoxBackgroundPointerOver"),
            ("ComboBoxBackgroundPointerOver", "ComboBoxBackgroundPressed"),
            ("TreeViewItemBackground", "TreeViewItemBackgroundPointerOver"),
            ("TreeViewItemBackgroundPointerOver", "TreeViewItemBackgroundPressed"),
            ("TreeViewItemBackgroundSelected", "TreeViewItemBackgroundSelectedPointerOver"),
            ("TreeViewItemBackgroundSelected", "TreeViewItemBackground"),
            ("HyperlinkButtonBackground", "HyperlinkButtonBackgroundPointerOver")
        ];

        foreach (var variant in new[] { "Light", "Dark" })
        {
            foreach (var (from, to) in pairs)
            {
                yield return () => (variant, from, to);
            }
        }
    }

    /// <summary>
    ///     Renders a frame of the running transition at each progress of <see cref="FrameProgress" /> and collects the background of each frame.
    /// </summary>
    private static List<ISolidColorBrush> SampleFrames(Border border, ControlledEasing easing)
    {
        var frames = new List<ISolidColorBrush>();
        foreach (var progress in FrameProgress)
        {
            easing.RenderFrame(border, progress);
            frames.Add((ISolidColorBrush)border.Background!);
        }

        return frames;
    }

    private static bool IsBetween(Color frame, Color first, Color second)
    {
        return IsChannelBetween(frame.R, first.R, second.R) && IsChannelBetween(frame.G, first.G, second.G) && IsChannelBetween(frame.B, first.B, second.B);

        static bool IsChannelBetween(byte value, byte first, byte second)
        {
            return value >= Math.Min(first, second) - 1 && value <= Math.Max(first, second) + 1;
        }
    }
}
