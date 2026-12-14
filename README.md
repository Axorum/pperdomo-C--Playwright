# a1qa C# Playwright Framework

UI test automation framework built with **Playwright for .NET**, **NUnit** and **Allure**. It is a C# port of the JavaScript framework [pperdomo-JS-Automation](https://github.com/Axorum/pperdomo-JS-Automation) and keeps its architecture: a browser wrapper, element wrappers, fixtures and a strict Page Object Model.

> **New here?** [GUIA.md](GUIA.md) (in Spanish) covers the setup step by step, with Allure exercises.

## Project structure

```text
├── src/Framework/            # Reusable technical core
│   ├── Config/               # testdata.json, RunSettings, BrowserProject
│   ├── UI/
│   │   ├── Browsers/         # Browser wrapper (tabs, alerts, downloads)
│   │   ├── Constants/        # ElementType, Timeouts
│   │   ├── Elements/         # Button, TextBox, Label, Checkbox, Dropdown, FileInput, ElementsList
│   │   ├── Fixtures/         # BaseTest, BaseTestWithAuth, BrowserPool, RetryOnCI
│   │   └── Pages/            # BasePage
│   └── Utils/                # ConfigReader, EnvProvider, FileUtils, FrameUtils
├── tests/UiTests/            # Page Objects and tests of the application
├── .env.example              # Template for the required environment variables
└── ci.runsettings            # CI settings: one worker, JUnit report
```

## Setup

1. Install the [.NET 10 SDK](https://dotnet.microsoft.com/download).
2. Build and install the browsers:

   ```powershell
   dotnet build
   powershell -ExecutionPolicy Bypass -File tests/UiTests/bin/Debug/net10.0/playwright.ps1 install
   ```

3. Copy `.env.example` to `.env` and fill in the credentials. Git ignores `.env`. Variables already set in the shell or CI take precedence. A missing variable stops the test with an explicit error.

## Running tests

```powershell
dotnet test
```

| Variable | Values | Default |
| --- | --- | --- |
| `BROWSER` | `chromium`, `firefox`, `webkit`, `local-headed` (maximized window), `all` | `chromium` |
| `HEADLESS` | `false` shows the browser (ignored on CI) | `true` |
| `BASE_URL` | Site under test | `https://the-internet.herokuapp.com` |
| `CI` | Any value: headless, and up to 2 retries per failed test | |

```powershell
$env:BROWSER = 'firefox'; dotnet test
dotnet test --filter "FullyQualifiedName~CheckboxTests"
```

On CI, set `CI` and run `dotnet test --settings ci.runsettings`. The JUnit report is `tests/UiTests/results.xml`.

### Reports

* **Allure:** results are written to `allure-results/`. With Node.js 22.18 or later, open them with `npx allure@3 open allure-results`.
* **Failed tests:** the trace, screenshots and downloads stay in `test-results/`. Drop `trace.zip` on [trace.playwright.dev](https://trace.playwright.dev), which opens it locally in the browser.

> Reporting steps and traces include the text typed into every field, passwords too. Use test accounts only, and do not publish reports that contain real credentials.

## Page Object rules

1. Locators live only in Page classes, never in tests.
2. Every page inherits from `BasePage`.
3. Every page passes a unique element to the `BasePage` constructor.
4. Locators are wrapped in element classes and kept private.
5. Page methods represent user actions (`TypeUsernameAsync`, `ClickLoginButtonAsync`).
6. Page methods never return a page; the test controls the flow.
7. Pages contain no assertions.
8. To verify text, the page returns the string from `GetTextAsync()`, which waits for the element to be visible.

## Developer guide

### Page Object

```csharp
public sealed class LoginPage(IPage page) : BasePage(
    new Label(page.GetByRole(AriaRole.Heading, new() { Name = "Login Page" }), "Unique header"),
    "Login Page")
{
    private readonly TextBox _usernameInput = new(page.GetByLabel("Username"), "Username input");
    private readonly Label _errorMessage = new(page.Locator(".error"), "Error message");

    public Task TypeUsernameAsync(string username) => _usernameInput.SetTextAsync(username);

    public Task<string> GetErrorMessageAsync() => _errorMessage.GetTextAsync();
}
```

### Test

`BaseTest` gives each test a clean browser context, already on the base URL. Inherit from `BaseTestWithAuth` to send Basic Authentication credentials.

```csharp
[TestFixtureSource(typeof(BrowserProject), nameof(BrowserProject.Selected))]
public sealed class LoginTests(BrowserProject project) : BaseTest(project)
{
    [Test, RetryOnCI]
    public async Task LoginPageIsOpened()
    {
        var loginPage = new LoginPage(Browser.Page);

        // IsPageOpenedAsync() is an instant snapshot, so wait for the page first
        await loginPage.WaitForPageToLoadAsync();
        Assert.That(await loginPage.IsPageOpenedAsync(), Is.True);
    }
}
```

### Lists, frames and downloads

```csharp
var checkboxes = new ElementsList<Checkbox>(
    page.GetByRole(AriaRole.Checkbox), "Checkboxes", (locator, name) => new Checkbox(locator, name));

var submit = new Button(
    new FrameUtils(page).LocatorInFrames(["#payment-iframe"], "button#submit"), "Submit payment");

var filePath = await Browser.DownloadAndSaveAsync(() => invoicePage.ClickDownloadPdfAsync(), "invoice.pdf");
```
