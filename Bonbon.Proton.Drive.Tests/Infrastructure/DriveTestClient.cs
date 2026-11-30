using Bonbon.Proton.Drive;

namespace Bonbon.Proton.Drive.Tests.Infrastructure;

internal static class DriveTestClient
{
    public static ProtonDriveClient Create(FakeProtonProcessRunner runner, Func<ProtonDriveOptions, ProtonDriveOptions>? configure = null)
    {
        var options = new ProtonDriveOptions
        {
            ExecutablePath = TestExecutablePath,
            ExecutablePathVariable = null,
            PathDirectories = [],
            IncludeApplicationDirectory = false,
        };

        if (configure is not null)
        {
            options = configure(options);
        }

        return new ProtonDriveClient(options, runner);
    }

    private static string TestExecutablePath => Environment.ProcessPath
        ?? throw new InvalidOperationException("The path of the current process is not available.");
}
