using Framework.UI.Elements;
using Framework.UI.Elements.Helpers;
using Framework.UI.Pages;
using Microsoft.Playwright;

namespace UiTests.Pages;

public sealed class CheckPage(IPage page) : BasePage(
    new Label(page.GetByRole(AriaRole.Heading, new() { Name = "Checkboxes", Level = 3 }), "Sub Page Header"),
    "Checkbox Page")
{
    private readonly ElementsList<Checkbox> _checkboxes = new(
        page.Locator("#checkboxes").GetByRole(AriaRole.Checkbox),
        "Checkboxes",
        (locator, name) => new Checkbox(locator, name));

    public Task<bool> IsCheckboxEnabledAsync(int position) => _checkboxes.GetByIndex(position).State.IsSelectedAsync();

    public Task EnableCheckboxAsync(int position) => _checkboxes.GetByIndex(position).CheckAsync();

    public Task DisableCheckboxAsync(int position) => _checkboxes.GetByIndex(position).UncheckAsync();
}
