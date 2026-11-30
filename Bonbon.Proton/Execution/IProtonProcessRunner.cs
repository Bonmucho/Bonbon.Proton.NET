using JetBrains.Annotations;

namespace Bonbon.Proton.Execution;

/// <summary>
/// Executes Proton command line interface invocations.
/// </summary>
[PublicAPI]
public interface IProtonProcessRunner
{
    /// <summary>
    /// Runs the specified invocation and captures its output.
    /// </summary>
    /// <param name="invocation">The invocation to run.</param>
    /// <param name="cancellationToken">The token that cancels the invocation and terminates the process tree.</param>
    /// <returns>The captured result of the invocation.</returns>
    Task<ProtonProcessResult> RunAsync(ProtonProcessInvocation invocation, CancellationToken cancellationToken = default);
}
