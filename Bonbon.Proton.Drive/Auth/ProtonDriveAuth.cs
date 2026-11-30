using Bonbon.Proton.Drive.Internal;
using Bonbon.Proton.Drive.FileSystem;
using JetBrains.Annotations;

namespace Bonbon.Proton.Drive.Auth;

/// <summary>
/// Exposes the <c>auth</c> commands of the Proton Drive command line interface.
/// </summary>
[PublicAPI]
public sealed class ProtonDriveAuth
{
    private readonly ProtonDriveCommandRunner _runner;

    internal ProtonDriveAuth(ProtonDriveCommandRunner runner)
    {
        _runner = runner;
    }

    /// <summary>
    /// Starts the interactive sign in flow.
    /// </summary>
    /// <remarks>
    /// The command line interface opens the default browser and keeps polling until the authentication completes or
    /// the operation is cancelled. Sign in messages are forwarded to the configured output handlers.
    /// </remarks>
    /// <param name="cancellationToken">The token that cancels the sign in flow.</param>
    /// <returns>A task that completes when the sign in succeeded.</returns>
    public async Task LoginAsync(CancellationToken cancellationToken = default)
    {
        await _runner.ExecuteAsync(["auth", "login"], [], useJson: false, cancellationToken, inheritStandardInput: true).ConfigureAwait(false);
    }

    /// <summary>
    /// Signs out and clears the local credentials and caches.
    /// </summary>
    /// <remarks>Signing out while no session exists succeeds without an error.</remarks>
    /// <param name="cancellationToken">The token that cancels the operation.</param>
    /// <returns>A task that completes when the credentials were cleared.</returns>
    public async Task LogoutAsync(CancellationToken cancellationToken = default)
    {
        await _runner.ExecuteAsync(["auth", "logout"], [], useJson: false, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Determines whether a usable session exists by listing the top level sections of Proton Drive.
    /// </summary>
    /// <remarks>
    /// The Proton Drive command line interface does not expose a dedicated status command, so this method performs a
    /// read only remote call. Any failure other than a missing session is reported as an exception.
    /// </remarks>
    /// <param name="cancellationToken">The token that cancels the operation.</param>
    /// <returns><see langword="true"/> when a session is available; otherwise, <see langword="false"/>.</returns>
    public async Task<bool> IsSignedInAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            await _runner.ExecuteAsync(["filesystem", "list"], [ProtonRemotePath.Root.Value], useJson: true, cancellationToken).ConfigureAwait(false);
            return true;
        }
        catch (ProtonCliNotAuthenticatedException)
        {
            return false;
        }
    }
}
