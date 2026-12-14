using Framework.UI.Constants;
using Microsoft.Playwright;

namespace Framework.UI.Elements;

public class Checkbox(ILocator locator, string name) : BaseElement(locator, name)
{
    protected override string Type => ElementType.Checkbox;

    /// <summary>Ensures that the checkbox is checked.</summary>
    public Task CheckAsync() => StepAsync("Check", () => Locator.CheckAsync());

    /// <summary>Ensures that the checkbox is unchecked.</summary>
    public Task UncheckAsync() => StepAsync("Uncheck", () => Locator.UncheckAsync());
}
