using Bonbon.Proton.Execution;

namespace Bonbon.Proton.Drive.Tests.Execution;

public sealed class ProtonProcessRunnerTests
{
    private static readonly string DotnetExecutable = Environment.GetEnvironmentVariable("DOTNET_HOST_PATH") ?? "dotnet";

    [Fact]
    public async Task RunAsync_CapturesStandardOutputAndExitCode()
    {
        var result = await new ProtonProcessRunner().RunAsync(CreateInvocation(DotnetExecutable, "--version"), CancellationToken.None);

        Assert.True(result.Succeeded);
        Assert.Equal(0, result.ExitCode);
        Assert.False(string.IsNullOrWhiteSpace(result.StandardOutput));
    }

    [Fact]
    public async Task RunAsync_CapturesStandardErrorAndNonZeroExitCode()
    {
        var result = await new ProtonProcessRunner().RunAsync(CreateInvocation(DotnetExecutable, "--bonbon-not-a-real-option"), CancellationToken.None);

        Assert.False(result.Succeeded);
        Assert.NotEqual(0, result.ExitCode);
        Assert.False(string.IsNullOrWhiteSpace(result.StandardError));
    }

    [Fact]
    public async Task RunAsync_InvokesLineHandlerForEveryOutputLine()
    {
        var lines = new List<string>();

        var result = await new ProtonProcessRunner().RunAsync(
            CreateInvocation(DotnetExecutable, "--version") with { StandardOutputLineHandler = lines.Add },
            CancellationToken.None);

        Assert.Equal(0, result.ExitCode);
        Assert.NotEmpty(lines);
        Assert.All(lines, line => Assert.DoesNotContain('\n', line));
    }

    [Fact]
    public async Task RunAsync_WithMissingExecutable_Throws()
    {
        var missingExecutable = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"), "missing");

        await Assert.ThrowsAsync<ProtonProcessStartException>(
            () => new ProtonProcessRunner().RunAsync(CreateInvocation(missingExecutable, "--version"), CancellationToken.None));
    }

    [Fact]
    public async Task RunAsync_WithTimeout_ThrowsTimeoutException()
    {
        if (!TryCreateSlowInvocation(out var invocation))
        {
            return;
        }

        var stopwatch = System.Diagnostics.Stopwatch.StartNew();

        var exception = await Assert.ThrowsAsync<ProtonCliTimeoutException>(
            () => new ProtonProcessRunner().RunAsync(invocation with { Timeout = TimeSpan.FromMilliseconds(200) }, CancellationToken.None));

        stopwatch.Stop();

        Assert.Equal(-1, exception.ExitCode);
        Assert.True(stopwatch.Elapsed < TimeSpan.FromSeconds(10), "The process was not terminated after the timeout.");
    }

    [Fact]
    public async Task RunAsync_Cancellation_TerminatesProcess()
    {
        if (!TryCreateSlowInvocation(out var invocation))
        {
            return;
        }

        using var cancellationSource = new CancellationTokenSource(TimeSpan.FromMilliseconds(200));
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => new ProtonProcessRunner().RunAsync(invocation, cancellationSource.Token));

        stopwatch.Stop();

        Assert.True(stopwatch.Elapsed < TimeSpan.FromSeconds(10), "The process was not terminated after cancellation.");
    }

    [Fact]
    public async Task RunAsync_WritesStandardInputAndClosesIt()
    {
        if (OperatingSystem.IsWindows())
        {
            return;
        }

        var invocation = CreateInvocation("/bin/sh", "-c", "cat") with { StandardInput = "bonbon input" };

        var result = await new ProtonProcessRunner().RunAsync(invocation, CancellationToken.None);

        Assert.Equal(0, result.ExitCode);
        Assert.Equal("bonbon input", result.StandardOutput);
    }

    [Fact]
    public async Task RunAsync_ClosesStandardInputImmediatelyWhenNoInputIsPassed()
    {
        if (OperatingSystem.IsWindows())
        {
            return;
        }

        var invocation = CreateInvocation("/bin/sh", "-c", "cat") with { Timeout = TimeSpan.FromSeconds(20) };

        var result = await new ProtonProcessRunner().RunAsync(invocation, CancellationToken.None);

        Assert.Equal(0, result.ExitCode);
        Assert.Equal(string.Empty, result.StandardOutput);
    }

    [Fact]
    public async Task RunAsync_AppliesEnvironmentVariableOverrides()
    {
        if (OperatingSystem.IsWindows())
        {
            return;
        }

        var invocation = CreateInvocation("/bin/sh", "-c", "printf %s \"$BONBON_TEST_VARIABLE\"") with
        {
            EnvironmentVariables = new Dictionary<string, string?> { ["BONBON_TEST_VARIABLE"] = "value" },
        };

        var result = await new ProtonProcessRunner().RunAsync(invocation, CancellationToken.None);

        Assert.Equal("value", result.StandardOutput);
    }

    private static bool TryCreateSlowInvocation(out ProtonProcessInvocation invocation)
    {
        if (OperatingSystem.IsWindows())
        {
            invocation = null!;
            return false;
        }

        invocation = CreateInvocation("/bin/sh", "-c", "sleep 30");
        return true;
    }

    private static ProtonProcessInvocation CreateInvocation(string executablePath, params string[] arguments)
    {
        return new ProtonProcessInvocation
        {
            ExecutablePath = executablePath,
            Arguments = arguments,
        };
    }
}
