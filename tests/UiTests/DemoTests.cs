using Framework.Config;
using Framework.UI.Fixtures;
using Framework.Utils;
using UiTests.Pages;

namespace UiTests;

[TestFixtureSource(typeof(BrowserProject), nameof(BrowserProject.Selected))]
public sealed class DemoTests(BrowserProject project) : BaseTest(project)
{
    [Test, RetryOnCI]
    public async Task SuccessfulLogin()
    {
        var testData = ConfigReader.GetTestData();
        var mainPage = new MainPage(Browser.Page);
        await mainPage.ClickNavigationLinkAsync("Form Authentication");

        var loginPage = new LoginPage(Browser.Page);
        await loginPage.WaitForPageToLoadAsync();
        Assert.That(await loginPage.IsPageOpenedAsync(), Is.True);
        await loginPage.TypeUsernameAsync(EnvProvider.TestUser);
        await loginPage.TypePasswordAsync(EnvProvider.TestPassword);
        await loginPage.ClickLoginButtonAsync();

        var secureAreaPage = new SecureAreaPage(Browser.Page);
        await secureAreaPage.WaitForPageToLoadAsync();
        Assert.That(await secureAreaPage.IsPageOpenedAsync(), Is.True);
        Assert.That(await secureAreaPage.GetMessageTextAsync(), Is.EqualTo(testData.LoginSuccessMessage));

        await secureAreaPage.ClickLogoutButtonAsync();
        await loginPage.WaitForPageToLoadAsync();
        Assert.That(await loginPage.IsPageOpenedAsync(), Is.True);
    }
}
