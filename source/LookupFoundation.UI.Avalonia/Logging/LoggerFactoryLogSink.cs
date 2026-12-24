using System.Collections.Concurrent;
using System.Text;
using Avalonia;
using Avalonia.Logging;
using Microsoft.Extensions.Logging;

namespace LookupFoundation.UI.Avalonia.Logging;

/// <summary>
///     Represents an Avalonia log sink that writes the entries of Avalonia and of the library controls to the providers of an <see cref="ILoggerFactory" />.
/// </summary>
/// <param name="loggerFactory">The factory whose providers receive the entries.</param>
/// <remarks>
///     <para>The application assigns the sink to <see cref="global::Avalonia.Logging.Logger.Sink" /> after it builds its host, in place of <c>LogToTrace</c>.</para>
///     <para>
///         Each Avalonia log area writes to the category <c>Avalonia.&lt;area&gt;</c>, such as <c>Avalonia.Binding</c>.
///         The logging filters of the application apply to that category.
///         The levels map one to one, with <see cref="LogEventLevel.Verbose" /> as <see cref="LogLevel.Trace" /> and <see cref="LogEventLevel.Fatal" /> as <see cref="LogLevel.Critical" />.
///     </para>
///     <para>The sink renders the Avalonia message template into the message and passes the first <see cref="Exception" /> of the property values as the exception of the entry.</para>
/// </remarks>
/// <example>
///     <code lang="csharp">
/// Logger.Sink = new LoggerFactoryLogSink(host.Services.GetRequiredService&lt;ILoggerFactory&gt;());
/// </code>
/// </example>
[PublicAPI]
public sealed partial class LoggerFactoryLogSink(ILoggerFactory loggerFactory) : ILogSink
{
    /// <summary>
    ///     The parent category of every Avalonia log area, the category that a logging filter for all Avalonia entries names.
    /// </summary>
    public const string CategoryName = "Avalonia";

    /// <summary>
    ///     The logger of each Avalonia log area, created on the first entry of the area.
    /// </summary>
    private readonly ConcurrentDictionary<string, ILogger> _loggers = new(StringComparer.Ordinal);

    /// <inheritdoc />
    public bool IsEnabled(LogEventLevel level, string area)
    {
        return GetLogger(area).IsEnabled(ToLogLevel(level));
    }

    /// <inheritdoc />
    public void Log(LogEventLevel level, string area, object? source, string messageTemplate)
    {
        Log(level, area, source, messageTemplate, []);
    }

    /// <inheritdoc />
    public void Log(LogEventLevel level, string area, object? source, string messageTemplate, params object?[] propertyValues)
    {
        var logger = GetLogger(area);
        var logLevel = ToLogLevel(level);

        if (!logger.IsEnabled(logLevel))
        {
            return;
        }

        var exception = propertyValues.OfType<Exception>().FirstOrDefault();

        LogEntry(logger, logLevel, exception, Render(messageTemplate, source, propertyValues));
    }

    private ILogger GetLogger(string area)
    {
        return _loggers.GetOrAdd(area, static (key, factory) => factory.CreateLogger($"{CategoryName}.{key}"), loggerFactory);
    }

    private static LogLevel ToLogLevel(LogEventLevel level)
    {
        return level switch
        {
            LogEventLevel.Verbose => LogLevel.Trace,
            LogEventLevel.Debug => LogLevel.Debug,
            LogEventLevel.Information => LogLevel.Information,
            LogEventLevel.Warning => LogLevel.Warning,
            LogEventLevel.Error => LogLevel.Error,
            _ => LogLevel.Critical
        };
    }

    /// <summary>
    ///     Replaces each placeholder of the template with the property value at its position and appends the type and the name of the source.
    /// </summary>
    /// <remarks>An exception renders as its message, because the entry contains the exception.</remarks>
    private static string Render(string messageTemplate, object? source, object?[] values)
    {
        var builder = new StringBuilder(messageTemplate.Length + 32);
        var valueIndex = 0;

        for (var index = 0; index < messageTemplate.Length; index++)
        {
            var character = messageTemplate[index];
            var isEscaped = index + 1 < messageTemplate.Length && messageTemplate[index + 1] == character;

            if (character is '{' or '}' && isEscaped)
            {
                builder.Append(character);
                index++;
                continue;
            }

            var placeholderEnd = character == '{' ? messageTemplate.IndexOf(value: '}', index) : -1;
            if (placeholderEnd < 0)
            {
                builder.Append(character);
                continue;
            }

            var value = valueIndex < values.Length ? values[valueIndex++] : null;
            builder.Append('\'').Append(value is Exception exception ? exception.Message : value).Append('\'');
            index = placeholderEnd;
        }

        if (source is not null)
        {
            builder.Append(" (").Append(source.GetType().Name);

            if (source is StyledElement { Name: { } name })
            {
                builder.Append(" #").Append(name);
            }

            builder.Append(')');
        }

        return builder.ToString();
    }

    [LoggerMessage("{Message}")]
    private static partial void LogEntry(ILogger logger, LogLevel level, Exception? exception, string message);
}
