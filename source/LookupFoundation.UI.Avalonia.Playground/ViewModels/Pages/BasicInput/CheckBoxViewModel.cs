using CommunityToolkit.Mvvm.ComponentModel;
using Humanizer;
using LookupFoundation.UI.Avalonia.Playground.Markup;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.BasicInput;

/// <summary>
///     Represents the view model of the check box page: the options of each example, the XAML they produce, and the count of the group example.
/// </summary>
[UsedImplicitly]
public sealed partial class CheckBoxViewModel : ObservableObject
{
    /// <summary>
    ///     The number of options in the group example.
    /// </summary>
    /// <remarks>Every option is on while the parent check box is checked.</remarks>
    private const int OptionCount = 3;

    /// <summary>
    ///     Gets the XAML of the group example: a parent check box over the check boxes of its options.
    /// </summary>
    public const string GroupXaml = """
                                    <StackPanel>
                                        <CheckBox Content="All file types" IsChecked="{Binding IsAllSelected}" />
                                        <StackPanel Margin="24,0,0,0">
                                            <CheckBox Content="Documents" IsChecked="{Binding IsDocumentsSelected}" />
                                            <CheckBox Content="Pictures" IsChecked="{Binding IsPicturesSelected}" />
                                            <CheckBox Content="Music" IsChecked="{Binding IsMusicSelected}" />
                                        </StackPanel>
                                    </StackPanel>
                                    """;

    /// <summary>
    ///     Gets or sets the content of the standard check box.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StandardXaml))]
    public partial string StandardContent { get; set; } = "Show hidden files";

    /// <summary>
    ///     Gets or sets a value indicating whether the standard check box cycles through the indeterminate state.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StandardXaml))]
    public partial bool IsStandardThreeState { get; set; }

    /// <summary>
    ///     Gets or sets a value indicating whether the standard check box is enabled.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StandardXaml))]
    public partial bool IsStandardEnabled { get; set; } = true;

    /// <summary>
    ///     Gets or sets a value indicating whether the documents option of the group example is on.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsAllSelected), nameof(GroupOutput))]
    public partial bool IsDocumentsSelected { get; set; } = true;

    /// <summary>
    ///     Gets or sets a value indicating whether the pictures option of the group example is on.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsAllSelected), nameof(GroupOutput))]
    public partial bool IsPicturesSelected { get; set; }

    /// <summary>
    ///     Gets or sets a value indicating whether the music option of the group example is on.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsAllSelected), nameof(GroupOutput))]
    public partial bool IsMusicSelected { get; set; }

    /// <summary>
    ///     Gets the XAML of the standard check box with the current options.
    /// </summary>
    public string StandardXaml => XamlSnippet.WriteElement("CheckBox",
    [
        ("Content", StandardContent),
        XamlSnippet.Attribute("IsThreeState", IsStandardThreeState, defaultValue: false),
        XamlSnippet.Attribute("IsEnabled", IsStandardEnabled, defaultValue: true)
    ]);

    /// <summary>
    ///     Gets or sets the state of the parent check box of the group example.
    /// </summary>
    /// <value>
    ///     <see langword="true" /> when every option is on, <see langword="false" /> when none is, and <see langword="null" /> when only some are.
    ///     Setting a value turns every option on or off.
    /// </value>
    public bool? IsAllSelected
    {
        get => SelectedCount switch
        {
            0 => false,
            OptionCount => true,
            _ => null
        };
        set
        {
            var isSelected = value == true;
            IsDocumentsSelected = isSelected;
            IsPicturesSelected = isSelected;
            IsMusicSelected = isSelected;
        }
    }

    /// <summary>
    ///     Gets the line under the group example that counts the options that are on.
    /// </summary>
    /// <value>An empty string until the first change of an option.</value>
    public string GroupOutput => IsGroupChanged ? $"Selected: {SelectedCount} of {"file type".ToQuantity(OptionCount)}" : string.Empty;

    /// <summary>
    ///     Gets or sets a value indicating whether an option of the group example changed since the page opened.
    /// </summary>
    private bool IsGroupChanged { get; set; }

    /// <summary>
    ///     Gets the number of options in the group example that are on.
    /// </summary>
    private int SelectedCount => (IsDocumentsSelected ? 1 : 0) + (IsPicturesSelected ? 1 : 0) + (IsMusicSelected ? 1 : 0);

    partial void OnIsDocumentsSelectedChanged(bool value)
    {
        IsGroupChanged = true;
    }

    partial void OnIsPicturesSelectedChanged(bool value)
    {
        IsGroupChanged = true;
    }

    partial void OnIsMusicSelectedChanged(bool value)
    {
        IsGroupChanged = true;
    }
}
