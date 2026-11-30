using Bonbon.Proton.Drive.Models;

namespace Bonbon.Proton.Drive.Internal;

internal static class DriveNodeTypeValues
{
    public static DriveNodeType FromJson(string? value)
    {
        return value switch
        {
            "file" => DriveNodeType.File,
            "folder" => DriveNodeType.Folder,
            "album" => DriveNodeType.Album,
            "photo" => DriveNodeType.Photo,
            _ => DriveNodeType.Unknown,
        };
    }

    public static string ToJson(DriveNodeType type)
    {
        return type switch
        {
            DriveNodeType.File => "file",
            DriveNodeType.Folder => "folder",
            DriveNodeType.Album => "album",
            DriveNodeType.Photo => "photo",
            _ => throw new ArgumentOutOfRangeException(nameof(type), type, "The node type is not supported by the Proton Drive command line interface."),
        };
    }
}
