using JetBrains.Annotations;

namespace Bonbon.Proton.Drive.Models;

/// <summary>
/// Represents the calculated size of a Proton Drive node.
/// </summary>
[PublicAPI]
public sealed record DriveSize
{
    /// <summary>
    /// Gets the total size in bytes, including all active and trashed descendants.
    /// </summary>
    /// <value>The total size in bytes.</value>
    public long Size { get; init; }

    /// <summary>
    /// Gets the number of descendants that contribute to <see cref="Size"/>.
    /// </summary>
    /// <value>The number of descendants.</value>
    public int NumberOfDescendants { get; init; }
}
