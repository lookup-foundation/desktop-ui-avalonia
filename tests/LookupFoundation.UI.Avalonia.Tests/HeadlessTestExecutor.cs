using Avalonia.Headless;
using TUnit.Core.Interfaces;

namespace LookupFoundation.UI.Avalonia.Tests;

/// <summary>
///     Represents the test executor that runs each test on the UI thread of a headless Avalonia session.
/// </summary>
/// <remarks>
///     The session runs one test at a time on its UI thread and gives each test a new application.
///     A test class of the executor needs no <see cref="NotInParallelAttribute" />.
/// </remarks>
internal sealed class HeadlessTestExecutor : ITestExecutor
{
    private static readonly HeadlessUnitTestSession Session = HeadlessUnitTestSession.StartNew(typeof(HeadlessApplication));

    public async ValueTask ExecuteTest(TestContext context, Func<ValueTask> action)
    {
        await Session.Dispatch(async () =>
        {
            await action();

            return true;
        }, context.Execution.CancellationToken);
    }
}
