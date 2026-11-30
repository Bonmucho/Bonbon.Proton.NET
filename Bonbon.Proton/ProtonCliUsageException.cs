using JetBrains.Annotations;

namespace Bonbon.Proton;

/// <summary>
/// The exception that is thrown when the command line interface rejects the passed arguments.
/// </summary>
[PublicAPI]
public sealed class ProtonCliUsageException : ProtonCliExecutionException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ProtonCliUsageException"/> class.
    /// </summary>
    /// <param name="commandLine">The command line that failed.</param>
    /// <param name="exitCode">The exit code of the process.</param>
    /// <param name="standardOutput">The captured standard output.</param>
    /// <param name="standardError">The captured standard error.</param>
    public ProtonCliUsageException(string commandLine, int exitCode, string standardOutput, string standardError)
        : base(
            $"The command line '{commandLine}' was rejected: {standardError.Trim()}",
            commandLine,
            exitCode,
            standardOutput,
            standardError)
    {
    }
}
