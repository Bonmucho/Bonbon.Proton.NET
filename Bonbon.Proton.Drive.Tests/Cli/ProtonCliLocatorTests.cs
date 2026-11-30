using Bonbon.Proton.Cli;

namespace Bonbon.Proton.Drive.Tests.Cli;

public sealed class ProtonCliLocatorTests : IDisposable
{
    private const string ExecutableName = "proton-drive-test";

    private static string FileName => OperatingSystem.IsWindows() ? ExecutableName + ".exe" : ExecutableName;

    private readonly string _rootDirectory = Path.Combine(Path.GetTempPath(), "bonbon-proton-tests", Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        try
        {
            if (Directory.Exists(_rootDirectory))
            {
                Directory.Delete(_rootDirectory, recursive: true);
            }
        }
        catch (IOException)
        {
            // Test cleanup must not fail the test run.
        }
        catch (UnauthorizedAccessException)
        {
            // Test cleanup must not fail the test run.
        }
    }

    [Fact]
    public void Locate_FindsExecutableInSearchDirectory()
    {
        var executable = CreateExecutable("search", FileName);

        var location = ProtonCliLocator.Locate(new ProtonCliDiscoveryRequest
        {
            ExecutableName = ExecutableName,
            SearchDirectories = [Path.Combine(_rootDirectory, "search")],
            PathDirectories = [],
            IncludeApplicationDirectory = false,
        });

        Assert.Equal(executable, location.FilePath);
        Assert.Equal(ProtonCliLocationSource.SearchDirectory, location.Source);
    }

    [Fact]
    public void Locate_FindsExecutableInPathDirectories()
    {
        var executable = CreateExecutable("path", FileName);

        var location = ProtonCliLocator.Locate(new ProtonCliDiscoveryRequest
        {
            ExecutableName = ExecutableName,
            PathDirectories = [Path.Combine(_rootDirectory, "path")],
            IncludeApplicationDirectory = false,
        });

        Assert.Equal(executable, location.FilePath);
        Assert.Equal(ProtonCliLocationSource.PathEnvironmentVariable, location.Source);
    }

    [Fact]
    public void Locate_PrefersSearchDirectoryOverPathDirectory()
    {
        var expected = CreateExecutable("search", FileName);
        CreateExecutable("path", FileName);

        var location = ProtonCliLocator.Locate(new ProtonCliDiscoveryRequest
        {
            ExecutableName = ExecutableName,
            SearchDirectories = [Path.Combine(_rootDirectory, "search")],
            PathDirectories = [Path.Combine(_rootDirectory, "path")],
            IncludeApplicationDirectory = false,
        });

        Assert.Equal(expected, location.FilePath);
    }

    [Fact]
    public void Locate_PrefersEnvironmentPathVariableOverSearchDirectories()
    {
        var expected = CreateExecutable("configured", FileName);
        CreateExecutable("search", FileName);

        var location = ProtonCliLocator.Locate(new ProtonCliDiscoveryRequest
        {
            ExecutableName = ExecutableName,
            EnvironmentPathVariable = Path.Combine(_rootDirectory, "configured", FileName),
            SearchDirectories = [Path.Combine(_rootDirectory, "search")],
            PathDirectories = [],
            IncludeApplicationDirectory = false,
        });

        Assert.Equal(expected, location.FilePath);
        Assert.Equal(ProtonCliLocationSource.EnvironmentVariable, location.Source);
    }

    [Fact]
    public void Locate_WithMissingExplicitPath_Throws()
    {
        var missingPath = Path.Combine(_rootDirectory, "missing", FileName);

        var exception = Assert.Throws<ProtonCliNotFoundException>(() => ProtonCliLocator.Locate(new ProtonCliDiscoveryRequest
        {
            ExecutableName = ExecutableName,
            ExplicitPath = missingPath,
            IncludeApplicationDirectory = false,
        }));

        Assert.Contains(missingPath, exception.AttemptedPaths);
        Assert.Equal(ExecutableName, exception.ExecutableName);
    }

    [Fact]
    public void Locate_WithMissingEnvironmentPathVariable_Throws()
    {
        var missingPath = Path.Combine(_rootDirectory, "missing", FileName);

        Assert.Throws<ProtonCliNotFoundException>(() => ProtonCliLocator.Locate(new ProtonCliDiscoveryRequest
        {
            ExecutableName = ExecutableName,
            EnvironmentPathVariable = missingPath,
            EnvironmentVariableName = "BONBON_TEST_PATH",
            IncludeApplicationDirectory = false,
        }));
    }

    [Fact]
    public void Locate_WithoutAnyCandidate_ThrowsWithoutAttemptedPaths()
    {
        var exception = Assert.Throws<ProtonCliNotFoundException>(() => ProtonCliLocator.Locate(new ProtonCliDiscoveryRequest
        {
            ExecutableName = ExecutableName,
            PathDirectories = [],
            IncludeApplicationDirectory = false,
        }));

        Assert.Empty(exception.AttemptedPaths);
        Assert.Contains(ExecutableName, exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Locate_ListsProbedCandidatesWhenNothingMatches()
    {
        var directory = Path.Combine(_rootDirectory, "empty");
        Directory.CreateDirectory(directory);

        var exception = Assert.Throws<ProtonCliNotFoundException>(() => ProtonCliLocator.Locate(new ProtonCliDiscoveryRequest
        {
            ExecutableName = ExecutableName,
            SearchDirectories = [directory],
            PathDirectories = [],
            IncludeApplicationDirectory = false,
        }));

        Assert.Contains(Path.Combine(directory, FileName), exception.AttemptedPaths);
    }

    [Fact]
    public void Locate_CalledWithNullRequest_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => ProtonCliLocator.Locate(null!));
    }

    [Fact]
    public void Locate_CalledWithEmptyExecutableName_Throws()
    {
        Assert.Throws<ArgumentException>(() => ProtonCliLocator.Locate(new ProtonCliDiscoveryRequest { ExecutableName = " " }));
    }

    [Fact]
    public void Locate_SkipsNonExecutableFile()
    {
        if (OperatingSystem.IsWindows())
        {
            return;
        }

        var directory = Path.Combine(_rootDirectory, "not-executable");
        Directory.CreateDirectory(directory);
        File.WriteAllText(Path.Combine(directory, ExecutableName), string.Empty);

        Assert.Throws<ProtonCliNotFoundException>(() => ProtonCliLocator.Locate(new ProtonCliDiscoveryRequest
        {
            ExecutableName = ExecutableName,
            SearchDirectories = [directory],
            PathDirectories = [],
            IncludeApplicationDirectory = false,
        }));
    }

    [Fact]
    public void Locate_ExpandsEnvironmentVariablesInSearchDirectories()
    {
        var executable = CreateExecutable("expanded", FileName);
        const string rawDirectory = "%BONBON_TEST_DIRECTORY%";

        Environment.SetEnvironmentVariable("BONBON_TEST_DIRECTORY", Path.Combine(_rootDirectory, "expanded"));

        try
        {
            var location = ProtonCliLocator.Locate(new ProtonCliDiscoveryRequest
            {
                ExecutableName = ExecutableName,
                SearchDirectories = [rawDirectory],
                PathDirectories = [],
                IncludeApplicationDirectory = false,
            });

            Assert.Equal(executable, location.FilePath);
        }
        finally
        {
            Environment.SetEnvironmentVariable("BONBON_TEST_DIRECTORY", null);
        }
    }

    private string CreateExecutable(string directoryName, string fileName)
    {
        var directory = Path.Combine(_rootDirectory, directoryName);
        Directory.CreateDirectory(directory);

        var path = Path.Combine(directory, fileName);
        File.WriteAllText(path, "#!/bin/sh\nexit 0\n");

        if (!OperatingSystem.IsWindows())
        {
            File.SetUnixFileMode(path, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
        }

        return path;
    }
}
