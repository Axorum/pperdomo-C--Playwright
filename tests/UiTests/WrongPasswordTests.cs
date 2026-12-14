using Allure.Net.Commons;
using Allure.NUnit.Attributes;
using Framework.Config;
using Framework.UI.Fixtures;
using Framework.Utils;
using UiTests.Pages;

namespace UiTests;

[TestFixtureSource(typeof(BrowserProject), nameof(BrowserProject.Selected))]
public sealed class WrongPasswordTests(BrowserProject project) : BaseTest(project)
{
    private readonly TestData _testData = ConfigReader.GetTestData();
    private LoginPage _loginPage = null!;

    [SetUp]
    public async Task OpenLoginPageAsync()
    {
        await new MainPage(Browser.Page).ClickNavigationLinkAsync("Form Authentication");
        _loginPage = new LoginPage(Browser.Page);
        await _loginPage.WaitForPageToLoadAsync();
    }

    [Test, RetryOnCI]
    [AllureSeverity(SeverityLevel.critical)]
    [AllureFeature("Login")]
    public async Task InvalidLoginForIncorrectPassword()
    {
        Assert.That(await _loginPage.IsPageOpenedAsync(), Is.True);

        await _loginPage.TypeUsernameAsync(EnvProvider.TestUser);
        await _loginPage.TypePasswordAsync("12345678");
        await _loginPage.ClickLoginButtonAsync();
        Assert.That(await _loginPage.GetErrorMessageAsync(), Does.Contain(_testData.IncorrectPassword));
    }

    [Test, RetryOnCI]
    [AllureSeverity(SeverityLevel.critical)]
    [AllureFeature("Login")]
    public async Task InvalidLoginForIncorrectUsername()
    {
        Assert.That(await _loginPage.IsPageOpenedAsync(), Is.True);

        await _loginPage.TypeUsernameAsync("null");
        await _loginPage.TypePasswordAsync(EnvProvider.TestPassword);
        await _loginPage.ClickLoginButtonAsync();
        Assert.That(await _loginPage.GetErrorMessageAsync(), Does.Contain(_testData.IncorrectUsername));
    }
}
