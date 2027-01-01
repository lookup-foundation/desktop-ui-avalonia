using Avalonia.Headless;
using LookupFoundation.UI.Avalonia.Playground.Tests;
using TUnit.Core.Executors;
using TUnit.Core.Interfaces;

[assembly: TestExecutor<HeadlessTestExecutor>]

namespace LookupFoundation.UI.Avalonia.Playground.Tests;

/// <summary>
///     Represents the test executor that runs each test on the UI thread of a headless Avalonia session.
/// </summary>
/// <remarks>
///     The executor applies to every test of the assembly.
///     A test that creates an Avalonia object on a thread of the test runner claims the Avalonia dispatcher for that thread.
///     The session then fails to start.
///     The session runs one test at a time on its UI thread and gives each test a new application.
///     A test class needs no <see cref="NotInParallelAttribute" />.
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
