using JetBrains.Annotations;

namespace Bonbon.Proton.Drive.Models;

/// <summary>
/// Contains folder specific metadata of a Proton Drive node.
/// </summary>
[PublicAPI]
public sealed record DriveFolder
{
    /// <summary>
    /// Gets a value indicating whether the folder was created by an import.
    /// </summary>
    /// <value><see langword="true"/> when the folder is imported; otherwise, <see langword="false"/>.</value>
    public bool IsImported { get; init; }
}
