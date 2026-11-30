using JetBrains.Annotations;

namespace Bonbon.Proton.Drive.Models;

/// <summary>
/// Represents a node of the Proton Drive file system, for example a file or a folder.
/// </summary>
[PublicAPI]
public sealed record DriveNode
{
    /// <summary>
    /// Gets the decrypted name of the node, if it is available.
    /// </summary>
    /// <value>The decrypted node name, or <see langword="null"/> when the name cannot be decrypted.</value>
    public string? NameValue => Name?.Text;

    /// <summary>
    /// Gets a value indicating whether the node is a folder.
    /// </summary>
    /// <value><see langword="true"/> when the node is a folder; otherwise, <see langword="false"/>.</value>
    public bool IsFolder => Type == DriveNodeType.Folder;

    /// <summary>
    /// Gets the unique identifier of the node.
    /// </summary>
    /// <value>The node UID.</value>
    public required string Uid { get; init; }

    /// <summary>
    /// Gets the unique identifier of the parent node.
    /// </summary>
    /// <value>The parent node UID.</value>
    public string? ParentUid { get; init; }

    /// <summary>
    /// Gets the name of the node.
    /// </summary>
    /// <value>The possibly undecryptable node name.</value>
    public DriveNodeText? Name { get; init; }

    /// <summary>
    /// Gets the author of the node key.
    /// </summary>
    /// <value>The decrypted key author.</value>
    public DriveNodeText? KeyAuthor { get; init; }

    /// <summary>
    /// Gets the author of the node name.
    /// </summary>
    /// <value>The decrypted name author.</value>
    public DriveNodeText? NameAuthor { get; init; }

    /// <summary>
    /// Gets the direct role of the current user on the node.
    /// </summary>
    /// <value>The role as reported by Proton Drive, for example <c>admin</c>.</value>
    public string? DirectRole { get; init; }

    /// <summary>
    /// Gets the owner of the node.
    /// </summary>
    /// <value>The owner of the node.</value>
    public DriveOwner? OwnedBy { get; init; }

    /// <summary>
    /// Gets the type of the node.
    /// </summary>
    /// <value>The node type, or <see cref="DriveNodeType.Unknown"/> when it is not known.</value>
    public DriveNodeType Type { get; init; }

    /// <summary>
    /// Gets the media type of a file node.
    /// </summary>
    /// <value>The media type, or <see langword="null"/> for non-file nodes.</value>
    public string? MediaType { get; init; }

    /// <summary>
    /// Gets a value indicating whether the node is shared with other users.
    /// </summary>
    /// <value><see langword="true"/> when the node is shared; otherwise, <see langword="false"/>.</value>
    public bool IsShared { get; init; }

    /// <summary>
    /// Gets a value indicating whether the node is shared by a public link.
    /// </summary>
    /// <value><see langword="true"/> when a public link exists; otherwise, <see langword="false"/>.</value>
    public bool IsSharedByUrl { get; init; }

    /// <summary>
    /// Gets the creation time of the node.
    /// </summary>
    /// <value>The creation time of the node.</value>
    public DateTimeOffset? CreationTime { get; init; }

    /// <summary>
    /// Gets the last modification time of the node.
    /// </summary>
    /// <value>The last modification time of the node.</value>
    public DateTimeOffset? ModificationTime { get; init; }

    /// <summary>
    /// Gets the total storage size of the node in bytes, including all revisions.
    /// </summary>
    /// <value>The total storage size in bytes, or <see langword="null"/> when it is not reported.</value>
    public long? TotalStorageSize { get; init; }

    /// <summary>
    /// Gets the folder specific metadata of the node.
    /// </summary>
    /// <value>The folder metadata, or <see langword="null"/> for non-folder nodes.</value>
    public DriveFolder? Folder { get; init; }

    /// <summary>
    /// Gets the active revision of a file node.
    /// </summary>
    /// <value>The active revision, or <see langword="null"/> for non-file nodes.</value>
    public DriveFileRevision? ActiveRevision { get; init; }

    /// <summary>
    /// Gets the identifier of the event scope the node belongs to.
    /// </summary>
    /// <value>The tree event scope UID.</value>
    public string? TreeEventScopeId { get; init; }
}
