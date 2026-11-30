using Bonbon.Proton.Drive.FileSystem;

namespace Bonbon.Proton.Drive.Internal;

internal static class DriveConflictStrategyValues
{
    public static string ToCliValue(this DriveUploadFileConflictStrategy strategy)
    {
        return strategy switch
        {
            DriveUploadFileConflictStrategy.CreateNewRevision => "create-new-revision",
            DriveUploadFileConflictStrategy.Rename => "rename",
            DriveUploadFileConflictStrategy.Replace => "replace",
            DriveUploadFileConflictStrategy.Skip => "skip",
            _ => throw new ArgumentOutOfRangeException(nameof(strategy), strategy, "The conflict strategy is not supported by the Proton Drive command line interface."),
        };
    }

    public static string ToCliValue(this DriveUploadFolderConflictStrategy strategy)
    {
        return strategy switch
        {
            DriveUploadFolderConflictStrategy.Merge => "merge",
            DriveUploadFolderConflictStrategy.Rename => "rename",
            DriveUploadFolderConflictStrategy.Replace => "replace",
            DriveUploadFolderConflictStrategy.Skip => "skip",
            _ => throw new ArgumentOutOfRangeException(nameof(strategy), strategy, "The conflict strategy is not supported by the Proton Drive command line interface."),
        };
    }

    public static string ToCliValue(this DriveDownloadFileConflictStrategy strategy)
    {
        return strategy switch
        {
            DriveDownloadFileConflictStrategy.Rename => "rename",
            DriveDownloadFileConflictStrategy.Remove => "remove",
            DriveDownloadFileConflictStrategy.Skip => "skip",
            _ => throw new ArgumentOutOfRangeException(nameof(strategy), strategy, "The conflict strategy is not supported by the Proton Drive command line interface."),
        };
    }

    public static string ToCliValue(this DriveDownloadFolderConflictStrategy strategy)
    {
        return strategy switch
        {
            DriveDownloadFolderConflictStrategy.Merge => "merge",
            DriveDownloadFolderConflictStrategy.Rename => "rename",
            DriveDownloadFolderConflictStrategy.Remove => "remove",
            DriveDownloadFolderConflictStrategy.Skip => "skip",
            _ => throw new ArgumentOutOfRangeException(nameof(strategy), strategy, "The conflict strategy is not supported by the Proton Drive command line interface."),
        };
    }
}
