using Bogus;
using Humanizer;

namespace LookupFoundation.UI.Avalonia.Playground.SampleData;

/// <summary>
///     Provides the <see cref="Faker" /> extensions that draw the sample data of the examples.
/// </summary>
[PublicAPI]
public static class FakerExtensions
{
    /// <summary>
    ///     The shortest time between two drawn comments, in minutes.
    /// </summary>
    private const int MinimumCommentGapMinutes = 5;

    /// <summary>
    ///     The longest time between two drawn comments, in minutes: one day.
    /// </summary>
    private const int MaximumCommentGapMinutes = 24 * 60;

    /// <summary>
    ///     The number of people who write the comments of a drawn discussion.
    /// </summary>
    private const int DiscussionAuthorCount = 3;

    /// <summary>
    ///     The countries of the drawn cities with the continent of each country.
    /// </summary>
    private static readonly (string Country, string Continent)[] Countries =
    [
        ("Portugal", "Europe"),
        ("Norway", "Europe"),
        ("Austria", "Europe"),
        ("South Korea", "Asia"),
        ("Vietnam", "Asia"),
        ("Kenya", "Africa"),
        ("Ghana", "Africa"),
        ("Canada", "North America"),
        ("Uruguay", "South America"),
        ("New Zealand", "Oceania")
    ];

    /// <summary>
    ///     The texts of the drawn comments.
    /// </summary>
    private static readonly string[] CommentTexts =
    [
        "Looks good to me.",
        "Can we move the review to Thursday?",
        "I updated the numbers in the second table.",
        "Thanks, this reads much better now.",
        "Who takes the next step?",
        "The link in the summary is broken.",
        "Let's use the old layout for now.",
        "I added a few notes to the draft."
    ];

    /// <summary>
    ///     The subjects of the drawn document names, after the drawn area, such as <c>Research plan</c>.
    /// </summary>
    private static readonly string[] DocumentSubjects = ["report", "plan", "notes", "budget", "summary", "review", "schedule"];

    /// <summary>
    ///     The names of the yes-or-no properties of the drawn products.
    /// </summary>
    private static readonly string[] YesNoProperties = ["Fire rated", "Hardware included", "Water resistant", "Recyclable", "Assembly required", "Warranty included"];

    /// <summary>
    ///     The kinds of file the examples show, named for the file list by the extension.
    /// </summary>
    private static readonly Dictionary<string, string> FileKinds = new()
    {
        ["docx"] = "Document",
        ["xlsx"] = "Spreadsheet",
        ["pdf"] = "PDF document",
        ["txt"] = "Text document",
        ["md"] = "Markdown document",
        ["jpg"] = "JPEG image",
        ["png"] = "PNG image"
    };

    /// <summary>
    ///     Defines extensions for <see cref="Faker" />.
    /// </summary>
    /// <param name="faker">The generator that draws every random part of the data.</param>
    extension(Faker faker)
    {
        /// <summary>
        ///     Draws the cities of the table examples: the capital and a second city of each of ten countries on six continents.
        /// </summary>
        /// <returns>Twenty cities with distinct names, each country's capital first.</returns>
        public List<City> Cities()
        {
            var names = faker.CityNames(Countries.Length * 2);
            var cities = new List<City>(names.Count);

            for (var position = 0; position < names.Count; position++)
            {
                var (country, continent) = Countries[position / 2];
                var isCapital = position % 2 == 0;

                cities.Add(new City
                {
                    Name = names[position],
                    Country = country,
                    Continent = continent,
                    Population = faker.Random.Int(isCapital ? 400 : 100, isCapital ? 9_000 : 3_000) * 1_000,
                    Area = faker.Random.Int(isCapital ? 100 : 20, isCapital ? 3_000 : 1_000),
                    IsCapital = isCapital
                });
            }

            return cities;
        }

        /// <summary>
        ///     Draws the cities of the time zone example, from west to east.
        /// </summary>
        /// <param name="count">The number of cities.</param>
        /// <returns>The cities with distinct names and distinct offsets from UTC, ordered by the offset.</returns>
        public List<City> CitiesInTimeZones(int count)
        {
            var names = faker.CityNames(count);
            var offsets = faker.Random.ListItems(Enumerable.Range(start: -10, count: 23).ToList(), count).Order().ToList();

            return [.. names.Select((name, position) => new City { Name = name, TimeZone = FormatOffset(offsets[position]) })];
        }

        /// <summary>
        ///     Draws distinct city names.
        /// </summary>
        /// <param name="count">The number of names.</param>
        /// <returns>The names in the order they were drawn.</returns>
        public List<string> CityNames(int count)
        {
            return DrawDistinct(count, faker.Address.City);
        }

        /// <summary>
        ///     Draws the comments of a discussion between three people, from the newest to the oldest.
        /// </summary>
        /// <param name="now">The local time the newest comment follows.</param>
        /// <param name="count">The number of comments.</param>
        /// <returns>The comments, each written between a few minutes and a day before the next.</returns>
        /// <remarks>
        ///     Each person writes a third of the comments, rounded up or down.
        ///     The order of the authors is random.
        /// </remarks>
        public List<Comment> Comments(DateTime now, int count)
        {
            var authors = DrawDistinct(DiscussionAuthorCount, () => faker.Name.FullName());
            var authorIndexes = faker.Random.Shuffle(Enumerable.Range(start: 0, count).Select(position => position % DiscussionAuthorCount)).ToList();
            var comments = new List<Comment>(count);
            var createdTime = now;

            for (var position = 0; position < count; position++)
            {
                createdTime -= TimeSpan.FromMinutes(faker.Random.Int(MinimumCommentGapMinutes, MaximumCommentGapMinutes));
                comments.Add(new Comment
                {
                    Author = authors[authorIndexes[position]],
                    Text = faker.PickRandom(CommentTexts),
                    CreatedTime = createdTime
                });
            }

            return comments;
        }

        /// <summary>
        ///     Draws the name of a document, such as <c>Research plan.docx</c>.
        /// </summary>
        /// <param name="extension">The extension of the file, without the period.</param>
        /// <returns>The drawn area and subject with the extension.</returns>
        public string DocumentName(string extension)
        {
            return $"{faker.Name.JobArea()} {faker.PickRandom(DocumentSubjects)}.{extension}";
        }

        /// <summary>
        ///     Draws a file with its kind and size.
        /// </summary>
        /// <param name="extension">The extension of the file, without the period.</param>
        /// <returns>The file.</returns>
        /// <remarks>An image extension draws the name of a place.</remarks>
        public FileEntry File(string extension)
        {
            var isImage = extension is "jpg" or "png";
            var name = isImage ? $"{faker.Address.City()}.{extension}" : faker.DocumentName(extension);
            var length = isImage
                ? faker.Random.Long((long)80.Kilobytes().Bytes, (long)4.Megabytes().Bytes)
                : faker.Random.Long((long)2.Kilobytes().Bytes, (long)2.Megabytes().Bytes);

            return new FileEntry
            {
                Name = name,
                Details = $"{FileKinds[extension]} · {length.Bytes().Humanize("0.#")}"
            };
        }

        /// <summary>
        ///     Draws the files the list examples show.
        /// </summary>
        /// <returns>Six files of five kinds.</returns>
        public List<FileEntry> Files()
        {
            return [.. ((string[])["docx", "xlsx", "pdf", "txt", "jpg", "jpg"]).Select(faker.File)];
        }

        /// <summary>
        ///     Draws the files of a long list, each of a kind the examples show.
        /// </summary>
        /// <param name="count">The number of files.</param>
        /// <returns>The files in the order they were drawn.</returns>
        public List<FileEntry> Files(int count)
        {
            return [.. Enumerable.Range(start: 0, count).Select(_ => faker.File(faker.PickRandom(FileKinds.Keys.ToArray())))];
        }

        /// <summary>
        ///     Creates the folders the tree examples show, with drawn files in them.
        /// </summary>
        /// <returns>Three folders with nested folders and files, an empty folder, and a file at the top level.</returns>
        /// <remarks>
        ///     The names of the folders are fixed and state the content of each folder.
        ///     The generator draws only the files.
        /// </remarks>
        public List<FileEntry> Folders()
        {
            return
            [
                Folder("Documents",
                [
                    Folder("Reports", [faker.File("docx"), faker.File("xlsx")]),
                    Folder("Letters", [faker.File("pdf")]),
                    faker.File("txt")
                ]),
                Folder("Pictures",
                [
                    Folder("Holidays", [faker.File("jpg"), faker.File("jpg")]),
                    faker.File("png")
                ]),
                Folder("Downloads", []),
                faker.File("txt")
            ];
        }

        /// <summary>
        ///     Creates the folders of a tree with five levels, with drawn files in them.
        /// </summary>
        /// <returns>Two folders with the files of each month, grouped by subject, year, and month.</returns>
        /// <remarks>
        ///     The names of the folders are fixed.
        ///     The generator draws only the files.
        /// </remarks>
        public List<FileEntry> NestedFolders()
        {
            return
            [
                Folder("Documents",
                [
                    Folder("Invoices", Years("pdf", "xlsx")),
                    Folder("Reports", Years("docx", "xlsx", "pdf"))
                ]),
                Folder("Pictures",
                [
                    Folder("Events", Years("jpg", "png")),
                    Folder("Holidays", Years("jpg"))
                ])
            ];

            List<FileEntry> Years(params string[] extensions)
            {
                return [.. ((string[])["2025", "2026"]).Select(year => Folder(year, Months(extensions)))];
            }

            List<FileEntry> Months(string[] extensions)
            {
                return [.. ((string[])["January", "February", "March"]).Select(month => Folder(month, [.. Enumerable.Range(start: 0, faker.Random.Int(min: 3, max: 6)).Select(_ => faker.File(faker.PickRandom(extensions)))]))];
            }
        }

        /// <summary>
        ///     Draws the opening hours of a shop, one entry for each day, such as <c>9:00 to 18:00</c>.
        /// </summary>
        /// <param name="count">The number of days.</param>
        /// <returns>The hours of each day, opening between 8:00 and 10:00 and closing between 16:00 and 20:00.</returns>
        public List<string> OpeningHours(int count)
        {
            return [.. Enumerable.Range(start: 0, count).Select(_ => $"{faker.Random.Int(min: 8, max: 10)}:00 to {faker.Random.Int(min: 16, max: 20)}:00")];
        }

        /// <summary>
        ///     Draws the material of a product, such as <c>Wooden</c>.
        /// </summary>
        /// <returns>The property named <c>Material</c> with the drawn material.</returns>
        public ProductProperty MaterialProperty()
        {
            return new ProductProperty
            {
                Name = "Material",
                Value = faker.Commerce.ProductMaterial()
            };
        }

        /// <summary>
        ///     Draws the properties of a product with short values.
        /// </summary>
        /// <returns>The material, the color, the department, and the bar code.</returns>
        public List<ProductProperty> ProductProperties()
        {
            return
            [
                faker.MaterialProperty(),
                new ProductProperty { Name = "Color", Value = faker.Commerce.Color() },
                new ProductProperty { Name = "Department", Value = faker.Commerce.Department() },
                new ProductProperty { Name = "Bar code", Value = faker.Commerce.Ean13() }
            ];
        }

        /// <summary>
        ///     Draws the names of the yes-or-no properties of a product, such as <c>Fire rated</c>.
        /// </summary>
        /// <param name="count">The number of names.</param>
        /// <returns>Distinct names in the order they were drawn.</returns>
        public List<string> YesNoPropertyNames(int count)
        {
            return [.. faker.Random.ListItems(YesNoProperties, count)];
        }

        /// <summary>
        ///     Draws the name of a folder, such as <c>Research reports</c>.
        /// </summary>
        /// <returns>The drawn area and the plural of a drawn subject.</returns>
        public string FolderName()
        {
            return $"{faker.Name.JobArea()} {faker.PickRandom(DocumentSubjects).Pluralize(inputIsKnownToBeSingular: false)}";
        }
    }

    /// <summary>
    ///     Draws values until the specified number of them are distinct.
    /// </summary>
    /// <param name="count">The number of distinct values.</param>
    /// <param name="draw">Draws one value.</param>
    /// <returns>The distinct values in the order they were drawn.</returns>
    private static List<string> DrawDistinct(int count, Func<string> draw)
    {
        return Enumerable.Repeat(draw, int.MaxValue)
            .Select(drawValue => drawValue.Invoke())
            .Distinct()
            .Take(count)
            .ToList();
    }

    /// <summary>
    ///     Writes an offset from UTC in hours, such as <c>UTC−8</c> or <c>UTC+0</c>.
    /// </summary>
    /// <param name="hours">The offset in hours.</param>
    /// <returns>The offset with a minus sign for a zone west of UTC.</returns>
    private static string FormatOffset(int hours)
    {
        return hours < 0 ? $"UTC−{-hours}" : $"UTC+{hours}";
    }

    /// <summary>
    ///     Creates a folder with the specified entries.
    /// </summary>
    /// <param name="name">The name of the folder.</param>
    /// <param name="children">The entries of the folder.</param>
    /// <returns>The folder.</returns>
    private static FileEntry Folder(string name, IReadOnlyList<FileEntry> children)
    {
        return new FileEntry
        {
            Name = name,
            Children = children
        };
    }
}
