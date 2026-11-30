using System.Text.Json;
using System.Text.Json.Serialization;
using Bonbon.Proton.Drive.Internal;
using Bonbon.Proton.Drive.Models;

namespace Bonbon.Proton.Drive.Json;

internal sealed class DriveNodeTypeJsonConverter : JsonConverter<DriveNodeType>
{
    public override DriveNodeType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        return reader.TokenType == JsonTokenType.String
            ? DriveNodeTypeValues.FromJson(reader.GetString())
            : DriveNodeType.Unknown;
    }

    public override void Write(Utf8JsonWriter writer, DriveNodeType value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(DriveNodeTypeValues.ToJson(value));
    }
}
