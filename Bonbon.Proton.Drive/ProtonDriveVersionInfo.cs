using JetBrains.Annotations;

namespace Bonbon.Proton.Drive;

/// <summary>
/// Describes the versions reported by the Proton Drive command line interface.
/// </summary>
[PublicAPI]
public sealed record ProtonDriveVersionInfo
{
    /// <summary>
    /// Gets the version of the command line interface as reported to the user.
    /// </summary>
    /// <value>The version including build metadata, for example <c>0.9.0+75612299</c>.</value>
    public string? CliVersion { get; init; }

    /// <summary>
    /// Gets the version of the embedded Proton Drive SDK.
    /// </summary>
    /// <value>The SDK version including build metadata.</value>
    public string? SdkVersion { get; init; }

    /// <summary>
    /// Gets a value indicating whether the executed command line interface reported itself as up to date.
    /// </summary>
    /// <value>
    /// <see langword="true"/> when the executable reported itself as up to date, <see langword="false"/> when a newer
    /// version is available and <see langword="null"/> when the output does not contain a version statement.
    /// </value>
    public bool? IsLatest { get; init; }

    /// <summary>
    /// Gets the complete output of the version command.
    /// </summary>
    /// <value>The raw version output.</value>
    public string RawOutput { get; init; } = string.Empty;
}
