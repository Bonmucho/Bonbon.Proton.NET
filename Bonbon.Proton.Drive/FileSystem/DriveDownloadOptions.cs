using JetBrains.Annotations;

namespace Bonbon.Proton.Drive.FileSystem;

/// <summary>
/// Configures a Proton Drive download.
/// </summary>
/// <remarks>
/// The command line interface asks the user how to resolve conflicts unless a strategy is provided.
/// Because a library must never block on an interactive prompt, both strategies default to non destructive values.
/// </remarks>
[PublicAPI]
public sealed record DriveDownloadOptions
{
    /// <summary>
    /// Gets the strategy that is applied to conflicting files.
    /// </summary>
    /// <value>The file conflict strategy. Defaults to <see cref="DriveDownloadFileConflictStrategy.Rename"/>.</value>
    public DriveDownloadFileConflictStrategy FileConflictStrategy { get; init; } = DriveDownloadFileConflictStrategy.Rename;

    /// <summary>
    /// Gets the strategy that is applied to conflicting folders.
    /// </summary>
    /// <value>The folder conflict strategy. Defaults to <see cref="DriveDownloadFolderConflictStrategy.Merge"/>.</value>
    public DriveDownloadFolderConflictStrategy FolderConflictStrategy { get; init; } = DriveDownloadFolderConflictStrategy.Merge;
}
