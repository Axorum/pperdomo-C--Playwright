using Allure.Net.Commons;

namespace Framework.Utils;

public static class FileUtils
{
    /// <summary>
    /// Checks if a file exists, encapsulated within a reporting step.
    /// Do not assert on this directly; poll it for stable checks:
    /// <code>Assert.That(() => FileUtils.IsFileExists(path), Is.True.After(5000, 100));</code>
    /// </summary>
    public static bool IsFileExists(string filePath) =>
        AllureApi.Step($"File Utils — Check if file exists: \"{filePath}\"", () => File.Exists(filePath));

    /// <summary>Creates a directory if it does not exist, encapsulated within a reporting step.</summary>
    public static void EnsureDirectoryExists(string dirPath) =>
        AllureApi.Step($"File Utils — Ensure directory exists: \"{dirPath}\"", () =>
        {
            Directory.CreateDirectory(dirPath);
        });
}
