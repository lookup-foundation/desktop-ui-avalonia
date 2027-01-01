using System.Globalization;
using Bogus;
using Humanizer;

namespace LookupFoundation.UI.Avalonia.Playground.SampleData;

/// <summary>
///     Contains the <see cref="Faker" /> extension that generates the Markdown texts of the examples.
/// </summary>
[PublicAPI]
public static class MarkdownSampleExtensions
{
    /// <summary>
    ///     The repository in the links that GitHub shortens: the example repository of GitHub.
    /// </summary>
    private const string RepositoryUrl = "https://github.com/octocat/Hello-World";

    /// <summary>
    ///     The kinds of alerts in the order of the documentation of GitHub.
    /// </summary>
    private static readonly string[] AlertKinds = ["NOTE", "TIP", "IMPORTANT", "WARNING", "CAUTION"];

    /// <summary>
    ///     Defines extensions for <see cref="Faker" />.
    /// </summary>
    /// <param name="faker">The generator of the words, the numbers, and the addresses of the pictures.</param>
    extension(Faker faker)
    {
        /// <summary>
        ///     Generates one Markdown text for each element of the syntax, and a text with every element.
        /// </summary>
        /// <returns>The texts. The first one contains every element.</returns>
        public IReadOnlyList<MarkdownSample> MarkdownSamples()
        {
            MarkdownSample[] samples =
            [
                new() { Name = "Text", Markdown = faker.WriteText() },
                new() { Name = "Headings", Markdown = faker.WriteHeadings() },
                new() { Name = "Lists", Markdown = faker.WriteLists() },
                new() { Name = "Tasks", Markdown = faker.WriteTasks() },
                new() { Name = "Quotes", Markdown = faker.WriteQuotes() },
                new() { Name = "Alerts", Markdown = string.Join("\n\n", AlertKinds.Select(kind => $"> [!{kind}]\n> {faker.WriteSentence()}")) },
                new() { Name = "Code", Markdown = faker.WriteCode() },
                new() { Name = "Table", Markdown = faker.WriteTable() },
                new() { Name = "Pictures", Markdown = faker.WritePictures() },
                new() { Name = "Links", Markdown = faker.WriteLinks() },
                new() { Name = "Long lines", Markdown = faker.WriteLongLines() }
            ];

            return [new MarkdownSample { Name = "Everything", Markdown = string.Join("\n\n", samples.Select(static sample => $"## {sample.Name}\n\n{sample.Markdown}")) }, .. samples];
        }

        private string WriteSentence()
        {
            return faker.Hacker.Phrase().Transform(To.SentenceCase);
        }

        private string WriteText()
        {
            return $"""
                    {faker.WriteSentence()} **{faker.Commerce.ProductName()}** is *{faker.Commerce.ProductAdjective().ToLowerInvariant()}*, ~~{faker.Commerce.ProductAdjective().ToLowerInvariant()}~~, and `{faker.Hacker.Abbreviation()}`.

                    {faker.WriteSentence()}<br>{faker.WriteSentence()}

                    Press <kbd>Ctrl</kbd> + <kbd>C</kbd> to copy the selected text.
                    """;
        }

        private string WriteHeadings()
        {
            return string.Join("\n\n", Enumerable.Range(1, 6).Select(level => $"{new string('#', level)} {faker.Commerce.ProductName()}\n\n{faker.WriteSentence()}"));
        }

        private string WriteLists()
        {
            return $"""
                    - {faker.Commerce.ProductName()}
                    - {faker.Commerce.ProductName()}
                        - {faker.Commerce.ProductMaterial()}
                        - {faker.Commerce.ProductMaterial()}
                    - {faker.WriteSentence()} {faker.WriteSentence()}

                    1. {faker.WriteSentence()}
                    2. {faker.WriteSentence()}
                        1. {faker.WriteSentence()}
                    3. {faker.WriteSentence()}
                    """;
        }

        private string WriteTasks()
        {
            return $"""
                    - [x] {faker.WriteTask()}
                    - [x] {faker.WriteTask()}
                    - [ ] {faker.WriteTask()}
                    """;
        }

        private string WriteTask()
        {
            return $"{faker.Hacker.Verb()} the {faker.Hacker.Adjective()} {faker.Hacker.Noun()}".Humanize(LetterCasing.Sentence);
        }

        private string WriteQuotes()
        {
            return $"""
                    > {faker.WriteSentence()}

                    {faker.WriteSentence()}

                    > {faker.WriteSentence()}
                    >
                    > > {faker.WriteSentence()}
                    """;
        }

        private string WriteCode()
        {
            return $$"""
                     Call `ToString` to format the {{faker.Hacker.Noun()}}.

                     ```csharp
                     foreach (var product in products.Where(product => product.Price < {{faker.Random.Number(10, 100)}}))
                     {
                         Console.WriteLine(product.Name);
                     }
                     ```

                     ```json
                     {
                       "name": "{{faker.Commerce.ProductName()}}",
                       "material": "{{faker.Commerce.ProductMaterial()}}"
                     }
                     ```
                     """;
        }

        private string WriteTable()
        {
            var rows = Enumerable.Range(0, 4).Select(_ => $"| {faker.Commerce.ProductName()} | {faker.Commerce.ProductMaterial()} | {faker.Random.Number(1, 500)} |");

            return $"| Product | Material | Quantity |\n|:--------|:--------:|---------:|\n{string.Join('\n', rows)}";
        }

        private string WritePictures()
        {
            return $"""
                    ![{faker.Commerce.ProductName()}]({faker.WritePictureAddress(640, 360)})

                    A small picture has its original size:

                    <img alt="{faker.Commerce.ProductName()}" src="{faker.WritePictureAddress(96, 96)}">

                    The next picture has one source for the light theme and one for the dark theme:

                    <picture>
                      <source media="(prefers-color-scheme: dark)" srcset="{faker.WritePictureAddress(320, 180)}">
                      <img alt="{faker.Commerce.ProductName()}" src="{faker.WritePictureAddress(320, 180)}">
                    </picture>

                    If a picture fails to load, the view shows its description, its address, and the error:

                    ![{faker.Commerce.ProductName()}](https://example.com/picture.png)
                    """;
        }

        private string WritePictureAddress(int width, int height)
        {
            return $"https://picsum.photos/seed/{faker.Lorem.Word()}/{width}/{height}";
        }

        private string WriteLinks()
        {
            var version = faker.Random.Number(1, 9);

            return $"""
                    - A link with a text: [{faker.Company.CompanyName()}](https://example.com)
                    - An address: https://example.com
                    - An issue: {RepositoryUrl}/issues/{faker.Random.Number(1, 500)}
                    - A comparison: {RepositoryUrl}/compare/{version}.0.0...{version}.1.0
                    """;
        }

        private string WriteLongLines()
        {
            const int columnCount = 10;

            var address = $"https://example.com/{string.Join('/', faker.Lorem.Words(12))}";
            var header = string.Concat(Enumerable.Range(1, columnCount).Select(static month => $"| {CultureInfo.InvariantCulture.DateTimeFormat.GetMonthName(month)} "));
            var row = string.Concat(Enumerable.Range(1, columnCount).Select(_ => $"| {faker.Random.Number(1000, 999_999).ToString("N0", CultureInfo.InvariantCulture)} "));

            return $"""
                    {address}

                    {header}|
                    {string.Concat(Enumerable.Repeat("|---:", columnCount))}|
                    {row}|

                    ```
                    {string.Join(' ', Enumerable.Range(0, 3).Select(_ => faker.WriteSentence()))}
                    ```
                    """;
        }
    }
}
