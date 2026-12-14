using Allure.Net.Commons;
using Framework.UI.Constants;
using Framework.UI.Elements.Helpers;
using Microsoft.Playwright;

namespace Framework.UI.Elements;

public abstract class BaseElement(ILocator locator, string name)
{
    protected ILocator Locator { get; } = locator;

    protected string Name { get; } = name;

    /// <summary>Element type shown in reporting steps.</summary>
    protected virtual string Type => "Element";

    public ElementStateHandler State => new(Locator, Name);

    /// <summary>Clicks the element.</summary>
    public Task ClickAsync() => StepAsync("Click", () => Locator.ClickAsync());

    /// <summary>Waits for the element to be visible and returns its inner text.</summary>
    public Task<string> GetTextAsync() => StepAsync("Get text", async () =>
    {
        await WaitForDisplayedAsync();
        return await Locator.InnerTextAsync();
    });

    /// <summary>Moves the mouse cursor over the element.</summary>
    public Task MoveToAsync() => StepAsync("Hover", () => Locator.HoverAsync());

    /// <summary>Waits for the element to become visible.</summary>
    public Task WaitForDisplayedAsync(int timeout = Timeouts.ExplicitWait) =>
        StepAsync("Wait for element to be displayed", () =>
            Locator.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = timeout }));

    /// <summary>Runs an action as a reporting step prefixed with the element type and name.</summary>
    protected Task StepAsync(string description, Func<Task> action) =>
        AllureApi.Step($"{Type} '{Name}' — {description}", action);

    /// <inheritdoc cref="StepAsync(string, Func{Task})"/>
    protected Task<T> StepAsync<T>(string description, Func<Task<T>> action) =>
        AllureApi.Step($"{Type} '{Name}' — {description}", action);
}
