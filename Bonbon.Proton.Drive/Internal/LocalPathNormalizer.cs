namespace Bonbon.Proton.Drive.Internal;

internal static class LocalPathNormalizer
{
    public static string Normalize(string path, string? workingDirectory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        var expanded = ExpandHome(path);
        var baseDirectory = ResolveBaseDirectory(workingDirectory);

        return Path.GetFullPath(expanded, baseDirectory);
    }

    private static string ResolveBaseDirectory(string? workingDirectory)
    {
        return Path.GetFullPath(string.IsNullOrWhiteSpace(workingDirectory) ? Environment.CurrentDirectory : workingDirectory);
    }

    private static string ExpandHome(string path)
    {
        if (path.Length == 0 || path[0] != '~')
        {
            return path;
        }

        var homeDirectory = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

        if (string.IsNullOrEmpty(homeDirectory))
        {
            return path;
        }

        if (path.Length == 1)
        {
            return homeDirectory;
        }

        return path[1] is '/' or '\\' ? Path.Combine(homeDirectory, path[2..]) : path;
    }
}
