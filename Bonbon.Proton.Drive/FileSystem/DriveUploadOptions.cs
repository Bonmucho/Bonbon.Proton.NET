using JetBrains.Annotations;

namespace Bonbon.Proton.Drive.FileSystem;

/// <summary>
/// Configures a Proton Drive upload.
/// </summary>
/// <remarks>
/// The command line interface asks the user how to resolve conflicts unless a strategy is provided.
/// Because a library must never block on an interactive prompt, both strategies default to non destructive values.
/// </remarks>
[PublicAPI]
public sealed record DriveUploadOptions
{
    /// <summary>
    /// Gets the strategy that is applied to conflicting files.
    /// </summary>
    /// <value>The file conflict strategy. Defaults to <see cref="DriveUploadFileConflictStrategy.Rename"/>.</value>
    public DriveUploadFileConflictStrategy FileConflictStrategy { get; init; } = DriveUploadFileConflictStrategy.Rename;

    /// <summary>
    /// Gets the strategy that is applied to conflicting folders.
    /// </summary>
    /// <value>The folder conflict strategy. Defaults to <see cref="DriveUploadFolderConflictStrategy.Rename"/>.</value>
    public DriveUploadFolderConflictStrategy FolderConflictStrategy { get; init; } = DriveUploadFolderConflictStrategy.Rename;

    /// <summary>
    /// Gets a value indicating whether thumbnail generation is skipped.
    /// </summary>
    /// <value><see langword="true"/> when thumbnails are skipped; otherwise, <see langword="false"/>.</value>
    public bool SkipThumbnails { get; init; }
}
