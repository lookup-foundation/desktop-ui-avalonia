using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Markup.Xaml.Styling;
using Avalonia.Threading;
using BenchmarkDotNet.Attributes;
using LookupFoundation.UI.Avalonia.Markdown;

namespace LookupFoundation.UI.Avalonia.Benchmarks.Markdown;

// ```
//
// BenchmarkDotNet v0.16.0-preview.2, Linux CachyOS
// AMD Ryzen 9 9950X3D 4.82GHz, 1 CPU, 32 logical and 16 physical cores
// Memory: 91.95 GB Total, 9.57 GB Available
// .NET SDK 11.0.101
//   [Host]     : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v4
//   Job-JVNPEC : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v4
//
// MaxIterationCount=20
//
// ```
//
// | Method | SectionCount |        Mean |     Error |    StdDev |      Gen0 |      Gen1 | Allocated |
// |--------|-------------:|------------:|----------:|----------:|----------:|----------:|----------:|
// | Load   |            1 |    10.13 ms |  0.964 ms |  1.110 ms |   62.5000 |   31.2500 |   3.31 MB |
// | Load   |          100 | 1,075.19 ms | 40.489 ms | 39.766 ms | 6000.0000 | 5000.0000 | 321.31 MB |

/// <summary>
///     Measures the time from a Markdown text to its layout in an open window.
/// </summary>
/// <remarks>A section has 1 KB and contains each element that needs no picture.</remarks>
[MaxIterationCount(20)]
[UsedImplicitly(ImplicitUseTargetFlags.WithMembers)]
public class MarkdownViewBenchmark
{
    private const string Section =
        """
        ## Heading

        Text with a **bold** word, an *italic* word, `code`, and a [link](https://example.com). The text continues on the next line of a window, because a paragraph of a real document is longer than one line.

        - First item with a `name`
        - Second item, which is longer than the other items of this list and continues on the next line of the window
            - Item inside another item
        - https://github.com/octocat/Hello-World/issues/1

        1. First step
        2. Second step

        - [x] Finished task
        - [ ] Open task

        > Quote of another text

        > [!NOTE]
        > Alert with a text

        | Name | Material | Quantity |
        |:-----|:--------:|---------:|
        | Chair | Wood | 12 |
        | Table | Steel | 4 |
        | Lamp | Glass | 120 |

        ```csharp
        foreach (var product in products)
        {
            Console.WriteLine(product.Name);
        }
        ```

        Text after the code, with a <kbd>Ctrl</kbd> key.<br>The last line of the section has a comparison: https://github.com/octocat/Hello-World/compare/1.0.0...1.1.0


        """;

    private string _markdown = null!;
    private Window _window = null!;

    [Params(1, 100)]
    public int SectionCount { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        AppBuilder.Configure<Application>().UseSkia().UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false }).SetupWithoutStarting();
        foreach (var source in new Uri[] { new("avares://LookupFoundation.UI.Avalonia/Styles/Styles.axaml"), new("avares://LookupFoundation.UI.Avalonia.Markdown/Styles/Styles.axaml") })
        {
            Application.Current!.Styles.Add(new StyleInclude(source) { Source = source });
        }

        _markdown = string.Concat(Enumerable.Repeat(Section, SectionCount));
        _window = new Window { Width = 800, Height = 600 };
        _window.Show();
    }

    [Benchmark]
    public Size Load()
    {
        var view = new MarkdownView { Markdown = _markdown };
        _window.Content = new ScrollViewer { Content = view };
        Dispatcher.UIThread.RunJobs();

        return view.Bounds.Size;
    }
}
