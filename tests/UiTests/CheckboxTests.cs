using Allure.Net.Commons;
using Allure.NUnit.Attributes;
using Framework.Config;
using Framework.UI.Fixtures;
using UiTests.Pages;

namespace UiTests;

[TestFixtureSource(typeof(BrowserProject), nameof(BrowserProject.Selected))]
public sealed class CheckboxTests(BrowserProject project) : BaseTest(project)
{
    private CheckPage _checkPage = null!;

    [SetUp]
    public async Task OpenCheckPageAsync()
    {
        await new MainPage(Browser.Page).ClickNavigationLinkAsync("Checkboxes");
        _checkPage = new CheckPage(Browser.Page);
        await _checkPage.WaitForPageToLoadAsync();
    }

    [Test, RetryOnCI]
    [AllureSeverity(SeverityLevel.normal)]
    [AllureFeature("Checkbox Page")]
    public async Task CheckboxCanBeSetToTrue()
    {
        await AllureApi.Step("Check that the first checkbox can be enabled", async () =>
        {
            await _checkPage.EnableCheckboxAsync(0);
            Assert.That(await _checkPage.IsCheckboxEnabledAsync(0), Is.True);
        });

        await AllureApi.Step("Check that the second checkbox can be enabled", async () =>
        {
            await _checkPage.EnableCheckboxAsync(1);
            Assert.That(await _checkPage.IsCheckboxEnabledAsync(1), Is.True);
        });
    }

    [Test, RetryOnCI]
    [AllureSeverity(SeverityLevel.normal)]
    [AllureFeature("Checkbox Page")]
    public async Task CheckboxCanBeSetToFalse()
    {
        await _checkPage.DisableCheckboxAsync(0);
        Assert.That(await _checkPage.IsCheckboxEnabledAsync(0), Is.False);

        await _checkPage.DisableCheckboxAsync(1);
        Assert.That(await _checkPage.IsCheckboxEnabledAsync(1), Is.False);
    }
}
