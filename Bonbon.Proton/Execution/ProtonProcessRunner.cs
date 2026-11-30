using System.ComponentModel;
using System.Diagnostics;
using System.Text;
using JetBrains.Annotations;

namespace Bonbon.Proton.Execution;

/// <summary>
/// Default implementation of <see cref="IProtonProcessRunner"/> that runs the executable as a child process.
/// </summary>
/// <remarks>
/// Standard output and standard error are read concurrently, so executables that write a lot of data
/// cannot deadlock. Cancellation and timeouts terminate the whole process tree.
/// </remarks>
[PublicAPI]
public sealed class ProtonProcessRunner : IProtonProcessRunner
{
    private const int BufferSize = 4096;

    /// <inheritdoc />
    public async Task<ProtonProcessResult> RunAsync(ProtonProcessInvocation invocation, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(invocation);

        using var process = new Process { StartInfo = CreateStartInfo(invocation) };

        try
        {
            if (!process.Start())
            {
                throw new ProtonProcessStartException($"The process '{invocation.ExecutablePath}' could not be started.", invocation.CommandLine);
            }
        }
        catch (Exception exception) when (exception is Win32Exception or InvalidOperationException)
        {
            throw new ProtonProcessStartException(
                $"The process '{invocation.ExecutablePath}' could not be started: {exception.Message}",
                invocation.CommandLine,
                exception);
        }

        var standardOutput = new StringBuilder();
        var standardError = new StringBuilder();

        using var timeoutSource = invocation.Timeout is { } timeout ? new CancellationTokenSource(timeout) : null;
        using var linkedSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, timeoutSource?.Token ?? CancellationToken.None);

        var outputTask = PumpAsync(process.StandardOutput, standardOutput, invocation.StandardOutputLineHandler, linkedSource.Token);
        var errorTask = PumpAsync(process.StandardError, standardError, invocation.StandardErrorLineHandler, linkedSource.Token);

        try
        {
            await WriteStandardInputAsync(process, invocation, linkedSource.Token).ConfigureAwait(false);
            await process.WaitForExitAsync(linkedSource.Token).ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            KillProcess(process);
            await AwaitPumpsAsync(outputTask, errorTask).ConfigureAwait(false);

            throw new ProtonCliTimeoutException(
                $"The command '{invocation.CommandLine}' exceeded the timeout of {invocation.Timeout}.",
                invocation.CommandLine,
                standardOutput.ToString(),
                standardError.ToString());
        }
        catch (OperationCanceledException)
        {
            KillProcess(process);
            await AwaitPumpsAsync(outputTask, errorTask).ConfigureAwait(false);
            throw;
        }

        await AwaitPumpsAsync(outputTask, errorTask).ConfigureAwait(false);

        return new ProtonProcessResult
        {
            Invocation = invocation,
            ExitCode = process.ExitCode,
            StandardOutput = standardOutput.ToString(),
            StandardError = standardError.ToString(),
        };
    }

    private static ProcessStartInfo CreateStartInfo(ProtonProcessInvocation invocation)
    {
        var startInfo = new ProcessStartInfo(invocation.ExecutablePath)
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardInput = !invocation.InheritStandardInput,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8,
        };

        if (!string.IsNullOrWhiteSpace(invocation.WorkingDirectory))
        {
            startInfo.WorkingDirectory = invocation.WorkingDirectory;
        }

        foreach (var argument in invocation.Arguments)
        {
            startInfo.ArgumentList.Add(argument);
        }

        if (invocation.EnvironmentVariables is { Count: > 0 } environmentVariables)
        {
            foreach (var (name, value) in environmentVariables)
            {
                if (value is null)
                {
                    startInfo.Environment.Remove(name);
                }
                else
                {
                    startInfo.Environment[name] = value;
                }
            }
        }

        return startInfo;
    }

    private static async Task WriteStandardInputAsync(Process process, ProtonProcessInvocation invocation, CancellationToken cancellationToken)
    {
        if (!process.StartInfo.RedirectStandardInput)
        {
            return;
        }

        try
        {
            if (!string.IsNullOrEmpty(invocation.StandardInput))
            {
                await process.StandardInput.WriteAsync(invocation.StandardInput.AsMemory(), cancellationToken).ConfigureAwait(false);
                await process.StandardInput.FlushAsync(cancellationToken).ConfigureAwait(false);
            }
        }
        catch (IOException)
        {
            // The process closed its standard input early; the exit code describes the outcome.
        }
        finally
        {
            try
            {
                process.StandardInput.Close();
            }
            catch (IOException)
            {
                // The underlying stream is already closed.
            }
        }
    }

    private static async Task PumpAsync(StreamReader reader, StringBuilder target, Action<string>? lineHandler, CancellationToken cancellationToken)
    {
        var buffer = new char[BufferSize];
        var pendingLine = lineHandler is null ? null : new StringBuilder();

        while (true)
        {
            int read;

            try
            {
                read = await reader.ReadAsync(buffer.AsMemory(), cancellationToken).ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
                return;
            }

            if (read == 0)
            {
                break;
            }

            target.Append(buffer, 0, read);

            if (pendingLine is null || lineHandler is null)
            {
                continue;
            }

            pendingLine.Append(buffer, 0, read);
            EmitLines(pendingLine, lineHandler);
        }

        if (pendingLine is { Length: > 0 } && lineHandler is not null)
        {
            lineHandler(TrimLineEnding(pendingLine.ToString()));
        }
    }

    private static void EmitLines(StringBuilder pendingLine, Action<string> lineHandler)
    {
        var start = 0;

        for (var index = 0; index < pendingLine.Length; index++)
        {
            if (pendingLine[index] != '\n')
            {
                continue;
            }

            lineHandler(TrimLineEnding(pendingLine.ToString(start, index - start)));
            start = index + 1;
        }

        if (start > 0)
        {
            pendingLine.Remove(0, start);
        }
    }

    private static string TrimLineEnding(string line)
    {
        return line.EndsWith('\r') ? line[..^1] : line;
    }

    private static async Task AwaitPumpsAsync(Task first, Task second)
    {
        await Task.WhenAll(first, second).ConfigureAwait(false);
    }

    private static void KillProcess(Process process)
    {
        try
        {
            if (!process.HasExited)
            {
                process.Kill(entireProcessTree: true);
            }
        }
        catch (Exception exception) when (exception is InvalidOperationException or NotSupportedException or Win32Exception)
        {
            // The process already exited or cannot be terminated; the caller observes the original failure.
        }
    }
}
