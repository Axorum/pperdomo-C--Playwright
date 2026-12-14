using Framework.UI.Constants;
using Microsoft.Playwright;

namespace Framework.UI.Elements;

public class Dropdown(ILocator locator, string name) : BaseElement(locator, name)
{
    protected override string Type => ElementType.Dropdown;

    /// <summary>Selects an option of the &lt;select&gt; element by value or label.</summary>
    public Task SelectOptionAsync(string option) =>
        StepAsync($"Select option: \"{option}\"", async () =>
        {
            await Locator.SelectOptionAsync(option);
        });
}
