using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using LookupFoundation.UI.Avalonia.Playground.Markup;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Text;

/// <summary>
///     Represents the view model of the label page: the options of each example and the XAML they produce.
/// </summary>
[UsedImplicitly]
public sealed partial class LabelViewModel : ObservableObject
{
    /// <summary>
    ///     The position of a form label above its field.
    /// </summary>
    public const string AbovePosition = "Above";

    /// <summary>
    ///     The position of a form label to the left of its field.
    /// </summary>
    public const string BesidePosition = "Beside";

    /// <summary>
    ///     The labels of the fields of the form example, each with the access key its underscore marks.
    /// </summary>
    private static readonly string[] FormFields = ["_Name", "_Email", "_City"];

    /// <summary>
    ///     Gets the label positions the form example offers.
    /// </summary>
    public IReadOnlyList<string> LabelPositions { get; } = [AbovePosition, BesidePosition];

    /// <summary>
    ///     Gets or sets the content of the access key label.
    /// </summary>
    /// <remarks>The letter after the underscore is the access key.</remarks>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(AccessKeyXaml))]
    public partial string AccessKeyContent { get; set; } = "_File name";

    /// <summary>
    ///     Gets or sets a value indicating whether the access key label and its text box are enabled.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(AccessKeyXaml))]
    public partial bool IsAccessKeyEnabled { get; set; } = true;

    /// <summary>
    ///     Gets or sets where the form example places each label: <see cref="AbovePosition" /> or <see cref="BesidePosition" />.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FormXaml), nameof(IsLabelAbove))]
    public partial string LabelPosition { get; set; } = BesidePosition;

    /// <summary>
    ///     Gets a value indicating whether the form example places each label above its field.
    /// </summary>
    public bool IsLabelAbove => LabelPosition == AbovePosition;

    /// <summary>
    ///     Gets the XAML of the access key example with the current options.
    /// </summary>
    public string AccessKeyXaml => XamlSnippet.WriteElement("StackPanel", [("Spacing", "4")],
        XamlSnippet.WriteElement("Label", [("Content", AccessKeyContent), ("Target", "FileNameBox"), XamlSnippet.Attribute("IsEnabled", IsAccessKeyEnabled, defaultValue: true)]),
        XamlSnippet.WriteElement("TextBox", [("x:Name", "FileNameBox"), XamlSnippet.Attribute("IsEnabled", IsAccessKeyEnabled, defaultValue: true)]));

    /// <summary>
    ///     Gets the XAML of the form example with the current label position.
    /// </summary>
    public string FormXaml => IsLabelAbove
        ? XamlSnippet.WriteElement("StackPanel", [("Spacing", "12")], FormFields.Select((label, index) => XamlSnippet.WriteElement("StackPanel", [("Spacing", "4")],
            XamlSnippet.WriteElement("Label", [("Content", label), ("Target", GetTextBoxName(index))]),
            XamlSnippet.WriteElement("TextBox", [("x:Name", GetTextBoxName(index))]))))
        : XamlSnippet.WriteElement("Grid", [("ColumnDefinitions", "Auto,*"), ("RowDefinitions", "Auto,Auto,Auto"), ("ColumnSpacing", "12"), ("RowSpacing", "8")],
            FormFields.SelectMany((label, index) => (string[])
            [
                XamlSnippet.WriteElement("Label", [("Grid.Row", FormatRow(index)), ("VerticalAlignment", "Center"), ("Content", label), ("Target", GetTextBoxName(index))]),
                XamlSnippet.WriteElement("TextBox", [("x:Name", GetTextBoxName(index)), ("Grid.Row", FormatRow(index)), ("Grid.Column", "1")])
            ]));

    private static string GetTextBoxName(int index)
    {
        return $"{FormFields[index].TrimStart('_')}Box";
    }

    private static string? FormatRow(int index)
    {
        return index == 0 ? null : index.ToString(CultureInfo.InvariantCulture);
    }
}
