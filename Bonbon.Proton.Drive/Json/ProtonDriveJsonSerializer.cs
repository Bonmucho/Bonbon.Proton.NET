using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using Bonbon.Proton.Execution;

namespace Bonbon.Proton.Drive.Json;

internal static class ProtonDriveJsonSerializer
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web)
    {
        TypeInfoResolver = ProtonDriveJsonContext.Default,
    };

    public static T Deserialize<T>(ProtonProcessResult result)
        where T : class
    {
        if (string.IsNullOrWhiteSpace(result.StandardOutput))
        {
            throw CreateParseException(result);
        }

        return Deserialize<T>(result.StandardOutput, result.Invocation.CommandLine);
    }

    public static IReadOnlyList<T> DeserializeList<T>(ProtonProcessResult result)
        where T : class
    {
        if (string.IsNullOrWhiteSpace(result.StandardOutput))
        {
            return [];
        }

        return Deserialize<List<T>>(result.StandardOutput, result.Invocation.CommandLine);
    }

    private static T Deserialize<T>(string json, string commandLine)
        where T : class
    {
        try
        {
            return JsonSerializer.Deserialize(json, GetTypeInfo<T>())
                ?? throw new ProtonOutputParseException($"The command '{commandLine}' returned no JSON payload.", commandLine, json);
        }
        catch (JsonException exception)
        {
            throw new ProtonOutputParseException($"The command '{commandLine}' returned malformed JSON: {exception.Message}", commandLine, json, exception);
        }
        catch (NotSupportedException exception)
        {
            throw new ProtonOutputParseException($"The command '{commandLine}' returned an unsupported JSON payload: {exception.Message}", commandLine, json, exception);
        }
    }

    private static JsonTypeInfo<T> GetTypeInfo<T>()
    {
        return (JsonTypeInfo<T>)SerializerOptions.GetTypeInfo(typeof(T));
    }

    private static ProtonOutputParseException CreateParseException(ProtonProcessResult result)
    {
        return new ProtonOutputParseException(
            $"The command '{result.Invocation.CommandLine}' returned no JSON payload.",
            result.Invocation.CommandLine,
            result.StandardOutput);
    }
}
