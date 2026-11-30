using Bonbon.Proton.Drive.FileSystem;
using Bonbon.Proton.Drive.Models;
using Bonbon.Proton.Drive.Tests.Infrastructure;

namespace Bonbon.Proton.Drive.Tests.FileSystem;

public sealed class ProtonDriveFileSystemTests
{
    [Fact]
    public async Task ListSectionsAsync_SendsListCommandForRoot()
    {
        var runner = new FakeProtonProcessRunner().Respond(standardOutput: DriveJsonFixtures.Sections);
        var client = DriveTestClient.Create(runner);

        var sections = await client.FileSystem.ListSectionsAsync(CancellationToken.None);

        runner.SingleInvocation().HasArguments("filesystem", "list", "--json", "--", "/");
        Assert.Equal(4, sections.Count);
        Assert.Equal("/my-files", sections[0].Path);
        Assert.Equal("/shared-with-me", sections[3].Path);
    }

    [Fact]
    public async Task ListAsync_SendsTypeFilterAndPath()
    {
        var runner = new FakeProtonProcessRunner().Respond(standardOutput: $"[{DriveJsonFixtures.FolderNode}]");
        var client = DriveTestClient.Create(runner);

        var nodes = await client.FileSystem.ListAsync(ProtonRemotePath.MyFiles, DriveNodeType.Folder, CancellationToken.None);

        runner.SingleInvocation().HasArguments("filesystem", "list", "--type", "folder", "--json", "--", "/my-files");
        Assert.Single(nodes);
        Assert.True(nodes[0].IsFolder);
    }

    [Fact]
    public async Task ListAsync_WithoutTypeFilter_OmitsTypeOption()
    {
        var runner = new FakeProtonProcessRunner().Respond(standardOutput: "[]");
        var client = DriveTestClient.Create(runner);

        var nodes = await client.FileSystem.ListAsync(ProtonRemotePath.MyFiles, cancellationToken: CancellationToken.None);

        runner.SingleInvocation().HasArguments("filesystem", "list", "--json", "--", "/my-files");
        Assert.Empty(nodes);
    }

    [Fact]
    public async Task ListAsync_EmptyOutput_ReturnsEmptyList()
    {
        var runner = new FakeProtonProcessRunner().Respond(standardOutput: "  \n");
        var client = DriveTestClient.Create(runner);

        var nodes = await client.FileSystem.ListAsync(ProtonRemotePath.MyFiles, cancellationToken: CancellationToken.None);

        Assert.Empty(nodes);
    }

    [Fact]
    public async Task ListAsync_RootPath_Throws()
    {
        var runner = new FakeProtonProcessRunner();
        var client = DriveTestClient.Create(runner);

        await Assert.ThrowsAsync<ArgumentException>(
            () => client.FileSystem.ListAsync(ProtonRemotePath.Root, cancellationToken: CancellationToken.None));

        Assert.Empty(runner.Invocations);
    }

    [Fact]
    public async Task ListAsync_UnknownTypeFilter_Throws()
    {
        var runner = new FakeProtonProcessRunner();
        var client = DriveTestClient.Create(runner);

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(
            () => client.FileSystem.ListAsync(ProtonRemotePath.MyFiles, DriveNodeType.Unknown, CancellationToken.None));

        Assert.Empty(runner.Invocations);
    }

    [Fact]
    public async Task GetNodeAsync_ParsesFileMetadata()
    {
        var runner = new FakeProtonProcessRunner().Respond(standardOutput: DriveJsonFixtures.FileNode);
        var client = DriveTestClient.Create(runner);

        var node = await client.FileSystem.GetNodeAsync(ProtonRemotePath.MyFiles.Combine("report.txt"), CancellationToken.None);

        runner.SingleInvocation().HasArguments("filesystem", "info", "--json", "--", @"/my-files/report.txt");
        Assert.Equal("file-uid", node.Uid);
        Assert.Equal("parent-uid", node.ParentUid);
        Assert.Equal("report.txt", node.NameValue);
        Assert.Equal(DriveNodeType.File, node.Type);
        Assert.False(node.IsFolder);
        Assert.False(node.IsShared);
        Assert.Equal("text/plain", node.MediaType);
        Assert.Equal(1024L, node.TotalStorageSize);
        Assert.Equal(new DateTimeOffset(2026, 2, 24, 19, 24, 32, TimeSpan.Zero), node.CreationTime);
        Assert.Equal("user@example.com", node.OwnedBy?.Email);
        Assert.Equal("admin", node.DirectRole);
        Assert.Equal("scope-uid", node.TreeEventScopeId);
        Assert.NotNull(node.ActiveRevision);
        Assert.Equal("revision-uid", node.ActiveRevision.Uid);
        Assert.Equal("active", node.ActiveRevision.State);
        Assert.False(node.ActiveRevision.ClaimedDigests?.Sha1Verified);
    }

    [Fact]
    public async Task GetNodeAsync_ParsesFolderMetadata()
    {
        var runner = new FakeProtonProcessRunner().Respond(standardOutput: DriveJsonFixtures.FolderNode);
        var client = DriveTestClient.Create(runner);

        var node = await client.FileSystem.GetNodeAsync(ProtonRemotePath.MyFiles.Combine("Documents"), CancellationToken.None);

        Assert.Equal(DriveNodeType.Folder, node.Type);
        Assert.True(node.IsFolder);
        Assert.True(node.IsShared);
        Assert.NotNull(node.Folder);
        Assert.False(node.Folder.IsImported);
    }

    [Fact]
    public async Task GetNodeAsync_UndecryptableName_ReturnsNullName()
    {
        var runner = new FakeProtonProcessRunner().Respond(standardOutput: DriveJsonFixtures.UndecryptableNameNode);
        var client = DriveTestClient.Create(runner);

        var node = await client.FileSystem.GetNodeAsync(new ProtonRemotePath("/my-files/unknown"), CancellationToken.None);

        Assert.Null(node.NameValue);
        Assert.NotNull(node.Name);
        Assert.False(node.Name.Ok);
        Assert.Null(node.Name.Text);
    }

    [Fact]
    public async Task GetNodeAsync_UnknownNodeType_ReturnsUnknown()
    {
        const string json = """{ "uid": "uid", "type": "hologram" }""";
        var runner = new FakeProtonProcessRunner().Respond(standardOutput: json);
        var client = DriveTestClient.Create(runner);

        var node = await client.FileSystem.GetNodeAsync(new ProtonRemotePath("/my-files/x"), CancellationToken.None);

        Assert.Equal(DriveNodeType.Unknown, node.Type);
    }

    [Fact]
    public async Task CalculateSizeAsync_ParsesSize()
    {
        var runner = new FakeProtonProcessRunner().Respond(standardOutput: DriveJsonFixtures.Size);
        var client = DriveTestClient.Create(runner);

        var size = await client.FileSystem.CalculateSizeAsync(ProtonRemotePath.MyFiles, CancellationToken.None);

        runner.SingleInvocation().HasArguments("filesystem", "size", "--json", "--", "/my-files");
        Assert.Equal(443728763L, size.Size);
        Assert.Equal(19, size.NumberOfDescendants);
    }

    [Fact]
    public async Task CreateFolderAsync_ReturnsCreatedRemotePath()
    {
        var runner = new FakeProtonProcessRunner();
        var client = DriveTestClient.Create(runner);

        var createdPath = await client.FileSystem.CreateFolderAsync(ProtonRemotePath.MyFiles, "Backups", CancellationToken.None);

        runner.SingleInvocation().HasArguments("filesystem", "create-folder", "--", "/my-files", "Backups");
        Assert.Equal("/my-files/Backups", createdPath.Value);
    }

    [Fact]
    public async Task CreateFolderAsync_RejectsFolderNameWithSlash()
    {
        var runner = new FakeProtonProcessRunner();
        var client = DriveTestClient.Create(runner);

        await Assert.ThrowsAsync<ArgumentException>(
            () => client.FileSystem.CreateFolderAsync(ProtonRemotePath.MyFiles, "invalid/name", CancellationToken.None));

        Assert.Empty(runner.Invocations);
    }

    [Fact]
    public async Task UploadAsync_SendsDefaultConflictStrategies()
    {
        var runner = new FakeProtonProcessRunner();
        var client = DriveTestClient.Create(runner);
        var localFile = Path.Combine(Path.GetTempPath(), "bonbon-upload.txt");

        await client.FileSystem.UploadAsync([localFile], ProtonRemotePath.MyFiles, cancellationToken: CancellationToken.None);

        runner.SingleInvocation().HasArguments(
            "filesystem",
            "upload",
            "--file-conflict-strategy",
            "rename",
            "--folder-conflict-strategy",
            "rename",
            "--",
            localFile,
            "/my-files");
    }

    [Fact]
    public async Task UploadAsync_SendsConfiguredStrategiesAndSkipThumbnails()
    {
        var runner = new FakeProtonProcessRunner();
        var client = DriveTestClient.Create(runner);
        var localFile = Path.Combine(Path.GetTempPath(), "bonbon-upload.txt");
        var options = new DriveUploadOptions
        {
            FileConflictStrategy = DriveUploadFileConflictStrategy.CreateNewRevision,
            FolderConflictStrategy = DriveUploadFolderConflictStrategy.Merge,
            SkipThumbnails = true,
        };

        await client.FileSystem.UploadAsync([localFile], ProtonRemotePath.MyFiles, options, CancellationToken.None);

        runner.SingleInvocation().HasArguments(
            "filesystem",
            "upload",
            "--file-conflict-strategy",
            "create-new-revision",
            "--folder-conflict-strategy",
            "merge",
            "--skip-thumbnails",
            "--",
            localFile,
            "/my-files");
    }

    [Fact]
    public async Task UploadAsync_ResolvesRelativeLocalPaths()
    {
        var runner = new FakeProtonProcessRunner();
        var workingDirectory = Path.GetTempPath();
        var client = DriveTestClient.Create(runner, options => options with { WorkingDirectory = workingDirectory });

        await client.FileSystem.UploadAsync(["relative.txt"], ProtonRemotePath.MyFiles, cancellationToken: CancellationToken.None);

        Assert.Equal(Path.Combine(workingDirectory, "relative.txt"), runner.SingleInvocation().Arguments[7]);
    }

    [Fact]
    public async Task UploadAsync_WithoutLocalPaths_Throws()
    {
        var runner = new FakeProtonProcessRunner();
        var client = DriveTestClient.Create(runner);

        await Assert.ThrowsAsync<ArgumentException>(
            () => client.FileSystem.UploadAsync([], ProtonRemotePath.MyFiles, cancellationToken: CancellationToken.None));

        Assert.Empty(runner.Invocations);
    }

    [Fact]
    public async Task DownloadAsync_SendsStrategiesPathsAndTargetFolder()
    {
        var runner = new FakeProtonProcessRunner();
        var client = DriveTestClient.Create(runner);
        var targetFolder = Path.Combine(Path.GetTempPath(), "bonbon-download");
        var options = new DriveDownloadOptions
        {
            FileConflictStrategy = DriveDownloadFileConflictStrategy.Skip,
            FolderConflictStrategy = DriveDownloadFolderConflictStrategy.Rename,
        };

        await client.FileSystem.DownloadAsync(
            [ProtonRemotePath.MyFiles.Combine("a.txt"), ProtonRemotePath.MyFiles.Combine("b.txt")],
            targetFolder,
            options,
            CancellationToken.None);

        runner.SingleInvocation().HasArguments(
            "filesystem",
            "download",
            "--file-conflict-strategy",
            "skip",
            "--folder-conflict-strategy",
            "rename",
            "--",
            "/my-files/a.txt",
            "/my-files/b.txt",
            targetFolder);
    }

    [Fact]
    public async Task DownloadAsync_WithoutRemotePaths_Throws()
    {
        var runner = new FakeProtonProcessRunner();
        var client = DriveTestClient.Create(runner);

        await Assert.ThrowsAsync<ArgumentException>(
            () => client.FileSystem.DownloadAsync([], Path.GetTempPath(), cancellationToken: CancellationToken.None));

        Assert.Empty(runner.Invocations);
    }

    [Fact]
    public async Task RenameAsync_SendsPathAndName()
    {
        var runner = new FakeProtonProcessRunner();
        var client = DriveTestClient.Create(runner);

        await client.FileSystem.RenameAsync(ProtonRemotePath.MyFiles.Combine("old.txt"), "new.txt", CancellationToken.None);

        runner.SingleInvocation().HasArguments("filesystem", "rename", "--", "/my-files/old.txt", "new.txt");
    }

    [Fact]
    public async Task RenameAsync_RejectsInvalidName()
    {
        var runner = new FakeProtonProcessRunner();
        var client = DriveTestClient.Create(runner);

        await Assert.ThrowsAsync<ArgumentException>(
            () => client.FileSystem.RenameAsync(ProtonRemotePath.MyFiles.Combine("old.txt"), "new/name.txt", CancellationToken.None));

        Assert.Empty(runner.Invocations);
    }

    [Fact]
    public async Task CopyAsync_WithNewName_SendsNameOption()
    {
        var runner = new FakeProtonProcessRunner();
        var client = DriveTestClient.Create(runner);

        await client.FileSystem.CopyAsync(
            [ProtonRemotePath.MyFiles.Combine("a.txt")],
            ProtonRemotePath.MyFiles.Combine("target"),
            "copy.txt",
            CancellationToken.None);

        runner.SingleInvocation().HasArguments("filesystem", "copy", "--name", "copy.txt", "--", "/my-files/a.txt", "/my-files/target");
    }

    [Fact]
    public async Task CopyAsync_WithoutNewName_OmitsNameOption()
    {
        var runner = new FakeProtonProcessRunner();
        var client = DriveTestClient.Create(runner);

        await client.FileSystem.CopyAsync(
            [ProtonRemotePath.MyFiles.Combine("a.txt"), ProtonRemotePath.MyFiles.Combine("b.txt")],
            ProtonRemotePath.Devices.Combine("laptop"),
            cancellationToken: CancellationToken.None);

        runner.SingleInvocation().HasArguments(
            "filesystem",
            "copy",
            "--",
            "/my-files/a.txt",
            "/my-files/b.txt",
            "/devices/laptop");
    }

    [Fact]
    public async Task MoveAsync_SendsAllSourcesAndTarget()
    {
        var runner = new FakeProtonProcessRunner();
        var client = DriveTestClient.Create(runner);

        await client.FileSystem.MoveAsync(
            [ProtonRemotePath.MyFiles.Combine("a.txt")],
            ProtonRemotePath.MyFiles.Combine("archive"),
            CancellationToken.None);

        runner.SingleInvocation().HasArguments("filesystem", "move", "--", "/my-files/a.txt", "/my-files/archive");
    }

    [Theory]
    [InlineData("trash")]
    [InlineData("restore")]
    [InlineData("delete")]
    public async Task DestructiveCommands_SendAllPaths(string command)
    {
        var runner = new FakeProtonProcessRunner();
        var client = DriveTestClient.Create(runner);
        ProtonRemotePath[] paths = [ProtonRemotePath.Trash.Combine("a.txt"), ProtonRemotePath.Trash.Combine("b.txt")];

        Task operation = command switch
        {
            "trash" => client.FileSystem.TrashAsync(paths, CancellationToken.None),
            "restore" => client.FileSystem.RestoreAsync(paths, CancellationToken.None),
            "delete" => client.FileSystem.DeleteAsync(paths, CancellationToken.None),
            _ => throw new ArgumentOutOfRangeException(nameof(command)),
        };

        await operation;

        runner.SingleInvocation().HasArguments("filesystem", command, "--", "/trash/a.txt", "/trash/b.txt");
    }

    [Fact]
    public async Task TrashAsync_WithoutPaths_Throws()
    {
        var runner = new FakeProtonProcessRunner();
        var client = DriveTestClient.Create(runner);

        await Assert.ThrowsAsync<ArgumentException>(() => client.FileSystem.TrashAsync([], CancellationToken.None));

        Assert.Empty(runner.Invocations);
    }

    [Fact]
    public async Task EmptyTrashAsync_SendsEmptyTrashCommand()
    {
        var runner = new FakeProtonProcessRunner();
        var client = DriveTestClient.Create(runner);

        await client.FileSystem.EmptyTrashAsync(CancellationToken.None);

        runner.SingleInvocation().HasArguments("filesystem", "empty-trash");
    }

    [Fact]
    public async Task Command_WithNonZeroExitCode_Throws()
    {
        var runner = new FakeProtonProcessRunner().Respond(exitCode: 2, standardError: "Something went wrong");
        var client = DriveTestClient.Create(runner);

        var exception = await Assert.ThrowsAsync<ProtonCliExecutionException>(
            () => client.FileSystem.EmptyTrashAsync(CancellationToken.None));

        Assert.Equal(2, exception.ExitCode);
        Assert.Equal("Something went wrong", exception.StandardError.Trim());
    }

    [Theory]
    [InlineData("You need to login first", typeof(ProtonCliNotAuthenticatedException))]
    [InlineData("Command not found: frobnicate", typeof(ProtonCliUsageException))]
    [InlineData("Expected 1 arguments, got 0", typeof(ProtonCliUsageException))]
    [InlineData("Network unreachable", typeof(ProtonCliExecutionException))]
    public async Task Command_WithFailingExitCode_MapsErrorType(string standardError, Type expectedType)
    {
        var runner = new FakeProtonProcessRunner().Respond(exitCode: 1, standardError: standardError);
        var client = DriveTestClient.Create(runner);

        var exception = await Assert.ThrowsAnyAsync<ProtonCliExecutionException>(
            () => client.FileSystem.EmptyTrashAsync(CancellationToken.None));

        Assert.IsType(expectedType, exception);
    }

    [Fact]
    public async Task GetNodeAsync_WithMalformedJson_ThrowsParseException()
    {
        var runner = new FakeProtonProcessRunner().Respond(standardOutput: "{ not json");
        var client = DriveTestClient.Create(runner);

        var exception = await Assert.ThrowsAsync<ProtonOutputParseException>(
            () => client.FileSystem.GetNodeAsync(ProtonRemotePath.MyFiles, CancellationToken.None));

        Assert.Equal("{ not json", exception.Output);
    }

    [Fact]
    public async Task GetNodeAsync_WithEmptyOutput_ThrowsParseException()
    {
        var runner = new FakeProtonProcessRunner().Respond(standardOutput: string.Empty);
        var client = DriveTestClient.Create(runner);

        await Assert.ThrowsAsync<ProtonOutputParseException>(
            () => client.FileSystem.GetNodeAsync(ProtonRemotePath.MyFiles, CancellationToken.None));
    }

    [Fact]
    public async Task Command_UsesConfiguredExecutableAndVerboseFlag()
    {
        var runner = new FakeProtonProcessRunner();
        var client = DriveTestClient.Create(runner, options => options with { Verbose = true });

        await client.FileSystem.EmptyTrashAsync(CancellationToken.None);

        var invocation = runner.SingleInvocation();
        Assert.Equal(Environment.ProcessPath, invocation.ExecutablePath);
        invocation.HasArguments("filesystem", "empty-trash", "--verbose");
    }

    [Fact]
    public async Task Command_CanceledToken_ThrowsOperationCanceledException()
    {
        var runner = new FakeProtonProcessRunner();
        var client = DriveTestClient.Create(runner);
        using var cancellationSource = new CancellationTokenSource();
        await cancellationSource.CancelAsync();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => client.FileSystem.EmptyTrashAsync(cancellationSource.Token));
    }
}
