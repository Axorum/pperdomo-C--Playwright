using Framework.UI.Elements;
using Framework.UI.Pages;
using Microsoft.Playwright;

namespace UiTests.Pages;

public sealed class LoginPage(IPage page) : BasePage(
    new Label(page.GetByRole(AriaRole.Heading, new() { Name = "Login Page" }), "login page unique locator"),
    "Login Page")
{
    private readonly TextBox _usernameInput = new(page.GetByLabel("Username"), "Username input");
    private readonly TextBox _passwordInput = new(page.GetByLabel("Password"), "Password input");
    private readonly Button _loginButton = new(page.GetByRole(AriaRole.Button, new() { Name = "Login" }), "Login button");
    private readonly Label _errorMessage = new(page.Locator("#flash.error"), "Error Code");

    public Task TypeUsernameAsync(string username) => _usernameInput.SetTextAsync(username);

    public Task TypePasswordAsync(string password) => _passwordInput.SetTextAsync(password);

    public Task ClickLoginButtonAsync() => _loginButton.ClickAsync();

    public Task<string> GetErrorMessageAsync() => _errorMessage.GetTextAsync();
}
