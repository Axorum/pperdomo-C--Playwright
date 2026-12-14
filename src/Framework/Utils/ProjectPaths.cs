namespace Framework.Utils;

public static class ProjectPaths
{
    private static readonly Lazy<string> RootPath = new(FindRoot);

    /// <summary>
    /// Repository root. Tests run from bin/, so paths cannot be resolved against the working directory.
    /// </summary>
    public static string Root => RootPath.Value;

    private static string FindRoot()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            if (dir.EnumerateFiles("*.slnx").Any())
            {
                return dir.FullName;
            }
        }

        return Directory.GetCurrentDirectory();
    }
}
