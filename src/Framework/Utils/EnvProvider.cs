using DotNetEnv;

namespace Framework.Utils;

public static class EnvProvider
{
    // NoClobber: variables already set in the shell or CI take precedence over .env.
    static EnvProvider()
    {
        var envFile = Path.Combine(ProjectPaths.Root, ".env");
        if (File.Exists(envFile))
        {
            Env.NoClobber().Load(envFile);
        }
    }

    /// <summary>Standard login credentials.</summary>
    public static string TestUser => RequireEnv("TEST_USER");
    public static string TestPassword => RequireEnv("TEST_PASSWORD");

    /// <summary>Credentials for Basic Authentication popups.</summary>
    public static string BasicAuthUser => RequireEnv("BASIC_AUTH_USER");
    public static string BasicAuthPassword => RequireEnv("BASIC_AUTH_PASSWORD");

    /// <summary>Returns an optional variable, or null when it is missing or empty.</summary>
    public static string? GetOptional(string name)
    {
        var value = Environment.GetEnvironmentVariable(name);
        return string.IsNullOrEmpty(value) ? null : value;
    }

    /// <summary>Throws an explicit error if the variable is missing to prevent silent failures.</summary>
    private static string RequireEnv(string name) =>
        GetOptional(name) ?? throw new InvalidOperationException(
            $"CRITICAL: Environment variable \"{name}\" is missing! Please check your .env file.");
}
