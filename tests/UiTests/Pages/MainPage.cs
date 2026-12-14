using System.Text.RegularExpressions;
using Framework.UI.Elements;
using Framework.UI.Pages;
using Microsoft.Playwright;

namespace UiTests.Pages;

public sealed class MainPage(IPage page) : BasePage(
    new Label(
        page.GetByRole(AriaRole.Heading, new()
        {
            NameRegex = new Regex("Welcome to the-internet", RegexOptions.IgnoreCase),
            Level = 1,
        }),
        "Main Page Header"),
    "Main Page")
{
    public Task ClickNavigationLinkAsync(string navigationText) => NavigationLink(navigationText).ClickAsync();

    private Label NavigationLink(string text) =>
        new(page.GetByRole(AriaRole.Link, new() { Name = text }), $"Navigation link: {text}");
}
