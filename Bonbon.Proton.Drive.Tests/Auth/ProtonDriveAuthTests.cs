using Bonbon.Proton.Drive.Tests.Infrastructure;

namespace Bonbon.Proton.Drive.Tests.Auth;

public sealed class ProtonDriveAuthTests
{
    [Fact]
    public async Task LoginAsync_SendsAuthLoginAndInheritsStandardInput()
    {
        var runner = new FakeProtonProcessRunner();
        var client = DriveTestClient.Create(runner);

        await client.Auth.LoginAsync(CancellationToken.None);

        var invocation = runner.SingleInvocation();
        invocation.HasArguments("auth", "login");
        Assert.True(invocation.InheritStandardInput);
    }

    [Fact]
    public async Task LogoutAsync_SendsAuthLogoutWithoutInheritedStandardInput()
    {
        var runner = new FakeProtonProcessRunner();
        var client = DriveTestClient.Create(runner);

        await client.Auth.LogoutAsync(CancellationToken.None);

        var invocation = runner.SingleInvocation();
        invocation.HasArguments("auth", "logout");
        Assert.False(invocation.InheritStandardInput);
    }

    [Fact]
    public async Task IsSignedInAsync_ReturnsTrue_WhenSectionsCanBeListed()
    {
        var runner = new FakeProtonProcessRunner().Respond(standardOutput: DriveJsonFixtures.Sections);
        var client = DriveTestClient.Create(runner);

        var isSignedIn = await client.Auth.IsSignedInAsync(CancellationToken.None);

        Assert.True(isSignedIn);
        runner.SingleInvocation().HasArguments("filesystem", "list", "--json", "--", "/");
    }

    [Fact]
    public async Task IsSignedInAsync_ReturnsFalse_WhenNoSessionExists()
    {
        var runner = new FakeProtonProcessRunner().Respond(exitCode: 1, standardError: "You need to login first");
        var client = DriveTestClient.Create(runner);

        var isSignedIn = await client.Auth.IsSignedInAsync(CancellationToken.None);

        Assert.False(isSignedIn);
    }

    [Fact]
    public async Task IsSignedInAsync_PropagatesOtherFailures()
    {
        var runner = new FakeProtonProcessRunner().Respond(exitCode: 1, standardError: "Network unreachable");
        var client = DriveTestClient.Create(runner);

        var exception = await Assert.ThrowsAsync<ProtonCliExecutionException>(() => client.Auth.IsSignedInAsync(CancellationToken.None));

        Assert.IsNotType<ProtonCliNotAuthenticatedException>(exception);
    }
}
