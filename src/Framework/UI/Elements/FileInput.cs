using Framework.UI.Constants;
using Microsoft.Playwright;

namespace Framework.UI.Elements;

public class FileInput(ILocator locator, string name) : BaseElement(locator, name)
{
    protected override string Type => ElementType.FileInput;

    /// <summary>Sets a file on the &lt;input type="file"&gt; element.</summary>
    public Task UploadFileAsync(string filePath) =>
        StepAsync($"Upload file: \"{filePath}\"", () => Locator.SetInputFilesAsync(filePath));

    /// <summary>Clears the file input.</summary>
    public Task ClearAsync() =>
        StepAsync("Clear file input", () => Locator.SetInputFilesAsync(Array.Empty<string>()));
}
