using Framework.UI.Fixtures;

[assembly: Parallelizable(ParallelScope.All)]
[assembly: FixtureLifeCycle(LifeCycle.InstancePerTestCase)]

namespace UiTests;

[SetUpFixture]
public sealed class AssemblySetup
{
    [OneTimeTearDown]
    public Task CloseBrowsersAsync() => BrowserPool.CloseAllAsync();
}
