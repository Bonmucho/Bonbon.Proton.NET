using Bonbon.Proton.Execution;

namespace Bonbon.Proton.Drive.Internal;

internal static class ProtonDriveErrorMapper
{
    private const string NotAuthenticatedMarker = "You need to login first";
    private const string UnknownCommandMarker = "Command not found:";
    private const string ArgumentCountMarker = "arguments, got ";

    public static ProtonCliExecutionException Map(ProtonProcessResult result)
    {
        var standardError = result.StandardError.Trim();
        var commandLine = result.Invocation.CommandLine;

        if (standardError.Contains(NotAuthenticatedMarker, StringComparison.OrdinalIgnoreCase))
        {
            return new ProtonCliNotAuthenticatedException(commandLine, result.ExitCode, result.StandardOutput, result.StandardError);
        }

        if (IsUsageError(standardError))
        {
            return new ProtonCliUsageException(commandLine, result.ExitCode, result.StandardOutput, result.StandardError);
        }

        var details = standardError.Length > 0 ? standardError : result.StandardOutput.Trim();

        return new ProtonCliExecutionException(
            $"The command '{commandLine}' failed with exit code {result.ExitCode}: {details}",
            commandLine,
            result.ExitCode,
            result.StandardOutput,
            result.StandardError);
    }

    private static bool IsUsageError(string standardError)
    {
        return standardError.Contains(UnknownCommandMarker, StringComparison.OrdinalIgnoreCase)
            || standardError.Contains(ArgumentCountMarker, StringComparison.OrdinalIgnoreCase);
    }
}
