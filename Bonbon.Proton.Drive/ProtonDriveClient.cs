using System.Text.RegularExpressions;
using Bonbon.Proton.Cli;
using Bonbon.Proton.Drive.Auth;
using Bonbon.Proton.Drive.FileSystem;
using Bonbon.Proton.Drive.Internal;
using Bonbon.Proton.Execution;
using JetBrains.Annotations;

namespace Bonbon.Proton.Drive;

/// <summary>
/// Provides access to the Proton Drive command line interface.
/// </summary>
/// <remarks>
/// The client is stateless per command and safe to use from multiple threads. It never stores credentials itself;
/// authentication is handled by the command line interface.
/// </remarks>
[PublicAPI]
public sealed partial class ProtonDriveClient
{
    private readonly ProtonDriveCommandRunner _runner;

    /// <summary>
    /// Gets the location of the executable that is used to run the commands.
    /// </summary>
    /// <value>The discovered executable location.</value>
    /// <exception cref="ProtonCliNotFoundException">The executable could not be found.</exception>
    public ProtonCliLocation CliLocation => _runner.Location;

    /// <summary>
    /// Gets the options that were used to create this client.
    /// </summary>
    /// <value>The effective options of this client.</value>
    public ProtonDriveOptions Options { get; }

    /// <summary>
    /// Gets the client for the <c>auth</c> commands.
    /// </summary>
    /// <value>The authentication client.</value>
    public ProtonDriveAuth Auth { get; }

    /// <summary>
    /// Gets the client for the <c>filesystem</c> commands.
    /// </summary>
    /// <value>The file system client.</value>
    public ProtonDriveFileSystem FileSystem { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="ProtonDriveClient"/> class with portable default options.
    /// </summary>
    public ProtonDriveClient()
        : this(new ProtonDriveOptions())
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ProtonDriveClient"/> class.
    /// </summary>
    /// <param name="options">The options that configure discovery and execution.</param>
    public ProtonDriveClient(ProtonDriveOptions options)
        : this(options, new ProtonProcessRunner())
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ProtonDriveClient"/> class.
    /// </summary>
    /// <param name="options">The options that configure discovery and execution.</param>
    /// <param name="processRunner">The process runner that executes the commands.</param>
    public ProtonDriveClient(ProtonDriveOptions options, IProtonProcessRunner processRunner)
    {
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(processRunner);

        Options = options;
        _runner = new ProtonDriveCommandRunner(options, processRunner);
        Auth = new ProtonDriveAuth(_runner);
        FileSystem = new ProtonDriveFileSystem(_runner);
    }

    /// <summary>
    /// Gets the versions reported by the command line interface and its embedded SDK.
    /// </summary>
    /// <remarks>This command verifies the installation and is useful to diagnose discovery problems.</remarks>
    /// <param name="cancellationToken">The token that cancels the operation.</param>
    /// <returns>The reported version information.</returns>
    public async Task<ProtonDriveVersionInfo> GetVersionInfoAsync(CancellationToken cancellationToken = default)
    {
        var result = await _runner.ExecuteAsync(["--version"], [], useJson: false, cancellationToken).ConfigureAwait(false);

        return ParseVersionInfo(result.StandardOutput);
    }

    private static ProtonDriveVersionInfo ParseVersionInfo(string output)
    {
        var cliMatch = CliVersionRegex().Match(output);
        var sdkMatch = SdkVersionRegex().Match(output);

        return new ProtonDriveVersionInfo
        {
            CliVersion = cliMatch.Success ? cliMatch.Groups["version"].Value : null,
            SdkVersion = sdkMatch.Success ? sdkMatch.Groups["version"].Value : null,
            IsLatest = ParseIsLatest(output),
            RawOutput = output.Trim(),
        };
    }

    private static bool? ParseIsLatest(string output)
    {
        if (output.Contains("latest version", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        return output.Contains("new version", StringComparison.OrdinalIgnoreCase) ? false : null;
    }

    [GeneratedRegex(@"^Proton Drive CLI\s+\S+@(?<version>\S+)\s*$", RegexOptions.Multiline | RegexOptions.CultureInvariant)]
    private static partial Regex CliVersionRegex();

    [GeneratedRegex(@"^Proton Drive SDK\s+\S+@(?<version>\S+)\s*$", RegexOptions.Multiline | RegexOptions.CultureInvariant)]
    private static partial Regex SdkVersionRegex();
}
