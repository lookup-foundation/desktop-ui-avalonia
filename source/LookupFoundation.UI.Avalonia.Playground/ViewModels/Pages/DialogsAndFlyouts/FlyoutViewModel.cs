using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LookupFoundation.UI.Avalonia.Playground.Markup;
using LookupFoundation.UI.Avalonia.Playground.SampleData;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.DialogsAndFlyouts;

/// <summary>
///     Represents the view model of the flyout page: the options of the confirmation flyout, the name the form flyout collects, and the XAML and the reports of the examples.
/// </summary>
[UsedImplicitly]
public sealed partial class FlyoutViewModel : ObservableObject
{
    /// <summary>
    ///     The question of the confirmation flyout.
    /// </summary>
    public const string ConfirmationQuestion = "Delete every file in the trash? This can't be undone.";

    /// <summary>
    ///     The XAML of the form example: the folder, its name, and the button with the form flyout.
    /// </summary>
    public const string FormXaml = """
                                   <StackPanel Orientation="Horizontal" Spacing="12">
                                       <ui:SymbolIcon Symbol="Folder" FontSize="20" />
                                       <TextBlock VerticalAlignment="Center" Text="{Binding FolderName}" />
                                       <Button>
                                           <StackPanel Orientation="Horizontal" Spacing="8">
                                               <ui:SymbolIcon Symbol="Rename" />
                                               <TextBlock Text="Rename" />
                                           </StackPanel>
                                           <Button.Flyout>
                                               <Flyout IsOpen="{Binding IsRenameOpen, Mode=TwoWay}">
                                                   <StackPanel Spacing="12">
                                                       <TextBox
                                                           MinWidth="240"
                                                           AutomationProperties.Name="Folder name"
                                                           Text="{Binding NewName}" />
                                                       <Button
                                                           Classes="accent"
                                                           Content="Save"
                                                           IsDefault="True"
                                                           Command="{Binding RenameCommand}" />
                                                   </StackPanel>
                                               </Flyout>
                                           </Button.Flyout>
                                       </Button>
                                   </StackPanel>
                                   """;

    /// <summary>
    ///     A value indicating whether the confirmation flyout closes because the trash was emptied, not because it was dismissed.
    /// </summary>
    private bool _isClosingAfterDelete;

    /// <summary>
    ///     A value indicating whether the form flyout closes because the folder was renamed, not because it was dismissed.
    /// </summary>
    private bool _isClosingAfterRename;

    /// <summary>
    ///     Initializes a new instance of the <see cref="FlyoutViewModel" /> class.
    /// </summary>
    public FlyoutViewModel()
    {
        var faker = SampleFaker.Create();

        FolderName = faker.FolderName();
        NewName = FolderName;
        Photo = faker.File("jpg");
    }

    /// <summary>
    ///     Gets the placements the confirmation example offers.
    /// </summary>
    public IReadOnlyList<PlacementMode> Placements { get; } =
    [
        PlacementMode.Bottom,
        PlacementMode.Top,
        PlacementMode.Left,
        PlacementMode.Right,
        PlacementMode.BottomEdgeAlignedLeft,
        PlacementMode.BottomEdgeAlignedRight,
        PlacementMode.TopEdgeAlignedLeft,
        PlacementMode.TopEdgeAlignedRight
    ];

    /// <summary>
    ///     Gets the show modes the confirmation example offers.
    /// </summary>
    public IReadOnlyList<FlyoutShowMode> ShowModes { get; } = Enum.GetValues<FlyoutShowMode>();

    /// <summary>
    ///     Gets the photo the context flyout example describes, drawn from the sample data.
    /// </summary>
    public FileEntry Photo { get; }

    /// <summary>
    ///     Gets or sets the side of the button on which the confirmation flyout opens.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ConfirmationXaml))]
    public partial PlacementMode Placement { get; set; } = PlacementMode.Bottom;

    /// <summary>
    ///     Gets or sets how the confirmation flyout opens and closes.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ConfirmationXaml))]
    public partial FlyoutShowMode ShowMode { get; set; } = FlyoutShowMode.Standard;

    /// <summary>
    ///     Gets or sets a value indicating whether the confirmation flyout is open.
    /// </summary>
    [ObservableProperty]
    public partial bool IsConfirmationOpen { get; set; }

    /// <summary>
    ///     Gets the report of the last close of the confirmation flyout.
    /// </summary>
    /// <value>An empty string until the flyout closes for the first time.</value>
    [ObservableProperty]
    public partial string ConfirmationOutput { get; private set; } = string.Empty;

    /// <summary>
    ///     Gets or sets a value indicating whether the form flyout is open.
    /// </summary>
    [ObservableProperty]
    public partial bool IsRenameOpen { get; set; }

    /// <summary>
    ///     Gets or sets the name the form flyout collects.
    /// </summary>
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(RenameCommand))]
    public partial string NewName { get; set; }

    /// <summary>
    ///     Gets the current name of the folder the form flyout renames, drawn from the sample data before the first rename.
    /// </summary>
    [ObservableProperty]
    public partial string FolderName { get; private set; }

    /// <summary>
    ///     Gets the report of the last close of the form flyout.
    /// </summary>
    /// <value>An empty string until the flyout closes for the first time.</value>
    [ObservableProperty]
    public partial string RenameOutput { get; private set; } = string.Empty;

    /// <summary>
    ///     Gets the XAML of the confirmation example with the current options.
    /// </summary>
    /// <remarks>The XAML omits the default placement and show mode.</remarks>
    public string ConfirmationXaml => XamlSnippet.WriteElement("Button", [("Content", "Empty the trash")],
        XamlSnippet.WriteElement("Button.Flyout", [],
            XamlSnippet.WriteElement("Flyout",
                [
                    XamlSnippet.Attribute("Placement", Placement, PlacementMode.Bottom),
                    XamlSnippet.Attribute("ShowMode", ShowMode, FlyoutShowMode.Standard),
                    ("IsOpen", "{Binding IsConfirmationOpen, Mode=TwoWay}")
                ],
                XamlSnippet.WriteElement("StackPanel", [("Spacing", "12")],
                    XamlSnippet.WriteElement("TextBlock", [("Text", ConfirmationQuestion)]),
                    XamlSnippet.WriteElement("Button", [("Classes", "danger"), ("Content", "Empty"), ("Command", "{Binding EmptyCommand}")])))));

    /// <summary>
    ///     Gets the XAML of the context flyout example with the name and the details of the photo.
    /// </summary>
    public string ContextXaml => XamlSnippet.WriteElement("ui:Card", [],
        XamlSnippet.WriteElement("StackPanel", [("Orientation", "Horizontal"), ("Spacing", "12")],
            XamlSnippet.WriteElement("ui:SymbolIcon", [("Symbol", "Image"), ("FontSize", "24")]),
            XamlSnippet.WriteElement("TextBlock", [("VerticalAlignment", "Center"), ("Text", Photo.Name)])),
        XamlSnippet.WriteElement("ui:Card.ContextFlyout", [],
            XamlSnippet.WriteElement("Flyout", [],
                XamlSnippet.WriteElement("StackPanel", [("Spacing", "4")],
                    XamlSnippet.WriteElement("TextBlock", [("Theme", "{StaticResource BodyStrongTextBlockStyle}"), ("Text", Photo.Name)]),
                    XamlSnippet.WriteElement("TextBlock", [("Text", Photo.Details)])))));

    [RelayCommand]
    private void Empty()
    {
        _isClosingAfterDelete = true;
        IsConfirmationOpen = false;
    }

    [RelayCommand(CanExecute = nameof(CanRename))]
    private void Rename()
    {
        var trimmedName = NewName.Trim();

        RenameOutput = trimmedName == FolderName ? "Closed with the same name" : $"Renamed {FolderName} to {trimmedName}";
        FolderName = trimmedName;

        _isClosingAfterRename = true;
        IsRenameOpen = false;
    }

    private bool CanRename()
    {
        return !string.IsNullOrWhiteSpace(NewName);
    }

    partial void OnIsConfirmationOpenChanged(bool value)
    {
        if (value)
        {
            return;
        }

        ConfirmationOutput = _isClosingAfterDelete ? "Emptied the trash" : "Canceled the deletion of the files";
        _isClosingAfterDelete = false;
    }

    partial void OnIsRenameOpenChanged(bool value)
    {
        if (value)
        {
            NewName = FolderName;
        }
        else if (!_isClosingAfterRename)
        {
            RenameOutput = $"Canceled the renaming of {FolderName}";
        }

        _isClosingAfterRename = false;
    }
}
