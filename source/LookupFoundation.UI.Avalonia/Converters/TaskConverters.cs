using Avalonia.Data.Converters;

namespace LookupFoundation.UI.Avalonia.Converters;

/// <summary>
///     Provides value converters that report the state of a <see cref="Task" />.
/// </summary>
[PublicAPI]
public static class TaskConverters
{
    /// <summary>
    ///     Converts a <see cref="Task" /> to <see langword="true" /> when it has completed.
    /// </summary>
    /// <remarks>A <see langword="null" /> task counts as not completed.</remarks>
    public static readonly IValueConverter IsCompleted = new FuncValueConverter<Task?, bool>(static task => task is { IsCompleted : true });

    /// <summary>
    ///     Converts a <see cref="Task" /> to <see langword="true" /> when it has completed.
    /// </summary>
    /// <remarks>A <see langword="null" /> task counts as completed.</remarks>
    public static readonly IValueConverter IsNullOrCompleted = new FuncValueConverter<Task?, bool>(static task => task is null || task.IsCompleted);
}
