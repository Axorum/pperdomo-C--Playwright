using Allure.Net.Commons;
using Framework.UI.Constants;
using Framework.UI.Elements;

namespace Framework.UI.Pages;

/// <param name="uniqueElement">A unique element that identifies the page.</param>
/// <param name="name">Name of the page for reporting.</param>
public abstract class BasePage(BaseElement uniqueElement, string name)
{
    public string Name { get; } = name;

    /// <summary>Waits for the page to load by waiting for its unique element to be displayed.</summary>
    public Task WaitForPageToLoadAsync(int timeout = Timeouts.WaitPageLoad) =>
        AllureApi.Step($"Page '{Name}' — Wait to load", () => uniqueElement.WaitForDisplayedAsync(timeout));

    /// <summary>Checks if the page is opened using a fast, non-waiting visibility check.</summary>
    public Task<bool> IsPageOpenedAsync() =>
        AllureApi.Step($"Page '{Name}' — Check if opened", () => uniqueElement.State.IsVisibleAsync());
}
