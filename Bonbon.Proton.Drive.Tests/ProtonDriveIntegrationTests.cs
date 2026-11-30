namespace Bonbon.Proton.Drive.Tests;

/// <summary>
/// Verifies the wrapper against a real Proton Drive command line interface.
/// The tests are skipped unless <c>PROTON_DRIVE_CLI_PATH</c> points to an installed executable.
/// </summary>
public sealed class ProtonDriveIntegrationTests
{
    [Fact]
    public async Task GetVersionInfoAsync_ReportsVersionOfInstalledCli()
    {
        if (!TryCreateClient(out var client))
        {
            return;
        }

        var versionInfo = await client.GetVersionInfoAsync(CancellationToken.None);

        Assert.False(string.IsNullOrWhiteSpace(versionInfo.CliVersion));
        Assert.True(File.Exists(client.CliLocation.FilePath));
    }

    [Fact]
    public async Task ListSectionsAsync_WorksWithInstalledCli()
    {
        if (!TryCreateClient(out var client))
        {
            return;
        }

        if (!await client.Auth.IsSignedInAsync(CancellationToken.None))
        {
            return;
        }

        var sections = await client.FileSystem.ListSectionsAsync(CancellationToken.None);

        Assert.NotEmpty(sections);
    }

    private static bool TryCreateClient(out ProtonDriveClient client)
    {
        var executablePath = Environment.GetEnvironmentVariable(ProtonDriveOptions.DefaultExecutablePathVariable);

        if (string.IsNullOrWhiteSpace(executablePath) || !File.Exists(executablePath))
        {
            client = null!;
            return false;
        }

        client = new ProtonDriveClient();
        return true;
    }
}
