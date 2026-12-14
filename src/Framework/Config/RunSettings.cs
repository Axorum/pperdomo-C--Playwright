using Framework.Utils;

namespace Framework.Config;

/// <summary>Run configuration taken from environment variables (or .env).</summary>
public static class RunSettings
{
    public static bool IsCI => EnvProvider.GetOptional("CI") is not null;

    public static bool Headless => IsCI || EnvProvider.GetOptional("HEADLESS") != "false";

    public static string TargetBrowser => EnvProvider.GetOptional("BROWSER") ?? "chromium";

    public static string BaseUrl => EnvProvider.GetOptional("BASE_URL") ?? "https://the-internet.herokuapp.com";

    /// <summary>Extra attempts for a failed test.</summary>
    public static int Retries => IsCI ? 2 : 0;
}
