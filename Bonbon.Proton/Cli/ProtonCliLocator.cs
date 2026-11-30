using JetBrains.Annotations;

namespace Bonbon.Proton.Cli;

/// <summary>
/// Locates Proton command line interface executables on Windows, macOS and Linux.
/// </summary>
[PublicAPI]
public static class ProtonCliLocator
{
    /// <summary>
    /// Locates the executable described by the specified request.
    /// </summary>
    /// <param name="request">The discovery request that describes where the executable is searched for.</param>
    /// <returns>The located executable.</returns>
    /// <exception cref="ProtonCliNotFoundException">
    /// The configured executable or all searched candidates could not be found.
    /// </exception>
    public static ProtonCliLocation Locate(ProtonCliDiscoveryRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.ExecutableName);

        if (!string.IsNullOrWhiteSpace(request.ExplicitPath))
        {
            return RequireConfiguredPath(request.ExecutableName, request.ExplicitPath, ProtonCliLocationSource.ExplicitPath);
        }

        if (!string.IsNullOrWhiteSpace(request.EnvironmentPathVariable))
        {
            return RequireConfiguredPath(request.ExecutableName, request.EnvironmentPathVariable, ProtonCliLocationSource.EnvironmentVariable);
        }

        var attemptedPaths = new List<string>();

        foreach (var (directory, source) in EnumerateDirectories(request))
        {
            foreach (var fileName in EnumerateFileNames(request.ExecutableName))
            {
                var candidate = Path.GetFullPath(Path.Combine(directory, fileName));

                if (IsExecutable(candidate))
                {
                    return new ProtonCliLocation(candidate, source);
                }

                attemptedPaths.Add(candidate);
            }
        }

        throw new ProtonCliNotFoundException(request.ExecutableName, attemptedPaths);
    }

    private static IEnumerable<string> EnumerateFileNames(string executableName)
    {
        if (!OperatingSystem.IsWindows())
        {
            yield return executableName;
            yield break;
        }

        if (executableName.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
        {
            yield return executableName;
            yield break;
        }

        yield return executableName + ".exe";
        yield return executableName;
    }

    private static IEnumerable<(string Directory, ProtonCliLocationSource Source)> EnumerateDirectories(ProtonCliDiscoveryRequest request)
    {
        var visited = new HashSet<string>(OperatingSystem.IsLinux() ? StringComparer.Ordinal : StringComparer.OrdinalIgnoreCase);

        foreach (var directory in request.SearchDirectories)
        {
            if (TryNormalizeDirectory(directory) is { } normalized && visited.Add(normalized))
            {
                yield return (normalized, ProtonCliLocationSource.SearchDirectory);
            }
        }

        foreach (var directory in request.PathDirectories)
        {
            if (TryNormalizeDirectory(directory) is { } normalized && visited.Add(normalized))
            {
                yield return (normalized, ProtonCliLocationSource.PathEnvironmentVariable);
            }
        }

        if (request.IncludeApplicationDirectory && TryNormalizeDirectory(AppContext.BaseDirectory) is { } applicationDirectory && visited.Add(applicationDirectory))
        {
            yield return (applicationDirectory, ProtonCliLocationSource.ApplicationDirectory);
        }
    }

    private static string? TryNormalizeDirectory(string? directory)
    {
        if (string.IsNullOrWhiteSpace(directory))
        {
            return null;
        }

        try
        {
            return Path.GetFullPath(ExpandPath(directory));
        }
        catch (Exception exception) when (exception is ArgumentException or NotSupportedException or PathTooLongException)
        {
            return null;
        }
    }

    private static ProtonCliLocation RequireConfiguredPath(string executableName, string configuredPath, ProtonCliLocationSource source)
    {
        string fullPath;

        try
        {
            fullPath = Path.GetFullPath(ExpandPath(configuredPath));
        }
        catch (Exception exception) when (exception is ArgumentException or NotSupportedException or PathTooLongException)
        {
            throw new ProtonCliNotFoundException(executableName, [configuredPath]);
        }

        if (!IsExecutable(fullPath))
        {
            throw new ProtonCliNotFoundException(executableName, [fullPath]);
        }

        return new ProtonCliLocation(fullPath, source);
    }

    private static string ExpandPath(string path)
    {
        var expanded = Environment.ExpandEnvironmentVariables(path);

        if (expanded.Length == 0 || expanded[0] != '~')
        {
            return expanded;
        }

        var homeDirectory = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

        if (string.IsNullOrEmpty(homeDirectory))
        {
            return expanded;
        }

        if (expanded.Length == 1)
        {
            return homeDirectory;
        }

        if (expanded[1] is '/' or '\\')
        {
            return Path.Combine(homeDirectory, expanded[2..]);
        }

        return expanded;
    }

    private static bool IsExecutable(string path)
    {
        if (!File.Exists(path))
        {
            return false;
        }

        if (OperatingSystem.IsWindows())
        {
            return true;
        }

        const UnixFileMode executeModes = UnixFileMode.UserExecute | UnixFileMode.GroupExecute | UnixFileMode.OtherExecute;

        return (File.GetUnixFileMode(path) & executeModes) != 0;
    }
}
