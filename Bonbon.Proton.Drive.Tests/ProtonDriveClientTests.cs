using Bonbon.Proton.Cli;
using Bonbon.Proton.Drive.Tests.Infrastructure;

namespace Bonbon.Proton.Drive.Tests;

public sealed class ProtonDriveClientTests
{
    [Fact]
    public async Task GetVersionInfoAsync_ParsesCliAndSdkVersion()
    {
        var runner = new FakeProtonProcessRunner().Respond(standardOutput: DriveJsonFixtures.VersionOutput);
        var client = DriveTestClient.Create(runner);

        var versionInfo = await client.GetVersionInfoAsync(CancellationToken.None);

        runner.SingleInvocation().HasArguments("--version");
        Assert.Equal("0.9.0+75612299", versionInfo.CliVersion);
        Assert.Equal("0.22.2+75612299", versionInfo.SdkVersion);
        Assert.True(versionInfo.IsLatest);
    }

    [Fact]
    public async Task GetVersionInfoAsync_DetectsOutdatedCli()
    {
        var runner = new FakeProtonProcessRunner().Respond(standardOutput: DriveJsonFixtures.OutdatedVersionOutput);
        var client = DriveTestClient.Create(runner);

        var versionInfo = await client.GetVersionInfoAsync(CancellationToken.None);

        Assert.False(versionInfo.IsLatest);
    }

    [Fact]
    public async Task GetVersionInfoAsync_WithoutVersionStatement_LeavesLatestUnknown()
    {
        var runner = new FakeProtonProcessRunner().Respond(standardOutput: "unknown output");
        var client = DriveTestClient.Create(runner);

        var versionInfo = await client.GetVersionInfoAsync(CancellationToken.None);

        Assert.Null(versionInfo.CliVersion);
        Assert.Null(versionInfo.SdkVersion);
        Assert.Null(versionInfo.IsLatest);
        Assert.Equal("unknown output", versionInfo.RawOutput);
    }

    [Fact]
    public void CliLocation_WithMissingExplicitPath_Throws()
    {
        var runner = new FakeProtonProcessRunner();
        var missingPath = System.IO.Path.Combine(System.IO.Path.GetTempPath(), Guid.NewGuid().ToString("N"), "proton-drive");
        var client = DriveTestClient.Create(runner, options => options with { ExecutablePath = missingPath });

        var exception = Assert.Throws<ProtonCliNotFoundException>(() => client.CliLocation);

        Assert.Contains(missingPath, exception.AttemptedPaths);
    }

    [Fact]
    public void CliLocation_ReportsConfiguredExecutable()
    {
        var runner = new FakeProtonProcessRunner();
        var client = DriveTestClient.Create(runner);

        Assert.Equal(ProtonCliLocationSource.ExplicitPath, client.CliLocation.Source);
    }

    [Fact]
    public void Constructor_WithoutOptions_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new ProtonDriveClient(null!, new FakeProtonProcessRunner()));
        Assert.Throws<ArgumentNullException>(() => new ProtonDriveClient(new ProtonDriveOptions(), null!));
    }

    [Fact]
    public void Constructor_WithOptions_ExposesOptions()
    {
        var runner = new FakeProtonProcessRunner();
        var options = new ProtonDriveOptions { Verbose = true };
        var client = new ProtonDriveClient(options, runner);

        Assert.True(client.Options.Verbose);
        Assert.NotNull(client.Auth);
        Assert.NotNull(client.FileSystem);
    }
}
