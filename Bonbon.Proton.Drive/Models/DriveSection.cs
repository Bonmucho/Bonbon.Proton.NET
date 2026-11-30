using JetBrains.Annotations;

namespace Bonbon.Proton.Drive.Models;

/// <summary>
/// Represents a top level section of Proton Drive, for example <c>/my-files</c>.
/// </summary>
[PublicAPI]
public sealed record DriveSection
{
    /// <summary>
    /// Gets the POSIX style remote path of the section.
    /// </summary>
    /// <value>The remote path of the section.</value>
    public required string Path { get; init; }
}
