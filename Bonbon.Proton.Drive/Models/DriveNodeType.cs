using System.Text.Json.Serialization;
using Bonbon.Proton.Drive.Json;
using JetBrains.Annotations;

namespace Bonbon.Proton.Drive.Models;

/// <summary>
/// Describes the kind of a Proton Drive node.
/// </summary>
[PublicAPI]
[JsonConverter(typeof(DriveNodeTypeJsonConverter))]
public enum DriveNodeType
{
    /// <summary>The node type was not reported or is not known to this library.</summary>
    Unknown,

    /// <summary>A regular file.</summary>
    File,

    /// <summary>A folder.</summary>
    Folder,

    /// <summary>An album.</summary>
    Album,

    /// <summary>A photo.</summary>
    Photo,
}
