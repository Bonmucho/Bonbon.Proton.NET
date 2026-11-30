using JetBrains.Annotations;

namespace Bonbon.Proton.Drive.Models;

/// <summary>
/// Represents a single revision of a Proton Drive file.
/// </summary>
[PublicAPI]
public sealed record DriveFileRevision
{
    /// <summary>
    /// Gets the unique identifier of the revision.
    /// </summary>
    /// <value>The revision UID.</value>
    public string? Uid { get; init; }

    /// <summary>
    /// Gets the state of the revision, for example <c>active</c>.
    /// </summary>
    /// <value>The revision state as reported by Proton Drive.</value>
    public string? State { get; init; }

    /// <summary>
    /// Gets the creation time of the revision.
    /// </summary>
    /// <value>The creation time of the revision.</value>
    public DateTimeOffset? CreationTime { get; init; }

    /// <summary>
    /// Gets the author of the revision content.
    /// </summary>
    /// <value>The decrypted content author.</value>
    public DriveNodeText? ContentAuthor { get; init; }

    /// <summary>
    /// Gets the storage size of the revision in bytes.
    /// </summary>
    /// <value>The storage size of the revision in bytes.</value>
    public long? StorageSize { get; init; }

    /// <summary>
    /// Gets a value indicating whether the revision was created by an import.
    /// </summary>
    /// <value><see langword="true"/> when the revision is imported; otherwise, <see langword="false"/>.</value>
    public bool IsImported { get; init; }

    /// <summary>
    /// Gets the claimed digests of the revision.
    /// </summary>
    /// <value>The claimed digests, or <see langword="null"/> when they are not reported.</value>
    public DriveClaimedDigests? ClaimedDigests { get; init; }
}
