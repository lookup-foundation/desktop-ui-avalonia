using Microsoft.Extensions.Logging;

namespace LookupFoundation.UI.Avalonia.Tests.Logging;

/// <summary>
///     Represents a logger factory that records the entries of every logger it creates, from the specified minimum level.
/// </summary>
internal sealed class RecordingLoggerFactory(LogLevel minimumLevel = LogLevel.Trace) : ILoggerFactory
{
    public List<RecordedEntry> Entries { get; } = [];

    public LogLevel MinimumLevel { get; } = minimumLevel;

    public ILogger CreateLogger(string categoryName)
    {
        return new RecordingLogger(this, categoryName);
    }

    public void AddProvider(ILoggerProvider provider)
    {
        throw new NotSupportedException();
    }

    public void Dispose()
    {
    }

    private sealed class RecordingLogger(RecordingLoggerFactory factory, string categoryName) : ILogger
    {
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull
        {
            return null;
        }

        public bool IsEnabled(LogLevel logLevel)
        {
            return logLevel >= factory.MinimumLevel;
        }

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
            if (IsEnabled(logLevel))
            {
                factory.Entries.Add(new RecordedEntry(categoryName, logLevel, formatter(state, exception), exception));
            }
        }
    }
}

/// <summary>
///     Represents an entry that a <see cref="RecordingLoggerFactory" /> recorded.
/// </summary>
internal sealed record RecordedEntry(string Category, LogLevel Level, string Message, Exception? Exception);
