using System.Globalization;
using Avalonia.Layout;
using CommunityToolkit.Mvvm.ComponentModel;
using Humanizer;
using LookupFoundation.UI.Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.Markup;
using LookupFoundation.UI.Avalonia.Playground.SampleData;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.DialogsAndFlyouts;

/// <summary>
///     Represents the view model of the content dialog page: the options and the comment of the comment dialog, the code of every example, and the close reports.
/// </summary>
/// <remarks>
///     The page shows the dialogs because a dialog is a control.
///     The page reports each close to the view model.
/// </remarks>
[UsedImplicitly]
public sealed partial class ContentDialogViewModel : ObservableObject
{
    /// <summary>
    ///     The size of a dialog box that its content and its alignment set.
    /// </summary>
    public const string AutoSize = "Auto";

    /// <summary>
    ///     The maximum number of characters of a comment.
    /// </summary>
    public const int MaxCommentLength = 250;

    /// <summary>
    ///     The title of the dialog with one button.
    /// </summary>
    public const string UpdateTitle = "Update ready";

    /// <summary>
    ///     The message of the dialog with one button.
    /// </summary>
    public const string UpdateMessage = "The new version installs the next time you start the app.";

    /// <summary>
    ///     The text of the close button of the dialog with one button and of the dialog in one area.
    /// </summary>
    public const string CloseButtonLabel = "Close";

    /// <summary>
    ///     The time that the comment dialog stays open when it closes by itself.
    /// </summary>
    public static readonly TimeSpan AutoCloseDelay = TimeSpan.FromSeconds(5);

    /// <summary>
    ///     Initializes a new instance of the <see cref="ContentDialogViewModel" /> class.
    /// </summary>
    public ContentDialogViewModel()
    {
        Files = SampleFaker.Create().Files();
        AreaCode = WriteDialogCode("new ContentDialog(AreaDialogHost)", Files[0].Name, Files[0].Details, "await dialog.ShowAsync();");
    }

    /// <summary>
    ///     Gets the files that the area example lists under its dialog, drawn from the sample data.
    /// </summary>
    /// <remarks>The dialog of the area example shows the details of the first file.</remarks>
    public IReadOnlyList<FileEntry> Files { get; }

    /// <summary>
    ///     Gets the widths the comment dialog offers: <see cref="AutoSize" /> or a number of pixels.
    /// </summary>
    public IReadOnlyList<string> DialogWidths { get; } = [AutoSize, "320", "448", "640"];

    /// <summary>
    ///     Gets the heights the comment dialog offers: <see cref="AutoSize" /> or a number of pixels.
    /// </summary>
    public IReadOnlyList<string> DialogHeights { get; } = [AutoSize, "240", "360"];

    /// <summary>
    ///     Gets the horizontal alignments of the dialog box the comment dialog offers.
    /// </summary>
    public IReadOnlyList<HorizontalAlignment> HorizontalAlignments { get; } = Enum.GetValues<HorizontalAlignment>();

    /// <summary>
    ///     Gets the vertical alignments of the dialog box the comment dialog offers.
    /// </summary>
    public IReadOnlyList<VerticalAlignment> VerticalAlignments { get; } = Enum.GetValues<VerticalAlignment>();

    /// <summary>
    ///     Gets the buttons that the comment dialog offers as its default button.
    /// </summary>
    public IReadOnlyList<ContentDialogButton> DefaultButtons { get; } = Enum.GetValues<ContentDialogButton>();

    /// <summary>
    ///     Gets the label of the option that closes the comment dialog by itself, such as <c>Close after 5 seconds</c>.
    /// </summary>
    public string AutoCloseLabel { get; } = $"Close after {AutoCloseDelay.Humanize()}";

    /// <summary>
    ///     Gets or sets the title of the comment dialog.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CommentXaml))]
    public partial string Title { get; set; } = "Add a comment";

    /// <summary>
    ///     Gets or sets the text of the primary button of the comment dialog.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CommentXaml))]
    public partial string PrimaryButtonText { get; set; } = "Add";

    /// <summary>
    ///     Gets or sets the text of the secondary button of the comment dialog.
    /// </summary>
    /// <value>Defaults to an empty string: the comment dialog shows no secondary button.</value>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CommentXaml))]
    public partial string SecondaryButtonText { get; set; } = string.Empty;

    /// <summary>
    ///     Gets or sets the text of the close button of the comment dialog.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CommentXaml))]
    public partial string CloseButtonText { get; set; } = "Cancel";

    /// <summary>
    ///     Gets or sets the default button of the comment dialog.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CommentXaml))]
    public partial ContentDialogButton DefaultButton { get; set; } = ContentDialogButton.Primary;

    /// <summary>
    ///     Gets or sets the width of the comment dialog: <see cref="AutoSize" /> or a number of pixels.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CommentXaml), nameof(DialogWidthValue))]
    public partial string DialogWidth { get; set; } = "448";

    /// <summary>
    ///     Gets or sets the height of the comment dialog: <see cref="AutoSize" /> or a number of pixels.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CommentXaml), nameof(DialogHeightValue))]
    public partial string DialogHeight { get; set; } = AutoSize;

    /// <summary>
    ///     Gets or sets the horizontal alignment of the box of the comment dialog.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CommentXaml))]
    public partial HorizontalAlignment HorizontalContentAlignment { get; set; } = HorizontalAlignment.Center;

    /// <summary>
    ///     Gets or sets the vertical alignment of the box of the comment dialog.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CommentXaml))]
    public partial VerticalAlignment VerticalContentAlignment { get; set; } = VerticalAlignment.Center;

    /// <summary>
    ///     Gets or sets a value indicating whether the comment dialog closes by itself after <see cref="AutoCloseDelay" />.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CommentCode))]
    public partial bool IsAutoCloseEnabled { get; set; }

    /// <summary>
    ///     Gets or sets the comment that the field of the comment dialog shows.
    /// </summary>
    /// <remarks>A close of the comment dialog with the primary button clears the comment.</remarks>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CommentCounter))]
    public partial string Comment { get; set; } = string.Empty;

    /// <summary>
    ///     Gets the report of the last close of the comment dialog.
    /// </summary>
    /// <value>An empty string until the dialog closes for the first time.</value>
    [ObservableProperty]
    public partial string CommentOutput { get; private set; } = string.Empty;

    /// <summary>
    ///     Gets the report of the last close of the dialog with one button.
    /// </summary>
    /// <value>An empty string until the dialog closes for the first time.</value>
    [ObservableProperty]
    public partial string UpdateOutput { get; private set; } = string.Empty;

    /// <summary>
    ///     Gets the report of the last close of the dialog that covers one area of the page, or of the refusal of a second dialog.
    /// </summary>
    /// <value>An empty string until the dialog closes or the area refuses a second dialog.</value>
    [ObservableProperty]
    public partial string AreaOutput { get; private set; } = string.Empty;

    /// <summary>
    ///     Gets the number of characters of the comment out of <see cref="MaxCommentLength" />, such as <c>12/250</c>.
    /// </summary>
    public string CommentCounter => $"{Comment.Length}/{MaxCommentLength}";

    /// <summary>
    ///     Gets the width of the comment dialog in pixels, or <see cref="double.NaN" /> for <see cref="AutoSize" />.
    /// </summary>
    public double DialogWidthValue => ParseSize(DialogWidth);

    /// <summary>
    ///     Gets the height of the comment dialog in pixels, or <see cref="double.NaN" /> for <see cref="AutoSize" />.
    /// </summary>
    public double DialogHeightValue => ParseSize(DialogHeight);

    /// <summary>
    ///     Gets the XAML of the comment dialog with the current options.
    /// </summary>
    /// <remarks>The XAML omits an empty button text, an automatic size, and the centered alignment of the theme.</remarks>
    public string CommentXaml => XamlSnippet.WriteElement("ui:ContentDialog",
        [
            ("Title", Title),
            ("PrimaryButtonText", NullIfEmpty(PrimaryButtonText)),
            ("SecondaryButtonText", NullIfEmpty(SecondaryButtonText)),
            ("CloseButtonText", NullIfEmpty(CloseButtonText)),
            XamlSnippet.Attribute("DefaultButton", DefaultButton, ContentDialogButton.None),
            ("IsPrimaryButtonEnabled", "{Binding Comment, Converter={x:Static StringConverters.IsNotNullOrEmpty}}"),
            XamlSnippet.Attribute("DialogWidth", DialogWidth, AutoSize),
            XamlSnippet.Attribute("DialogHeight", DialogHeight, AutoSize),
            XamlSnippet.Attribute("HorizontalContentAlignment", HorizontalContentAlignment, HorizontalAlignment.Center),
            XamlSnippet.Attribute("VerticalContentAlignment", VerticalContentAlignment, VerticalAlignment.Center)
        ],
        XamlSnippet.WriteElement("StackPanel", [("Spacing", "4")],
            XamlSnippet.WriteElement("TextBox",
            [
                ("MinHeight", "120"),
                ("AcceptsReturn", "True"),
                ("MaxLength", MaxCommentLength.ToString(CultureInfo.InvariantCulture)),
                ("PlaceholderText", "Write a comment"),
                ("Text", "{Binding Comment}"),
                ("TextWrapping", "Wrap")
            ]),
            XamlSnippet.WriteElement("TextBlock",
            [
                ("Theme", "{StaticResource CaptionTextBlockStyle}"),
                ("HorizontalAlignment", "Right"),
                ("Foreground", "{DynamicResource TextFillColorSecondaryBrush}"),
                ("Text", "{Binding CommentCounter}")
            ])));

    /// <summary>
    ///     Gets the C# that shows the comment dialog and reads its result, with the timeout of the auto close option.
    /// </summary>
    public string CommentCode => $$"""
                                   {{(IsAutoCloseEnabled ? $"using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds({AutoCloseDelay.TotalSeconds.ToString(CultureInfo.InvariantCulture)}));\n" : string.Empty)}}var dialog = new CommentDialog { DataContext = viewModel };
                                   var result = await contentDialogService.ShowAsync(dialog{{(IsAutoCloseEnabled ? ", timeout.Token" : string.Empty)}});

                                   if (result == ContentDialogResult.Primary)
                                   {
                                       comments.Add(viewModel.Comment);
                                   }
                                   """;

    /// <summary>
    ///     Gets the XAML of the dialog with one button.
    /// </summary>
    public string UpdateXaml { get; } = XamlSnippet.WriteElement("ui:ContentDialog",
    [
        ("Title", UpdateTitle),
        ("CloseButtonText", CloseButtonLabel),
        ("Content", UpdateMessage)
    ]);

    /// <summary>
    ///     Gets the C# that creates and shows the dialog with one button.
    /// </summary>
    public string UpdateCode { get; } = WriteDialogCode("new ContentDialog", UpdateTitle, UpdateMessage, "await contentDialogService.ShowAsync(dialog);");

    /// <summary>
    ///     Gets the XAML of the area that hosts its own dialog.
    /// </summary>
    public string AreaXaml { get; } = XamlSnippet.WriteElement("Grid", [],
        XamlSnippet.WriteElement("ListBox", [("ItemsSource", "{Binding Files}")],
            XamlSnippet.WriteElement("ListBox.ItemTemplate", [],
                XamlSnippet.WriteElement("DataTemplate", [("x:DataType", "models:FileEntry")],
                    XamlSnippet.WriteElement("TextBlock", [("Text", "{Binding Name}")])))),
        XamlSnippet.WriteElement("ContentPresenter", [("x:Name", "AreaDialogHost")]));

    /// <summary>
    ///     Gets the C# that shows the details of the first file over the area.
    /// </summary>
    public string AreaCode { get; }

    /// <summary>
    ///     Records the result of the comment dialog and clears the comment that the primary button added.
    /// </summary>
    /// <param name="result">The result that the dialog returned.</param>
    public void ReportCommentDialogClosed(ContentDialogResult result)
    {
        CommentOutput = $"Result: {result}";

        if (result == ContentDialogResult.Primary)
        {
            Comment = string.Empty;
        }
    }

    /// <summary>
    ///     Records that the comment dialog closed by itself after <see cref="AutoCloseDelay" />.
    /// </summary>
    public void ReportCommentDialogTimedOut()
    {
        CommentOutput = $"Closed after {AutoCloseDelay.Humanize()}";
    }

    /// <summary>
    ///     Records the result of the dialog with one button.
    /// </summary>
    /// <param name="result">The result that the dialog returned.</param>
    public void ReportUpdateDialogClosed(ContentDialogResult result)
    {
        UpdateOutput = $"Result: {result}";
    }

    /// <summary>
    ///     Records the result of the area dialog.
    /// </summary>
    /// <param name="result">The result that the dialog returned.</param>
    public void ReportAreaDialogClosed(ContentDialogResult result)
    {
        AreaOutput = $"Result: {result}";
    }

    /// <summary>
    ///     Records that the area refused a second dialog while one is open.
    /// </summary>
    public void ReportAreaDialogRefused()
    {
        AreaOutput = "Refused a second dialog";
    }

    private static double ParseSize(string size)
    {
        return size == AutoSize ? double.NaN : double.Parse(size, CultureInfo.InvariantCulture);
    }

    private static string? NullIfEmpty(string text)
    {
        return string.IsNullOrEmpty(text) ? null : text;
    }

    /// <summary>
    ///     Writes the C# that creates a dialog with a title, a message, and a close button, and shows it.
    /// </summary>
    /// <param name="creation">The expression that creates the dialog.</param>
    /// <param name="title">The title of the dialog.</param>
    /// <param name="message">The message of the dialog.</param>
    /// <param name="showStatement">The statement that shows the dialog.</param>
    /// <returns>The C# of the dialog.</returns>
    private static string WriteDialogCode(string creation, string title, string message, string showStatement)
    {
        return $$"""
                 var dialog = {{creation}}
                 {
                     Title = {{ToLiteral(title)}},
                     Content = {{ToLiteral(message)}},
                     CloseButtonText = {{ToLiteral(CloseButtonLabel)}}
                 };

                 {{showStatement}}
                 """;
    }

    private static string ToLiteral(string text)
    {
        return $"\"{text.Replace(@"\", @"\\", StringComparison.Ordinal).Replace("\"", "\\\"", StringComparison.Ordinal)}\"";
    }
}
