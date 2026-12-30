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
                                              ? new QuantityValue($"{temperature:N1}", "°C")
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
            new ValueExample("Quantity", new QuantityValue("900", "mm"), """new QuantityValue("900", "mm")"""),
            new ValueExample("Vector", new VectorValue("0", "-1", "0"), """new VectorValue("0", "-1", "0")"""),
            new ValueExample("Text", new TextValue("Oak veneer\nThree hinges\nOne lock"), """new TextValue("Oak veneer\nThree hinges\nOne lock")"""),
            new ValueExample("Path", new PathValue(@"C:\Manuals\Door.pdf"), """new PathValue(@"C:\Manuals\Door.pdf")"""),
            new ValueExample("Color", new ColorValue(Colors.DodgerBlue), "new ColorValue(Colors.DodgerBlue)"),
            new ValueExample("Link", new LinkValue("Entrance door", "Product", OpenExampleCommand), """new LinkValue("Entrance door", "Product", OpenCommand)"""),
            new ValueExample("Missing object", new NullValue(), "new NullValue()"),
            new ValueExample("Missing text or number", new NullValue(NullValueKind.Text), "new NullValue(NullValueKind.Text)"),
            new ValueExample("Missing color", new NullValue(NullValueKind.Color), "new NullValue(NullValueKind.Color)"),
            new ValueExample("Error", new ErrorValue("TimeoutException", "The price service took more than 30 seconds to respond."), """new ErrorValue("TimeoutException", "The price service took more than 30 seconds to respond.")"""),
            new ValueExample("State", new StateValue("Calculated at checkout", "The date depends on the delivery address."), """new StateValue("Calculated at checkout", "The date depends on the delivery address.")""")
        ];

        SelectedType = ValueTypes[0];

        var manufacturer = faker.Company.CompanyName();
        Properties =
        [
            new InspectedProperty { Name = "Width", Value = new QuantityValue("900", "mm") },
            new InspectedProperty { Name = "Hinges", Value = new QuantityValue("3", string.Empty) },
            new InspectedProperty { Name = "Position", Value = new VectorValue("1200", "350", "0") },
            new InspectedProperty { Name = "Material", Value = new TextValue(faker.Commerce.ProductMaterial()) },
            new InspectedProperty { Name = "Description", Value = new TextValue(string.Join(separator: '\n', faker.Commerce.ProductName(), faker.Commerce.ProductName(), faker.Commerce.ProductName())) },
            new InspectedProperty { Name = "Notes", Value = new TextValue(faker.Lorem.Sentence(wordCount: 20)) },
            new InspectedProperty { Name = "Label", Value = new TextValue(string.Empty) },
            new InspectedProperty { Name = "Manual", Value = new PathValue($@"C:\Manuals\{faker.DocumentName("pdf")}") },
            new InspectedProperty { Name = "Color", Value = new ColorValue(Color.Parse("#8E562E")) },
            new InspectedProperty { Name = "Glass", Value = new ColorValue(Color.Parse("#801E90FF")) },
            new InspectedProperty { Name = "Second color", Value = new NullValue(NullValueKind.Color) },
            new InspectedProperty { Name = "Manufacturer", Value = new LinkValue(manufacturer, "Company", new RelayCommand(() => PropertiesOutput = $"Opened {manufacturer}")) },
            new InspectedProperty { Name = "Successor", Value = new NullValue() },
            new InspectedProperty { Name = "Weight", Value = new NullValue(NullValueKind.Text) },
            new InspectedProperty { Name = "Price", Value = new ErrorValue("TimeoutException", "The price service took more than 30 seconds to respond.") },
            new InspectedProperty { Name = "Delivery date", Value = new StateValue("Calculated at checkout", "The date depends on the delivery address.") }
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
    ///     Gets the line under the list of properties that reports a click on the manufacturer.
    /// </summary>
    /// <value>An empty string until the first click.</value>
    [ObservableProperty]
    public partial string PropertiesOutput { get; private set; } = string.Empty;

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
            1 => new QuantityValue($"{temperature:N1}", "°C"),
            2 => new ColorValue(StatusColors[number % StatusColors.Length]),
            3 => new VectorValue($"{temperature:N1}", $"{temperature / 2:N1}", "0"),
            _ => new ErrorValue("TimeoutException", "The sensor took more than 5 seconds to respond.")
        };
    }

    /// <summary>
    ///     Represents a value of the first example with its name and its C#.
    /// </summary>
    /// <param name="Name">The name of the value in the list of types.</param>
    /// <param name="Value">The value that the example shows.</param>
    /// <param name="Code">The C# expression that creates the value.</param>
    public sealed record ValueExample(string Name, FormattedValue Value, string Code);
}
