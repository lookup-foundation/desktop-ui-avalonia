using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Diagnosers;
using BenchmarkDotNet.Running;
using LookupFoundation.UI.Avalonia.Benchmarks.Controls;

var configuration = ManualConfig.Create(DefaultConfig.Instance)
    .AddDiagnoser(MemoryDiagnoser.Default);

BenchmarkRunner.Run<EqualPanelBenchmark>(configuration, args);
