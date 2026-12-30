using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Diagnosers;
using BenchmarkDotNet.Running;
using LookupFoundation.UI.Avalonia.Benchmarks.Controls;
using LookupFoundation.UI.Avalonia.Benchmarks.Inspection;
using LookupFoundation.UI.Avalonia.Benchmarks.Markdown;

var configuration = ManualConfig.Create(DefaultConfig.Instance)
    .AddDiagnoser(MemoryDiagnoser.Default);

BenchmarkRunner.Run([typeof(EqualPanelBenchmark), typeof(MeshPictureBenchmark), typeof(PictureBenchmark), typeof(SolidPictureBenchmark), typeof(MarkdownViewBenchmark)], configuration, args);
