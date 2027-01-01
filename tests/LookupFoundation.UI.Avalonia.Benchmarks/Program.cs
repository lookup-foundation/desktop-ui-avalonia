using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Diagnosers;
using BenchmarkDotNet.Running;
using LookupFoundation.UI.Avalonia.Benchmarks.Controls;
using LookupFoundation.UI.Avalonia.Benchmarks.Inspection;
using LookupFoundation.UI.Avalonia.Benchmarks.Markdown;
using LookupFoundation.UI.Avalonia.Benchmarks.TreeDataGrid;

var configuration = ManualConfig.Create(DefaultConfig.Instance)
    .AddDiagnoser(MemoryDiagnoser.Default);

BenchmarkRunner.Run([typeof(EqualPanelBenchmark), typeof(ItemsStackPanelBenchmark), typeof(MeshPictureBenchmark), typeof(PictureBenchmark), typeof(SolidPictureBenchmark), typeof(MarkdownViewBenchmark), typeof(StickyRowsBenchmark)], configuration, args);
