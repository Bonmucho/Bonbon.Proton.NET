using System.Text.Json;
using System.Text.Json.Serialization;
using Bonbon.Proton.Drive.Models;

namespace Bonbon.Proton.Drive.Json;

[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    AllowTrailingCommas = true,
    ReadCommentHandling = JsonCommentHandling.Skip,
    UseStringEnumConverter = false)]
[JsonSerializable(typeof(DriveNode))]
[JsonSerializable(typeof(DriveSection))]
[JsonSerializable(typeof(DriveSize))]
[JsonSerializable(typeof(List<DriveNode>))]
[JsonSerializable(typeof(List<DriveSection>))]
internal sealed partial class ProtonDriveJsonContext : JsonSerializerContext;
