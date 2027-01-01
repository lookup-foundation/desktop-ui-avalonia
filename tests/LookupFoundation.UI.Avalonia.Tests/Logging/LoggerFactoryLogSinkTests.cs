using Avalonia.Controls;
using Avalonia.Logging;
using LookupFoundation.UI.Avalonia.Logging;
using Microsoft.Extensions.Logging;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Logging;

[TestExecutor<HeadlessTestExecutor>]
internal sealed class LoggerFactoryLogSinkTests
{
    [Test]
    public async Task Log_ControlFailure_WritesTheMessageAndTheExceptionToTheAreaCategory()
    {
        // Arrange
        var loggerFactory = new RecordingLoggerFactory();
        var sink = new LoggerFactoryLogSink(loggerFactory);
        var exception = new InvalidOperationException("The image could not be decoded.");
        var source = new Border { Name = "Avatar" };

        // Act
        sink.Log(LogEventLevel.Error, LogArea.Control, source, "The picture of {Person} failed: {Exception}", "Ada", exception);

        // Assert
        var entry = loggerFactory.Entries.Single();
        using (Assert.Multiple())
        {
            await Assert.That(entry.Category).IsEqualTo("Avalonia.Control");
            await Assert.That(entry.Level).IsEqualTo(LogLevel.Error);
            await Assert.That(entry.Message).IsEqualTo("The picture of 'Ada' failed: 'The image could not be decoded.' (Border #Avatar)");
            await Assert.That(entry.Exception).IsSameReferenceAs(exception);
        }
    }

    [Test]
    [Arguments(LogEventLevel.Verbose, LogLevel.Trace)]
    [Arguments(LogEventLevel.Debug, LogLevel.Debug)]
    [Arguments(LogEventLevel.Information, LogLevel.Information)]
    [Arguments(LogEventLevel.Warning, LogLevel.Warning)]
    [Arguments(LogEventLevel.Error, LogLevel.Error)]
    [Arguments(LogEventLevel.Fatal, LogLevel.Critical)]
    public async Task Log_EachLevel_MapsToTheLoggingLevel(LogEventLevel level, LogLevel expectedLevel)
    {
        // Arrange
        var loggerFactory = new RecordingLoggerFactory();
        var sink = new LoggerFactoryLogSink(loggerFactory);

        // Act
        sink.Log(level, LogArea.Binding, source: null, "Binding failed");

        // Assert
        await Assert.That(loggerFactory.Entries.Single().Level).IsEqualTo(expectedLevel);
    }

    [Test]
    public async Task Log_LevelBelowTheMinimum_WritesNothing()
    {
        // Arrange
        var loggerFactory = new RecordingLoggerFactory(LogLevel.Warning);
        var sink = new LoggerFactoryLogSink(loggerFactory);

        // Act
        var isEnabled = sink.IsEnabled(LogEventLevel.Information, LogArea.Layout);
        sink.Log(LogEventLevel.Information, LogArea.Layout, source: null, "Measured {Count} controls", 12);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(isEnabled).IsFalse();
            await Assert.That(loggerFactory.Entries).IsEmpty();
        }
    }

    [Test]
    public async Task Log_EscapedBracesAndMissingValues_RendersTheTemplateLiterally()
    {
        // Arrange
        var loggerFactory = new RecordingLoggerFactory();
        var sink = new LoggerFactoryLogSink(loggerFactory);

        // Act
        sink.Log(LogEventLevel.Warning, LogArea.Property, source: null, "Value {{literal}} of {Name} and {Missing}", "Width");

        // Assert
        await Assert.That(loggerFactory.Entries.Single().Message).IsEqualTo("Value {literal} of 'Width' and ''");
    }
}
