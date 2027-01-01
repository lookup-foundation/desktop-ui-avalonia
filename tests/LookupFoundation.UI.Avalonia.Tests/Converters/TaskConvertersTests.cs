using System.Globalization;
using LookupFoundation.UI.Avalonia.Converters;

namespace LookupFoundation.UI.Avalonia.Tests.Converters;

internal sealed class TaskConvertersTests
{
    [Test]
    [Arguments("null", false, true)]
    [Arguments("running", false, false)]
    [Arguments("completed", true, true)]
    public async Task Convert_TaskState_TellsWhetherTheTaskIsDone(string taskState, bool expectedIsCompleted, bool expectedIsNullOrCompleted)
    {
        // Arrange
        var task = taskState switch
        {
            "null" => null,
            "running" => new TaskCompletionSource().Task,
            "completed" => Task.CompletedTask,
            _ => throw new ArgumentOutOfRangeException(nameof(taskState), taskState, message: null)
        };

        // Act
        var isCompleted = TaskConverters.IsCompleted.Convert(task, typeof(bool), parameter: null, CultureInfo.InvariantCulture);
        var isNullOrCompleted = TaskConverters.IsNullOrCompleted.Convert(task, typeof(bool), parameter: null, CultureInfo.InvariantCulture);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(isCompleted).IsEqualTo(expectedIsCompleted);
            await Assert.That(isNullOrCompleted).IsEqualTo(expectedIsNullOrCompleted);
        }
    }
}
