using JetBrains.Annotations;

namespace Bonbon.Proton.Drive.Models;

/// <summary>
/// Identifies the owner of a Proton Drive node.
/// </summary>
[PublicAPI]
public sealed record DriveOwner
{
    /// <summary>
    /// Gets the email address of the owner.
    /// </summary>
    /// <value>The email address of the owner.</value>
    public string? Email { get; init; }
}
