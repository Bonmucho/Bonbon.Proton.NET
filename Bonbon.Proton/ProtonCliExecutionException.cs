using JetBrains.Annotations;

namespace Bonbon.Proton;

/// <summary>
/// The exception that is thrown when a Proton command line interface invocation finishes with a non-zero exit code.
/// </summary>
[PublicAPI]
public class ProtonCliExecutionException : ProtonCliException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ProtonCliExecutionException"/> class.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    /// <param name="commandLine">The command line that failed.</param>
    /// <param name="exitCode">The exit code of the process.</param>
    /// <param name="standardOutput">The captured standard output.</param>
    /// <param name="standardError">The captured standard error.</param>
    public ProtonCliExecutionException(string message, string commandLine, int exitCode, string standardOutput, string standardError)
        : base(message)
    {
        CommandLine = commandLine;
        ExitCode = exitCode;
        StandardOutput = standardOutput;
        StandardError = standardError;
    }

    /// <summary>
    /// Gets the command line that failed.
    /// </summary>
    /// <value>The failed command line.</value>
    public string CommandLine { get; }

    /// <summary>
    /// Gets the exit code of the process.
    /// </summary>
    /// <value>The exit code of the process.</value>
    public int ExitCode { get; }

    /// <summary>
    /// Gets the captured standard output.
    /// </summary>
    /// <value>The standard output of the failed invocation.</value>
    public string StandardOutput { get; }

    /// <summary>
    /// Gets the captured standard error.
    /// </summary>
    /// <value>The standard error of the failed invocation.</value>
    public string StandardError { get; }
}
