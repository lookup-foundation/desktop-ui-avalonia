using CommunityToolkit.Mvvm.ComponentModel;

namespace LookupFoundation.UI.Avalonia.Playground.SampleData;

/// <summary>
///     Represents a city that the examples list, pick, sort, group, and edit.
/// </summary>
[PublicAPI]
public sealed partial class City : ObservableObject
{
    /// <summary>
    ///     Gets or sets the name of the city.
    /// </summary>
    [ObservableProperty]
    public partial string Name { get; set; } = string.Empty;

    /// <summary>
    ///     Gets or sets the country of the city.
    /// </summary>
    [ObservableProperty]
    public partial string Country { get; set; } = string.Empty;

    /// <summary>
    ///     Gets or sets the continent of the city.
    /// </summary>
    [ObservableProperty]
    public partial string Continent { get; set; } = string.Empty;

    /// <summary>
    ///     Gets or sets the offset of the standard time of the city from UTC, such as <c>UTC+1</c>.
    /// </summary>
    [ObservableProperty]
    public partial string TimeZone { get; set; } = string.Empty;

    /// <summary>
    ///     Gets or sets the number of people who live in the city, rounded.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Density))]
    public partial int Population { get; set; }

    /// <summary>
    ///     Gets or sets the area of the city in square kilometers, rounded.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Density))]
    public partial int Area { get; set; }

    /// <summary>
    ///     Gets or sets a value indicating whether the city is the capital of its country.
    /// </summary>
    [ObservableProperty]
    public partial bool IsCapital { get; set; }

    /// <summary>
    ///     Gets the number of people per square kilometer.
    /// </summary>
    /// <value>0 for a city without an area.</value>
    public int Density => Area == 0 ? 0 : Population / Area;

    /// <summary>
    ///     Creates the two cities that the state matrices of the table examples show.
    /// </summary>
    /// <returns>New instances on each call: an edit in one state doesn't change the others.</returns>
    /// <remarks>
    ///     The cities of the states stay hand-written for the comparison of screenshots.
    ///     <see cref="FakerExtensions" /> draws the cities of the other examples.
    /// </remarks>
    public static List<City> CreateStateCities()
    {
        return
        [
            new City
            {
                Name = "Lisbon",
                Country = "Portugal",
                Continent = "Europe",
                Population = 545_000,
                Area = 100,
                IsCapital = true
            },
            new City
            {
                Name = "Porto",
                Country = "Portugal",
                Continent = "Europe",
                Population = 232_000,
                Area = 41
            }
        ];
    }
}
