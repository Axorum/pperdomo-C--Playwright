using Allure.Net.Commons;
using Allure.NUnit;
using Framework.Config;
using Framework.UI.Browsers;
using Framework.Utils;
using Microsoft.Playwright;
using NUnit.Framework;
using NUnit.Framework.Interfaces;

namespace Framework.UI.Fixtures;

/// <summary>
/// Gives every test an isolated browser context, already on the base URL.
/// Keeps the trace, a screenshot and the downloads of failed tests in test-results/.
/// </summary>
[AllureNUnit]
public abstract class BaseTest(BrowserProject project)
{
    private BrowserPool.Instance? _instance;
    private IBrowserContext? _context;
    private string _outputDir = string.Empty;

    protected Browser Browser { get; private set; } = null!;

    /// <summary>Override to send Basic Authentication credentials.</summary>
    protected virtual HttpCredentials? HttpCredentials => null;

    private string DownloadDir => Path.Combine(_outputDir, "downloads");

    [SetUp]
    public async Task SetUpBrowserAsync()
    {
        // Keeps the results of each browser apart in Allure when running on several
        AllureApi.AddTestParameter("Project", project.Name);

        _outputDir = CreateOutputDir();
        Directory.CreateDirectory(DownloadDir);

        _instance = await BrowserPool.RentAsync(project);

        var options = project.CreateContextOptions(_instance.Playwright);
        options.HttpCredentials = HttpCredentials;
        _context = await _instance.Browser.NewContextAsync(options);
        await _context.Tracing.StartAsync(new() { Screenshots = true, Snapshots = true, Sources = true });

        Browser = new Browser(await _context.NewPageAsync(), DownloadDir);
        await Browser.OpenUrlAsync(RunSettings.BaseUrl);
    }

    [TearDown]
    public async Task TearDownBrowserAsync()
    {
        var passed = TestContext.CurrentContext.Result.Outcome.Status == TestStatus.Passed;

        try
        {
            if (_context is not null)
            {
                if (passed)
                {
                    await _context.Tracing.StopAsync();
                }
                else
                {
                    await SaveFailureArtifactsAsync(_context);
                }

                await _context.CloseAsync();
            }
        }
        finally
        {
            _context = null;

            if (_instance is not null)
            {
                BrowserPool.Return(_instance);
                _instance = null;
            }

            if (passed)
            {
                DeleteOutputDir();
            }
        }
    }

    private async Task SaveFailureArtifactsAsync(IBrowserContext context)
    {
        for (var i = 0; i < context.Pages.Count; i++)
        {
            var screenshot = Path.Combine(_outputDir, $"test-failed-{i + 1}.png");
            try
            {
                await context.Pages[i].ScreenshotAsync(new() { Path = screenshot });
                Attach("Screenshot", "image/png", screenshot);
            }
            catch (PlaywrightException error)
            {
                // A crashed page must not prevent the trace from being saved
                TestContext.Out.WriteLine($"Screenshot failed: {error.Message}");
            }
        }

        var trace = Path.Combine(_outputDir, "trace.zip");
        await context.Tracing.StopAsync(new() { Path = trace });
        Attach("Trace", "application/zip", trace);
    }

    private static void Attach(string name, string mimeType, string path)
    {
        TestContext.AddTestAttachment(path);
        AllureApi.AddAttachment(name, mimeType, path);
    }

    private string CreateOutputDir()
    {
        var test = TestContext.CurrentContext.Test;
        var name = $"{GetType().Name}-{test.MethodName}-{project.Name}-{Guid.NewGuid().ToString("N")[..8]}";
        return Path.Combine(ProjectPaths.Root, "test-results", name);
    }

    private void DeleteOutputDir()
    {
        try
        {
            Directory.Delete(_outputDir, recursive: true);
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            // Best effort: leftovers must not fail a passed test
        }
    }
}

/// <summary>A <see cref="BaseTest"/> whose context is pre-configured with Basic Authentication.</summary>
public abstract class BaseTestWithAuth(BrowserProject project) : BaseTest(project)
{
    protected override HttpCredentials HttpCredentials => new()
    {
        Username = EnvProvider.BasicAuthUser,
        Password = EnvProvider.BasicAuthPassword,
    };
}
