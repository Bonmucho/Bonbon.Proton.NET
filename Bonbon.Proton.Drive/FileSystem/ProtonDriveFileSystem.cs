using Bonbon.Proton.Drive.Internal;
using Bonbon.Proton.Drive.Models;
using JetBrains.Annotations;

namespace Bonbon.Proton.Drive.FileSystem;

/// <summary>
/// Exposes the <c>filesystem</c> commands of the Proton Drive command line interface.
/// </summary>
/// <remarks>
/// All remote paths use POSIX semantics and are independent of the host operating system.
/// Local paths are normalized to absolute paths before they are passed to the command line interface,
/// so relative paths are resolved against the configured working directory.
/// </remarks>
[PublicAPI]
public sealed class ProtonDriveFileSystem
{
    private const string CommandName = "filesystem";

    private readonly ProtonDriveCommandRunner _runner;

    internal ProtonDriveFileSystem(ProtonDriveCommandRunner runner)
    {
        _runner = runner;
    }

    /// <summary>
    /// Lists the top level sections of Proton Drive.
    /// </summary>
    /// <param name="cancellationToken">The token that cancels the operation.</param>
    /// <returns>The available top level sections.</returns>
    /// <exception cref="ProtonCliNotAuthenticatedException">No authenticated session is available.</exception>
    public Task<IReadOnlyList<DriveSection>> ListSectionsAsync(CancellationToken cancellationToken = default)
    {
        return _runner.ExecuteJsonListAsync<DriveSection>(
            [CommandName, "list"],
            [ProtonRemotePath.Root.Value],
            cancellationToken);
    }

    /// <summary>
    /// Lists the child nodes of the specified remote path.
    /// </summary>
    /// <param name="path">The remote path to list. Must not be the virtual root.</param>
    /// <param name="type">The optional node type to filter by.</param>
    /// <param name="cancellationToken">The token that cancels the operation.</param>
    /// <returns>The child nodes of the specified remote path.</returns>
    /// <exception cref="ArgumentException">The path is the virtual root or the type filter is not supported.</exception>
    /// <exception cref="ProtonCliNotAuthenticatedException">No authenticated session is available.</exception>
    public Task<IReadOnlyList<DriveNode>> ListAsync(ProtonRemotePath path, DriveNodeType? type = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(path);

        if (path.IsRoot)
        {
            throw new ArgumentException("Use ListSectionsAsync to list the top level sections of Proton Drive.", nameof(path));
        }

        var arguments = new List<string> { CommandName, "list" };

        if (type is { } nodeType)
        {
            arguments.Add("--type");
            arguments.Add(DriveNodeTypeValues.ToJson(nodeType));
        }

        return _runner.ExecuteJsonListAsync<DriveNode>(arguments, [path.Value], cancellationToken);
    }

    /// <summary>
    /// Gets the full metadata of a single node, including the latest revision details.
    /// </summary>
    /// <param name="path">The remote path of the node.</param>
    /// <param name="cancellationToken">The token that cancels the operation.</param>
    /// <returns>The metadata of the node.</returns>
    /// <exception cref="ProtonCliNotAuthenticatedException">No authenticated session is available.</exception>
    public Task<DriveNode> GetNodeAsync(ProtonRemotePath path, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(path);

        return _runner.ExecuteJsonAsync<DriveNode>([CommandName, "info"], [path.Value], cancellationToken);
    }

    /// <summary>
    /// Calculates the size of a node, including all active and trashed descendants.
    /// </summary>
    /// <param name="path">The remote path of the node.</param>
    /// <param name="cancellationToken">The token that cancels the operation.</param>
    /// <returns>The calculated size of the node.</returns>
    /// <exception cref="ProtonCliNotAuthenticatedException">No authenticated session is available.</exception>
    public Task<DriveSize> CalculateSizeAsync(ProtonRemotePath path, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(path);

        return _runner.ExecuteJsonAsync<DriveSize>([CommandName, "size"], [path.Value], cancellationToken);
    }

    /// <summary>
    /// Creates a folder below the specified remote parent path.
    /// </summary>
    /// <param name="parentPath">The remote path of the parent folder.</param>
    /// <param name="name">The name of the new folder. Must not contain a forward slash.</param>
    /// <param name="cancellationToken">The token that cancels the operation.</param>
    /// <returns>The remote path of the created folder.</returns>
    /// <exception cref="ArgumentException">The name is empty or contains a forward slash.</exception>
    /// <exception cref="ProtonCliNotAuthenticatedException">No authenticated session is available.</exception>
    public async Task<ProtonRemotePath> CreateFolderAsync(ProtonRemotePath parentPath, string name, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(parentPath);
        DriveNameValidator.ValidateNodeName(name, nameof(name));

        await _runner
            .ExecuteAsync([CommandName, "create-folder"], [parentPath.Value, name], useJson: false, cancellationToken)
            .ConfigureAwait(false);

        return parentPath.Combine(name);
    }

    /// <summary>
    /// Uploads local files and folders to the specified remote parent path.
    /// </summary>
    /// <param name="localPaths">The local files and folders to upload.</param>
    /// <param name="parentPath">The remote path of the target folder.</param>
    /// <param name="options">The optional upload options.</param>
    /// <param name="cancellationToken">The token that cancels the operation.</param>
    /// <returns>A task that completes when the upload finished.</returns>
    /// <exception cref="ArgumentException">No local path was passed.</exception>
    /// <exception cref="ProtonCliNotAuthenticatedException">No authenticated session is available.</exception>
    public async Task UploadAsync(
        IReadOnlyList<string> localPaths,
        ProtonRemotePath parentPath,
        DriveUploadOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(localPaths);
        ArgumentNullException.ThrowIfNull(parentPath);

        if (localPaths.Count == 0)
        {
            throw new ArgumentException("At least one local path is required.", nameof(localPaths));
        }

        var effectiveOptions = options ?? new DriveUploadOptions();

        var arguments = new List<string>
        {
            CommandName,
            "upload",
            "--file-conflict-strategy",
            effectiveOptions.FileConflictStrategy.ToCliValue(),
            "--folder-conflict-strategy",
            effectiveOptions.FolderConflictStrategy.ToCliValue(),
        };

        if (effectiveOptions.SkipThumbnails)
        {
            arguments.Add("--skip-thumbnails");
        }

        var positionalArguments = new List<string>(localPaths.Count + 1);

        foreach (var localPath in localPaths)
        {
            positionalArguments.Add(LocalPathNormalizer.Normalize(localPath, _runner.WorkingDirectory));
        }

        positionalArguments.Add(parentPath.Value);

        await _runner.ExecuteAsync(arguments, positionalArguments, useJson: false, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Downloads remote files and folders into the specified local folder.
    /// </summary>
    /// <param name="paths">The remote paths to download.</param>
    /// <param name="localFolder">The local folder that receives the downloads.</param>
    /// <param name="options">The optional download options.</param>
    /// <param name="cancellationToken">The token that cancels the operation.</param>
    /// <returns>A task that completes when the download finished.</returns>
    /// <exception cref="ArgumentException">No remote path was passed.</exception>
    /// <exception cref="ProtonCliNotAuthenticatedException">No authenticated session is available.</exception>
    public async Task DownloadAsync(
        IReadOnlyList<ProtonRemotePath> paths,
        string localFolder,
        DriveDownloadOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(paths);
        RequireRemotePaths(paths, nameof(paths));
        ArgumentException.ThrowIfNullOrWhiteSpace(localFolder);

        var effectiveOptions = options ?? new DriveDownloadOptions();

        var arguments = new List<string>
        {
            CommandName,
            "download",
            "--file-conflict-strategy",
            effectiveOptions.FileConflictStrategy.ToCliValue(),
            "--folder-conflict-strategy",
            effectiveOptions.FolderConflictStrategy.ToCliValue(),
        };

        var positionalArguments = new List<string>(paths.Count + 1);
        AddRemotePaths(positionalArguments, paths);
        positionalArguments.Add(LocalPathNormalizer.Normalize(localFolder, _runner.WorkingDirectory));

        await _runner.ExecuteAsync(arguments, positionalArguments, useJson: false, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Renames a node in place without moving it to a different folder.
    /// </summary>
    /// <param name="path">The remote path of the node.</param>
    /// <param name="newName">The new node name. Must not contain a forward slash.</param>
    /// <param name="cancellationToken">The token that cancels the operation.</param>
    /// <returns>A task that completes when the node was renamed.</returns>
    /// <exception cref="ArgumentException">The name is empty or contains a forward slash.</exception>
    /// <exception cref="ProtonCliNotAuthenticatedException">No authenticated session is available.</exception>
    public async Task RenameAsync(ProtonRemotePath path, string newName, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(path);
        DriveNameValidator.ValidateNodeName(newName, nameof(newName));

        await _runner
            .ExecuteAsync([CommandName, "rename"], [path.Value, newName], useJson: false, cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Copies files and folders to another remote parent path.
    /// </summary>
    /// <remarks>Copying is supported across My files, devices and shared folders.</remarks>
    /// <param name="sourcePaths">The remote paths to copy.</param>
    /// <param name="targetParentPath">The remote path of the target folder.</param>
    /// <param name="newName">The optional name of the copied node. Must not contain a forward slash.</param>
    /// <param name="cancellationToken">The token that cancels the operation.</param>
    /// <returns>A task that completes when the nodes were copied.</returns>
    /// <exception cref="ArgumentException">No source path was passed or the name contains a forward slash.</exception>
    /// <exception cref="ProtonCliNotAuthenticatedException">No authenticated session is available.</exception>
    public async Task CopyAsync(
        IReadOnlyList<ProtonRemotePath> sourcePaths,
        ProtonRemotePath targetParentPath,
        string? newName = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(sourcePaths);
        ArgumentNullException.ThrowIfNull(targetParentPath);
        RequireRemotePaths(sourcePaths, nameof(sourcePaths));

        var arguments = new List<string> { CommandName, "copy" };

        if (newName is not null)
        {
            DriveNameValidator.ValidateNodeName(newName, nameof(newName));
            arguments.Add("--name");
            arguments.Add(newName);
        }

        var positionalArguments = new List<string>(sourcePaths.Count + 1);
        AddRemotePaths(positionalArguments, sourcePaths);
        positionalArguments.Add(targetParentPath.Value);

        await _runner.ExecuteAsync(arguments, positionalArguments, useJson: false, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Moves files and folders to another remote parent path.
    /// </summary>
    /// <remarks>Use <see cref="CopyAsync"/> to transfer nodes to a different user.</remarks>
    /// <param name="sourcePaths">The remote paths to move.</param>
    /// <param name="targetParentPath">The remote path of the target folder.</param>
    /// <param name="cancellationToken">The token that cancels the operation.</param>
    /// <returns>A task that completes when the nodes were moved.</returns>
    /// <exception cref="ArgumentException">No source path was passed.</exception>
    /// <exception cref="ProtonCliNotAuthenticatedException">No authenticated session is available.</exception>
    public async Task MoveAsync(
        IReadOnlyList<ProtonRemotePath> sourcePaths,
        ProtonRemotePath targetParentPath,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(sourcePaths);
        ArgumentNullException.ThrowIfNull(targetParentPath);
        RequireRemotePaths(sourcePaths, nameof(sourcePaths));

        var positionalArguments = new List<string>(sourcePaths.Count + 1);
        AddRemotePaths(positionalArguments, sourcePaths);
        positionalArguments.Add(targetParentPath.Value);

        await _runner
            .ExecuteAsync([CommandName, "move"], positionalArguments, useJson: false, cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Moves nodes to the trash.
    /// </summary>
    /// <param name="paths">The remote paths to trash.</param>
    /// <param name="cancellationToken">The token that cancels the operation.</param>
    /// <returns>A task that completes when the nodes were trashed.</returns>
    /// <exception cref="ArgumentException">No remote path was passed.</exception>
    /// <exception cref="ProtonCliNotAuthenticatedException">No authenticated session is available.</exception>
    public Task TrashAsync(IReadOnlyList<ProtonRemotePath> paths, CancellationToken cancellationToken = default)
    {
        return ExecutePathCommandAsync("trash", paths, cancellationToken);
    }

    /// <summary>
    /// Restores trashed nodes.
    /// </summary>
    /// <param name="paths">The remote paths to restore.</param>
    /// <param name="cancellationToken">The token that cancels the operation.</param>
    /// <returns>A task that completes when the nodes were restored.</returns>
    /// <exception cref="ArgumentException">No remote path was passed.</exception>
    /// <exception cref="ProtonCliNotAuthenticatedException">No authenticated session is available.</exception>
    public Task RestoreAsync(IReadOnlyList<ProtonRemotePath> paths, CancellationToken cancellationToken = default)
    {
        return ExecutePathCommandAsync("restore", paths, cancellationToken);
    }

    /// <summary>
    /// Permanently deletes trashed nodes.
    /// </summary>
    /// <param name="paths">The remote paths to delete permanently.</param>
    /// <param name="cancellationToken">The token that cancels the operation.</param>
    /// <returns>A task that completes when the nodes were deleted.</returns>
    /// <exception cref="ArgumentException">No remote path was passed.</exception>
    /// <exception cref="ProtonCliNotAuthenticatedException">No authenticated session is available.</exception>
    public Task DeleteAsync(IReadOnlyList<ProtonRemotePath> paths, CancellationToken cancellationToken = default)
    {
        return ExecutePathCommandAsync("delete", paths, cancellationToken);
    }

    /// <summary>
    /// Permanently deletes all items in the trash.
    /// </summary>
    /// <remarks>The operation is executed asynchronously by Proton Drive.</remarks>
    /// <param name="cancellationToken">The token that cancels the operation.</param>
    /// <returns>A task that completes when the trash was emptied.</returns>
    /// <exception cref="ProtonCliNotAuthenticatedException">No authenticated session is available.</exception>
    public async Task EmptyTrashAsync(CancellationToken cancellationToken = default)
    {
        await _runner.ExecuteAsync([CommandName, "empty-trash"], [], useJson: false, cancellationToken).ConfigureAwait(false);
    }

    private async Task ExecutePathCommandAsync(string command, IReadOnlyList<ProtonRemotePath> paths, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(paths);
        RequireRemotePaths(paths, nameof(paths));

        var positionalArguments = new List<string>(paths.Count);
        AddRemotePaths(positionalArguments, paths);

        await _runner.ExecuteAsync([CommandName, command], positionalArguments, useJson: false, cancellationToken).ConfigureAwait(false);
    }

    private static void RequireRemotePaths(IReadOnlyList<ProtonRemotePath> paths, string parameterName)
    {
        if (paths.Count == 0)
        {
            throw new ArgumentException("At least one remote path is required.", parameterName);
        }
    }

    private static void AddRemotePaths(List<string> target, IReadOnlyList<ProtonRemotePath> paths)
    {
        foreach (var path in paths)
        {
            ArgumentNullException.ThrowIfNull(path);
            target.Add(path.Value);
        }
    }
}
