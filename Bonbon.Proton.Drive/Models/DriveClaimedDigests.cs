using JetBrains.Annotations;

namespace Bonbon.Proton.Drive.Models;

/// <summary>
/// Describes which digests of a file revision were verified.
/// </summary>
[PublicAPI]
public sealed record DriveClaimedDigests
{
    /// <summary>
    /// Gets a value indicating whether the claimed SHA-1 digest was verified.
    /// </summary>
    /// <value><see langword="true"/> when the digest was verified; otherwise, <see langword="false"/>.</value>
    public bool Sha1Verified { get; init; }
}
