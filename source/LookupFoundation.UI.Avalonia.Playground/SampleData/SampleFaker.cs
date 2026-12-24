using Bogus;

namespace LookupFoundation.UI.Avalonia.Playground.SampleData;

/// <summary>
///     Provides the generator of the sample data that the examples show, such as names, files, and table rows.
/// </summary>
/// <remarks>
///     Every generator starts from the same seed.
///     Every run of the gallery shows the same data.
///     A value that an example explains, such as an option, a size, or a state, stays hand-written in its view model.
/// </remarks>
[PublicAPI]
public static class SampleFaker
{
    /// <summary>
    ///     The seed of every generator.
    /// </summary>
    private const int Seed = 12_666_245;

    /// <summary>
    ///     Creates a generator that draws the same values as every other generator this method creates.
    /// </summary>
    /// <returns>A new generator at the start of the seeded sequence.</returns>
    public static Faker Create()
    {
        return new Faker
        {
            Random = new Randomizer(Seed)
        };
    }
}
