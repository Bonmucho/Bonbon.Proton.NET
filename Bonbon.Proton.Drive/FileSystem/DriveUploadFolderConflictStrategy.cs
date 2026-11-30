using JetBrains.Annotations;

namespace Bonbon.Proton.Drive.FileSystem;

/// <summary>
/// Describes how an upload resolves conflicts with existing remote folders.
/// </summary>
[PublicAPI]
public enum DriveUploadFolderConflictStrategy
{
    /// <summary>Merges the local folder contents into the existing remote folder.</summary>
    Merge,

    /// <summary>Adds a unique suffix to the name of the uploaded folder.</summary>
    Rename,

    /// <summary>Trashes the remote folder and uploads the local copy.</summary>
    Replace,

    /// <summary>Skips the conflicting folder.</summary>
    Skip,
}
