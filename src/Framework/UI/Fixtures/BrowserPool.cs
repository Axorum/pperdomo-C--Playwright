using System.Collections.Concurrent;
using Framework.Config;
using Microsoft.Playwright;

namespace Framework.UI.Fixtures;

/// <summary>
/// Reuses browser processes between tests, as Playwright Test workers do in JavaScript.
/// Each instance is used by one test at a time, because a Playwright instance is not thread-safe.
/// </summary>
public static class BrowserPool
{
    internal sealed record Instance(BrowserProject Project, IPlaywright Playwright, IBrowser Browser);

    private static readonly ConcurrentDictionary<string, ConcurrentBag<Instance>> Idle = new();

    internal static async Task<Instance> RentAsync(BrowserProject project)
    {
        while (IdleFor(project).TryTake(out var idle))
        {
            if (idle.Browser.IsConnected)
            {
                return idle;
            }

            idle.Playwright.Dispose();
        }

        var playwright = await Playwright.CreateAsync();
        try
        {
            var browser = await playwright[project.BrowserType].LaunchAsync(project.LaunchOptions);
            return new Instance(project, playwright, browser);
        }
        catch
        {
            playwright.Dispose();
            throw;
        }
    }

    internal static void Return(Instance instance) => IdleFor(instance.Project).Add(instance);

    /// <summary>Closes every browser. Call it once, after all tests have finished.</summary>
    public static async Task CloseAllAsync()
    {
        foreach (var instance in Idle.Values.SelectMany(bag => bag))
        {
            await instance.Browser.CloseAsync();
            instance.Playwright.Dispose();
        }

        Idle.Clear();
    }

    private static ConcurrentBag<Instance> IdleFor(BrowserProject project) => Idle.GetOrAdd(project.Name, _ => []);
}
