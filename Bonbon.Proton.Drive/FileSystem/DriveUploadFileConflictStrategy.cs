using JetBrains.Annotations;

namespace Bonbon.Proton.Drive.FileSystem;

/// <summary>
/// Describes how an upload resolves conflicts with existing remote files.
/// </summary>
[PublicAPI]
public enum DriveUploadFileConflictStrategy
{
    /// <summary>Creates a new revision of the existing remote file.</summary>
    CreateNewRevision,

    /// <summary>Adds a unique suffix to the name of the uploaded file.</summary>
    Rename,

    /// <summary>Trashes the remote file and uploads the local copy.</summary>
    Replace,

    /// <summary>Skips the conflicting file.</summary>
    Skip,
}
