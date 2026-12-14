using Framework.Config;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using NUnit.Framework.Internal;
using NUnit.Framework.Internal.Commands;

namespace Framework.UI.Fixtures;

/// <summary>
/// Retries failed tests on CI. NUnit's own [Retry] only retries assertion failures by default,
/// while most UI failures are Playwright exceptions such as timeouts.
/// </summary>
[AttributeUsage(AttributeTargets.Method)]
public sealed class RetryOnCIAttribute : NUnitAttribute, IRepeatTest
{
    public TestCommand Wrap(TestCommand command) => new RetryCommand(command);

    private sealed class RetryCommand(TestCommand innerCommand) : DelegatingTestCommand(innerCommand)
    {
        public override TestResult Execute(TestExecutionContext context)
        {
            for (var attempt = 0; ; attempt++)
            {
                try
                {
                    context.CurrentResult = innerCommand.Execute(context);
                }
                catch (Exception error)
                {
                    context.CurrentResult ??= context.CurrentTest.MakeTestResult();
                    context.CurrentResult.RecordException(error);
                }

                if (context.CurrentResult.ResultState.Status != TestStatus.Failed || attempt >= RunSettings.Retries)
                {
                    return context.CurrentResult;
                }

                context.CurrentResult = context.CurrentTest.MakeTestResult();
                context.CurrentRepeatCount++;
            }
        }
    }
}
