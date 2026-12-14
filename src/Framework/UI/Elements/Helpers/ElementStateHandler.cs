using Allure.Net.Commons;
using Framework.UI.Constants;
using Microsoft.Playwright;

namespace Framework.UI.Elements.Helpers;

public sealed class ElementStateHandler(ILocator locator, string name)
{
    /// <summary>Checks if the element becomes enabled within the timeout.</summary>
    public Task<bool> IsEnabledAsync(int timeout = Timeouts.ExplicitWait) =>
        CheckAsync("enabled?", () => Assertions.Expect(locator).ToBeEnabledAsync(new() { Timeout = timeout }));

    /// <summary>Checks if the element becomes visible within the timeout.</summary>
    public Task<bool> IsDisplayedAsync(int timeout = Timeouts.ExplicitWait) =>
        CheckAsync("displayed?", () => Assertions.Expect(locator).ToBeVisibleAsync(new() { Timeout = timeout }));

    /// <summary>
    /// Non-retrying visibility snapshot.
    /// Unlike <see cref="IsDisplayedAsync"/>, it returns the element's visibility at the instant of the call.
    /// </summary>
    public Task<bool> IsVisibleAsync() =>
        AllureApi.Step($"State check: Is '{name}' visible? (instant)", () => locator.IsVisibleAsync());

    /// <summary>Checks if the element becomes visible and enabled within the timeout.</summary>
    public Task<bool> IsClickableAsync(int timeout = Timeouts.ExplicitWait) =>
        CheckAsync("clickable?", async () =>
        {
            await Assertions.Expect(locator).ToBeVisibleAsync(new() { Timeout = timeout });
            await Assertions.Expect(locator).ToBeEnabledAsync(new() { Timeout = timeout });
        });

    /// <summary>Checks if the element becomes selected within the timeout.</summary>
    public Task<bool> IsSelectedAsync(int timeout = Timeouts.ExplicitWait) =>
        CheckAsync("selected?", () => Assertions.Expect(locator).ToBeCheckedAsync(new() { Timeout = timeout }));

    /// <summary>Checks if the element is present in the DOM.</summary>
    public Task<bool> IsPresentAsync() =>
        AllureApi.Step($"State check: Is '{name}' present?", async () => await locator.CountAsync() > 0);

    private Task<bool> CheckAsync(string state, Func<Task> assertion) =>
        AllureApi.Step($"State check: Is '{name}' {state}", async () =>
        {
            try
            {
                await assertion();
                return true;
            }
            catch (PlaywrightAssertionException)
            {
                // Unmet expectation; any other error propagates
                return false;
            }
        });
}
