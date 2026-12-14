using Framework.UI.Constants;
using Microsoft.Playwright;

namespace Framework.UI.Elements;

public class Button(ILocator locator, string name) : BaseElement(locator, name)
{
    protected override string Type => ElementType.Button;
}
