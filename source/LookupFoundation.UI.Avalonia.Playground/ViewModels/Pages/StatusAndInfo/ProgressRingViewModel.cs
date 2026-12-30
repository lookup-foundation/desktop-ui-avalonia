using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LookupFoundation.UI.Avalonia.Playground.Markup;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.StatusAndInfo;

/// <summary>
///     Represents the view model of the progress ring page: the options of the progress ring, the save command of the button, and the XAML they produce.
/// </summary>
[UsedImplicitly]
public sealed partial class ProgressRingViewModel : ObservableObject
{
    /// <summary>
    ///     The XAML of the save button: a ring of the smallest size before the text, visible while the command runs.
    /// </summary>
    public const string SaveXaml = """
                                   <Button Classes="accent" Command="{Binding SaveCommand}">
                                       <StackPanel Orientation="Horizontal" Spacing="8">
                                           <ui:ProgressRing
                                               Width="16"
                                               Height="16"
                                               IsVisible="{Binding SaveCommand.IsRunning}" />
                                           <TextBlock Text="Save" />
                                       </StackPanel>
                                   </Button>
                                   """;

    /// <summary>
    ///     The default width and height of a progress ring.
    /// </summary>
    /// <remarks>
    ///     The example starts with this size.
    ///     The XAML omits it.
    /// </remarks>
    private const int DefaultSize = 32;

    /// <summary>
    ///     The time the save command of the button runs.
    /// </summary>
    private static readonly TimeSpan SaveDuration = TimeSpan.FromSeconds(3);

    /// <summary>
    ///     Gets the sizes the example offers: the smallest size of the theme, the default size, and a large size.
    /// </summary>
    public IReadOnlyList<int> Sizes { get; } = [16, DefaultSize, 64];

    /// <summary>
    ///     Gets or sets a value indicating whether the ring spins without a value.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    public partial bool IsIndeterminate { get; set; } = true;

    /// <summary>
    ///     Gets or sets a value indicating whether the ring is drawn.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    public partial bool IsActive { get; set; } = true;

    /// <summary>
    ///     Gets or sets the value of the ring, from 0 to 100.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    public partial double Value { get; set; } = 40;

    /// <summary>
    ///     Gets or sets the width and height of the ring.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    public partial int Size { get; set; } = DefaultSize;

    /// <summary>
    ///     Gets or sets a value indicating whether the ring draws a track under its arc.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    public partial bool HasTrack { get; set; }

    /// <summary>
    ///     Gets the XAML of the ring with the current options.
    /// </summary>
    /// <remarks>The XAML omits the value of an indeterminate ring.</remarks>
    public string Xaml => XamlSnippet.WriteElement("ui:ProgressRing",
    [
        XamlSnippet.Attribute("Width", Size, DefaultSize),
        XamlSnippet.Attribute("Height", Size, DefaultSize),
        XamlSnippet.Attribute("IsIndeterminate", IsIndeterminate, defaultValue: true),
        XamlSnippet.Attribute("IsActive", IsActive, defaultValue: true),
        ("Value", IsIndeterminate ? null : Value.ToString(CultureInfo.InvariantCulture)),
        ("Background", HasTrack ? "{DynamicResource ControlStrongStrokeColorDisabledBrush}" : null)
    ]);

    /// <summary>
    ///     Gets the XAML of the rings with a value.
    /// </summary>
    public string VariantsXaml { get; } = string.Join(separator: '\n',
        XamlSnippet.WriteElement("ui:ProgressRing", [("IsIndeterminate", "False"), ("Value", "60")]),
        XamlSnippet.WriteElement("ui:ProgressRing", [("IsIndeterminate", "False"), ("Value", "60"), ("Background", "{DynamicResource ControlStrongStrokeColorDisabledBrush}")]));

    [RelayCommand]
    private async Task SaveAsync()
    {
        await Task.Delay(SaveDuration);
    }
}
