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
            new QuantityValue { Number = "5000", Unit = "mm" },
            new VectorValue { X = "0", Y = "-1", Z = "0" },
            new TextValue("Oak veneer\nThree hinges\nOne lock"),
            new PathValue("/srv/shared/door.pdf"),
            new ColorValue(Colors.DodgerBlue),
            new LinkValue { Name = "Entrance door", Detail = "Product", Command = new RelayCommand(() => { }) },
            new NullValue(),
            new NullValue(NullValueKind.Text),
            new NullValue(NullValueKind.Color),
            new ErrorValue { Type = "InvalidOperationException", Message = "The door is open." },
            new StateValue { State = "Not evaluated", Reason = "The call changes the document." }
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
