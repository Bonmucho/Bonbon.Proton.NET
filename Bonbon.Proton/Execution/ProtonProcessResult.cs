using JetBrains.Annotations;

namespace Bonbon.Proton.Execution;

/// <summary>
/// Represents the captured result of a finished Proton command line interface invocation.
/// </summary>
[PublicAPI]
public sealed record ProtonProcessResult
{
    /// <summary>
    /// Gets a value indicating whether the process finished with exit code zero.
    /// </summary>
    /// <value><see langword="true"/> when the process succeeded; otherwise, <see langword="false"/>.</value>
    public bool Succeeded => ExitCode == 0;

    /// <summary>
    /// Gets the invocation that produced this result.
    /// </summary>
    /// <value>The executed invocation.</value>
    public required ProtonProcessInvocation Invocation { get; init; }

    /// <summary>
    /// Gets the exit code of the process.
    /// </summary>
    /// <value>The exit code of the process.</value>
    public required int ExitCode { get; init; }

    /// <summary>
    /// Gets the complete standard output of the process.
    /// </summary>
    /// <value>The standard output.</value>
    public required string StandardOutput { get; init; }

    /// <summary>
    /// Gets the complete standard error of the process.
    /// </summary>
    /// <value>The standard error.</value>
    public required string StandardError { get; init; }
}
