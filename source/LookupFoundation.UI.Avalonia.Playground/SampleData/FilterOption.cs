using CommunityToolkit.Mvvm.ComponentModel;

namespace LookupFoundation.UI.Avalonia.Playground.SampleData;

/// <summary>
///     Represents an option of a filter that an example lists with a check box.
/// </summary>
[PublicAPI]
public sealed partial class FilterOption : ObservableObject
{
    /// <summary>
    ///     Gets or initializes the name of the option.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    ///     Gets or sets a value indicating whether the option is checked.
    /// </summary>
    [ObservableProperty]
    public partial bool IsChecked { get; set; }
}
