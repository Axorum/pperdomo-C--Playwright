using System.Text.RegularExpressions;
using Framework.UI.Elements;
using Framework.UI.Pages;
using Microsoft.Playwright;

namespace UiTests.Pages;

public sealed class SecureAreaPage(IPage page) : BasePage(
    new Label(
        page.GetByRole(AriaRole.Heading, new() { Name = "Secure Area", Level = 2 }),
        "secure area page unique element"),
    "Secure Area Page")
{
    private readonly Label _message = new(
        page.GetByRole(AriaRole.Heading, new()
        {
            NameRegex = new Regex("Welcome to the Secure Area", RegexOptions.IgnoreCase),
        }),
        "Success message");

    private readonly Button _logoutButton = new(page.GetByText("Logout", new() { Exact = true }), "Logout link");

    public Task<string> GetMessageTextAsync() => _message.GetTextAsync();

    public Task ClickLogoutButtonAsync() => _logoutButton.ClickAsync();
}
