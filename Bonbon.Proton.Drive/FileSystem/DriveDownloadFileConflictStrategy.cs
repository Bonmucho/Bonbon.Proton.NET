using JetBrains.Annotations;

namespace Bonbon.Proton.Drive.FileSystem;

/// <summary>
/// Describes how a download resolves conflicts with existing local files.
/// </summary>
[PublicAPI]
public enum DriveDownloadFileConflictStrategy
{
    /// <summary>Adds a unique suffix to the name of the downloaded file.</summary>
    Rename,

    /// <summary>Deletes the local file and downloads the remote copy.</summary>
    Remove,

    /// <summary>Skips the conflicting file.</summary>
    Skip,
}
