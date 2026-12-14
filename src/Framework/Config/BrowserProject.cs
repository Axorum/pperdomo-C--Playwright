using Microsoft.Playwright;

namespace Framework.Config;

/// <summary>A browser configuration to run the tests on, selected with the BROWSER variable.</summary>
/// <param name="Name">Value of the BROWSER variable.</param>
/// <param name="BrowserType">Playwright engine: chromium, firefox or webkit.</param>
/// <param name="Device">Playwright device descriptor, or null for a maximized window.</param>
/// <param name="ForceHeaded">Shows the browser window regardless of the HEADLESS variable.</param>
public sealed record BrowserProject(string Name, string BrowserType, string? Device, bool ForceHeaded = false)
{
    private static readonly BrowserProject[] All =
    [
        new("chromium", "chromium", "Desktop Chrome"),
        new("firefox", "firefox", "Desktop Firefox"),
        new("webkit", "webkit", "Desktop Safari"),
        new("local-headed", "chromium", Device: null, ForceHeaded: true),
    ];

    /// <summary>Projects selected for this run: the one named by BROWSER, or every one for "all".</summary>
    public static IEnumerable<BrowserProject> Selected
    {
        get
        {
            var target = RunSettings.TargetBrowser;
            var selected = target == "all" ? All : [.. All.Where(p => p.Name == target)];

            return selected.Length > 0
                ? selected
                : throw new InvalidOperationException(
                    $"Unknown BROWSER \"{target}\". Use: {string.Join(", ", All.Select(p => p.Name))} or all.");
        }
    }

    public BrowserTypeLaunchOptions LaunchOptions => new()
    {
        Headless = !ForceHeaded && RunSettings.Headless,
        Args = Device is null ? ["--start-maximized"] : null,
    };

    public BrowserNewContextOptions CreateContextOptions(IPlaywright playwright)
    {
        var options = Device is null
            ? new BrowserNewContextOptions { ViewportSize = ViewportSize.NoViewport }
            : new BrowserNewContextOptions(playwright.Devices[Device]);

        options.BaseURL = RunSettings.BaseUrl;
        options.AcceptDownloads = true;
        return options;
    }

    // Shown by NUnit in test names
    public override string ToString() => Name;
}
