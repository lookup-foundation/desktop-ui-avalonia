using System.Globalization;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Humanizer;
using LookupFoundation.UI.Avalonia.Inspection;
using LookupFoundation.UI.Avalonia.Playground.Markup;
using LookupFoundation.UI.Avalonia.Playground.SampleData;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.StatusAndInfo;

/// <summary>
///     Represents the view model of the value templates page: the types of the first example, the properties of a product, the rows of the long list, and the code of each example.
/// </summary>
[UsedImplicitly]
public sealed partial class ValueTemplatesViewModel : ObservableObject
{
    /// <summary>
    ///     The C# of a row that creates its value on the first read.
    /// </summary>
    public const string ReadingCode = """
                                      public sealed class SensorReading(Sensor sensor)
                                      {
                                          public FormattedValue Value => field ??= sensor.Temperature is { } temperature
                                              ? new QuantityValue { Number = $"{temperature:N1}", Unit = "°C" }
                                              : new NullValue(NullValueKind.Text);
                                      }
                                      """;

    /// <summary>
    ///     The number of rows in the long list.
    /// </summary>
    private const int ReadingCount = 100_000;

    private static readonly Color[] StatusColors = [Color.Parse("#0F7B0F"), Color.Parse("#9D5D00"), Color.Parse("#C42B1C")];

    /// <summary>
    ///     The drawn temperatures in degrees Celsius that the rows of the long list repeat.
    /// </summary>
    private readonly IReadOnlyList<double> _temperatures;

    /// <summary>
    ///     The number of values that the rows of the long list created.
    /// </summary>
    private int _createdCount;

    /// <summary>
    ///     Initializes a new instance of the <see cref="ValueTemplatesViewModel" /> class.
    /// </summary>
    public ValueTemplatesViewModel()
    {
        var faker = SampleFaker.Create();

        ValueTypes =
        [
            new ValueExample { Name = "Quantity", Value = new QuantityValue { Number = "900", Unit = "mm" }, Code = """new QuantityValue { Number = "900", Unit = "mm" }""" },
            new ValueExample { Name = "Vector", Value = new VectorValue { X = "0", Y = "-1", Z = "0" }, Code = """new VectorValue { X = "0", Y = "-1", Z = "0" }""" },
            new ValueExample { Name = "Text", Value = new TextValue("Oak veneer\nThree hinges\nOne lock"), Code = """new TextValue("Oak veneer\nThree hinges\nOne lock")""" },
            new ValueExample { Name = "Path", Value = new PathValue(@"C:\Manuals\Door.pdf"), Code = """new PathValue(@"C:\Manuals\Door.pdf")""" },
            new ValueExample { Name = "Color", Value = new ColorValue(Colors.DodgerBlue), Code = "new ColorValue(Colors.DodgerBlue)" },
            new ValueExample { Name = "Link", Value = new LinkValue { Name = "Entrance door", Detail = "Product", Command = OpenExampleCommand }, Code = """new LinkValue { Name = "Entrance door", Detail = "Product", Command = OpenCommand }""" },
            new ValueExample { Name = "Missing object", Value = new NullValue(), Code = "new NullValue()" },
            new ValueExample { Name = "Missing text or number", Value = new NullValue(NullValueKind.Text), Code = "new NullValue(NullValueKind.Text)" },
            new ValueExample { Name = "Missing color", Value = new NullValue(NullValueKind.Color), Code = "new NullValue(NullValueKind.Color)" },
            new ValueExample { Name = "Error", Value = new ErrorValue { Type = "TimeoutException", Message = "The price service took more than 30 seconds to respond." }, Code = """new ErrorValue { Type = "TimeoutException", Message = "The price service took more than 30 seconds to respond." }""" },
            new ValueExample { Name = "State", Value = new StateValue { State = "Calculated at checkout", Reason = "The date depends on the delivery address." }, Code = """new StateValue { State = "Calculated at checkout", Reason = "The date depends on the delivery address." }""" }
        ];

        SelectedType = ValueTypes[0];

        Properties =
        [
            new InspectedProperty { Name = "Width", Value = new QuantityValue { Number = "900", Unit = "mm" } },
            new InspectedProperty { Name = "Hinges", Value = new QuantityValue { Number = "3", Unit = string.Empty } },
            new InspectedProperty { Name = "Position", Value = new VectorValue { X = "1200", Y = "350", Z = "0" } },
            new InspectedProperty { Name = "Material", Value = new TextValue(faker.Commerce.ProductMaterial()) },
            new InspectedProperty { Name = "Description", Value = new TextValue(string.Join(separator: '\n', faker.Commerce.ProductName(), faker.Commerce.ProductName(), faker.Commerce.ProductName())) },
            new InspectedProperty { Name = "Notes", Value = new TextValue(faker.Lorem.Sentence(wordCount: 20)) },
            new InspectedProperty { Name = "Label", Value = new TextValue(string.Empty) },
            new InspectedProperty { Name = "Manual", Value = new PathValue($@"C:\Manuals\{faker.DocumentName("pdf")}") },
            new InspectedProperty { Name = "Color", Value = new ColorValue(Color.Parse("#8E562E")) },
            new InspectedProperty { Name = "Glass", Value = new ColorValue(Color.Parse("#801E90FF")) },
            new InspectedProperty { Name = "Second color", Value = new NullValue(NullValueKind.Color) },
            new InspectedProperty { Name = "Manufacturer", Value = new LinkValue { Name = faker.Company.CompanyName(), Detail = "Company", Command = new RelayCommand(static () => { }) } },
            new InspectedProperty { Name = "Successor", Value = new NullValue() },
            new InspectedProperty { Name = "Weight", Value = new NullValue(NullValueKind.Text) },
            new InspectedProperty { Name = "Price", Value = new ErrorValue { Type = "TimeoutException", Message = "The price service took more than 30 seconds to respond." } },
            new InspectedProperty { Name = "Delivery date", Value = new StateValue { State = "Calculated at checkout", Reason = "The date depends on the delivery address." } }
        ];

        _temperatures = [.. Enumerable.Range(start: 0, count: 100).Select(_ => faker.Random.Double(min: 15, max: 25))];
        Readings = [.. Enumerable.Range(start: 1, ReadingCount).Select(number => new SensorReading(number, CreateReadingValue))];
    }

    /// <summary>
    ///     Gets the values that the first example offers.
    /// </summary>
    public IReadOnlyList<ValueExample> ValueTypes { get; }

    /// <summary>
    ///     Gets the properties of a product with a value of each type.
    /// </summary>
    public IReadOnlyList<InspectedProperty> Properties { get; }

    /// <summary>
    ///     Gets the rows of the long list.
    /// </summary>
    public IReadOnlyList<SensorReading> Readings { get; }

    /// <summary>
    ///     Gets or sets the value that the first example shows: one of <see cref="ValueTypes" />.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ValueCode))]
    public partial ValueExample SelectedType { get; set; }

    /// <summary>
    ///     Gets the line under the first example that reports a click on the link.
    /// </summary>
    /// <value>An empty string until the first click.</value>
    [ObservableProperty]
    public partial string ValueOutput { get; private set; } = string.Empty;

    /// <summary>
    ///     Gets the line under the long list that reports the number of created values.
    /// </summary>
    /// <value>An empty string until the list reads the first value.</value>
    [ObservableProperty]
    public partial string ReadingsOutput { get; private set; } = string.Empty;

    /// <summary>
    ///     Gets the C# that creates the selected value.
    /// </summary>
    public string ValueCode => $"Value = {SelectedType.Code};";

    /// <summary>
    ///     Gets the XAML of the list of properties.
    /// </summary>
    public string PropertiesXaml { get; } = XamlSnippet.WriteElement("TableView", [("ItemsSource", "{Binding Properties}")],
        XamlSnippet.WriteElement("TableView.Columns", [],
            XamlSnippet.WriteElement("TableViewColumn", [("Width", "*"), ("Header", "Property"), ("Binding", "{Binding Name}")]),
            XamlSnippet.WriteElement("TableViewColumn", [("Width", "2*"), ("Header", "Value")],
                XamlSnippet.WriteElement("TableViewColumn.CellTemplate", [],
                    XamlSnippet.WriteElement("DataTemplate", [("x:DataType", "models:InspectedProperty")],
                        XamlSnippet.WriteElement("ContentControl", [("Content", "{Binding Value}")]))))));

    [RelayCommand]
    private void OpenExample()
    {
        ValueOutput = "Opened Entrance door";
    }

    private FormattedValue CreateReadingValue(int number)
    {
        _createdCount++;
        ReadingsOutput = $"Created: {"value".ToQuantity(_createdCount, "N0")} of {ReadingCount.ToString("N0", CultureInfo.CurrentCulture)}";

        var temperature = _temperatures[number % _temperatures.Count];

        return (number % 5) switch
        {
            0 => new NullValue(NullValueKind.Text),
            1 => new QuantityValue { Number = $"{temperature:N1}", Unit = "°C" },
            2 => new ColorValue(StatusColors[number % StatusColors.Length]),
            3 => new VectorValue { X = $"{temperature:N1}", Y = $"{temperature / 2:N1}", Z = "0" },
            _ => new ErrorValue { Type = "TimeoutException", Message = "The sensor took more than 5 seconds to respond." }
        };
    }

    /// <summary>
    ///     Represents a value of the first example with its name and its C#.
    /// </summary>
    public sealed record ValueExample
    {
        /// <summary>
        ///     Gets or initializes the name of the value in the list of types.
        /// </summary>
        public required string Name { get; init; }

        /// <summary>
        ///     Gets or initializes the value that the example shows.
        /// </summary>
        public required FormattedValue Value { get; init; }

        /// <summary>
        ///     Gets or initializes the C# expression that creates the value.
        /// </summary>
        public required string Code { get; init; }
    }
}
