using JetBrains.Annotations;

namespace Bonbon.Proton;

/// <summary>
/// The exception that is thrown when a command requires an authenticated session but no credentials are available.
/// </summary>
[PublicAPI]
public sealed class ProtonCliNotAuthenticatedException : ProtonCliExecutionException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ProtonCliNotAuthenticatedException"/> class.
    /// </summary>
    /// <param name="commandLine">The command line that failed.</param>
    /// <param name="exitCode">The exit code of the process.</param>
    /// <param name="standardOutput">The captured standard output.</param>
    /// <param name="standardError">The captured standard error.</param>
    public ProtonCliNotAuthenticatedException(string commandLine, int exitCode, string standardOutput, string standardError)
        : base(
            $"No Proton session is available. Sign in first using the login command. Affected command: {commandLine}.",
            commandLine,
            exitCode,
            standardOutput,
            standardError)
    {
    }
}
