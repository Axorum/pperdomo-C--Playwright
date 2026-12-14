using System.Text.Json;

namespace Framework.Utils;

/// <summary>Non-sensitive test data stored in Config/testdata.json.</summary>
public sealed record TestData
{
    public required string LoginSuccessMessage { get; init; }
    public required string SuccessfulBasicAuthMessage { get; init; }
    public required string FileForUpload { get; init; }
    public required string DownloadFileName { get; init; }
    public required string IncorrectPassword { get; init; }
    public required string IncorrectUsername { get; init; }
}

public static class ConfigReader
{
    private static readonly JsonSerializerOptions Options = new() { PropertyNameCaseInsensitive = true };

    private static readonly Lazy<TestData> TestDataCache = new(() =>
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Config", "testdata.json");
        return JsonSerializer.Deserialize<TestData>(File.ReadAllText(path), Options)
            ?? throw new InvalidOperationException($"Test data file is empty: {path}");
    });

    /// <summary>Lazily loads and caches test data to prevent redundant file I/O.</summary>
    public static TestData GetTestData() => TestDataCache.Value;
}
