using Microsoft.Playwright;

namespace Framework.Utils;

public sealed class FrameUtils(IPage page)
{
    /// <summary>Resolves a locator inside nested frames.</summary>
    /// <param name="frameSelectors">Frame selectors ordered outer → inner.</param>
    /// <param name="targetSelector">Target element inside the deepest frame.</param>
    public ILocator LocatorInFrames(IEnumerable<string> frameSelectors, string targetSelector)
    {
        IFrameLocator? frame = null;

        foreach (var selector in frameSelectors)
        {
            frame = frame is null ? page.FrameLocator(selector) : frame.FrameLocator(selector);
        }

        return frame is null ? page.Locator(targetSelector) : frame.Locator(targetSelector);
    }
}
