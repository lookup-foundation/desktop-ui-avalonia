using Avalonia.Controls;
using Avalonia.Media;
using CommunityToolkit.Mvvm.Input;
using LookupFoundation.UI.Avalonia.Inspection;

namespace LookupFoundation.UI.Avalonia.NativeAot.Views;

/// <summary>
///     Represents the view that shows the badges, the empty state, the progress controls, the info bar, the values of an inspected object, and the tooltip.
/// </summary>
public sealed partial class StatusAndInfoView : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="StatusAndInfoView" /> class.
    /// </summary>
    public StatusAndInfoView()
    {
        InitializeComponent();

        FormattedValues.ItemsSource = new FormattedValue[]
        {
            new QuantityValue("5000", "mm"),
            new VectorValue("0", "-1", "0"),
            new TextValue("Oak veneer\nThree hinges\nOne lock"),
            new PathValue("/srv/shared/door.pdf"),
            new ColorValue(Colors.DodgerBlue),
            new LinkValue("Entrance door", "Product", new RelayCommand(() => { })),
            new NullValue(),
            new NullValue(NullValueKind.Text),
            new NullValue(NullValueKind.Color),
            new ErrorValue("InvalidOperationException", "The door is open."),
            new StateValue("Not evaluated", "The call changes the document.")
        };
    }

    /// <summary>
    ///     Opens the tooltip.
    /// </summary>
    public void OpenPopups()
    {
        ToolTip.SetIsOpen(ToolTipTarget, value: true);
    }
}
