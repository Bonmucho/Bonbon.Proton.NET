using JetBrains.Annotations;

namespace Bonbon.Proton.Drive.Models;

/// <summary>
/// Represents a value that Proton Drive may or may not be able to decrypt.
/// </summary>
[PublicAPI]
public sealed record DriveNodeText
{
    /// <summary>
    /// Gets the decrypted text, if the value is available.
    /// </summary>
    /// <value>The decrypted text, or <see langword="null"/> when the value cannot be decrypted.</value>
    public string? Text => Ok ? Value : null;

    /// <summary>
    /// Gets a value indicating whether the value was decrypted successfully.
    /// </summary>
    /// <value><see langword="true"/> when the value is decryptable; otherwise, <see langword="false"/>.</value>
    public bool Ok { get; init; }

    /// <summary>
    /// Gets the decrypted value.
    /// </summary>
    /// <value>The decrypted value, or <see langword="null"/> when it is not available.</value>
    public string? Value { get; init; }
}
