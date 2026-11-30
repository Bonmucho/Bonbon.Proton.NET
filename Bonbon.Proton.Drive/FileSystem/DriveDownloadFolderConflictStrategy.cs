using JetBrains.Annotations;

namespace Bonbon.Proton.Drive.FileSystem;

/// <summary>
/// Describes how a download resolves conflicts with existing local folders.
/// </summary>
[PublicAPI]
public enum DriveDownloadFolderConflictStrategy
{
    /// <summary>Merges the remote folder contents into the existing local folder.</summary>
    Merge,

    /// <summary>Adds a unique suffix to the name of the downloaded folder.</summary>
    Rename,

    /// <summary>Deletes the local folder and downloads the remote copy.</summary>
    Remove,

    /// <summary>Skips the conflicting folder.</summary>
    Skip,
}
