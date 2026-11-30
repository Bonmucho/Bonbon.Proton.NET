using JetBrains.Annotations;

namespace Bonbon.Proton;

/// <summary>
/// The exception that is thrown when a command does not finish within the configured timeout.
/// </summary>
/// <remarks>The process tree is terminated and the captured output is preserved. <see cref="ProtonCliExecutionException.ExitCode"/> is <c>-1</c>.</remarks>
[PublicAPI]
public sealed class ProtonCliTimeoutException : ProtonCliExecutionException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ProtonCliTimeoutException"/> class.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    /// <param name="commandLine">The command line that timed out.</param>
    /// <param name="standardOutput">The captured standard output.</param>
    /// <param name="standardError">The captured standard error.</param>
    public ProtonCliTimeoutException(string message, string commandLine, string standardOutput, string standardError)
        : base(message, commandLine, exitCode: -1, standardOutput, standardError)
    {
    }
}
