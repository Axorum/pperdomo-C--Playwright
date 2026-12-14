using Framework.UI.Constants;
using Microsoft.Playwright;

namespace Framework.UI.Elements;

public class TextBox(ILocator locator, string name) : BaseElement(locator, name)
{
    protected override string Type => ElementType.TextBox;

    /// <summary>
    /// Types text character by character, simulating real keyboard input.
    /// Useful for inputs with real-time validation, autocomplete, debounced search, or character masks.
    /// </summary>
    public Task TypeTextAsync(string text) =>
        StepAsync($"Type text: \"{text}\"", () => Locator.PressSequentiallyAsync(text));

    /// <summary>
    /// Sets the value programmatically (equivalent to pasting).
    /// Faster than <see cref="TypeTextAsync"/>, but does not trigger per-character keyboard events.
    /// </summary>
    public Task SetTextAsync(string text) =>
        StepAsync($"Set text: \"{text}\"", () => Locator.FillAsync(text));

    /// <summary>Gets the value of the input element.</summary>
    public Task<string> GetValueAsync() => StepAsync("Get value", () => Locator.InputValueAsync());
}
