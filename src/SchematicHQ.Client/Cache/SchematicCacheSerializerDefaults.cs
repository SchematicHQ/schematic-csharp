using System.Text.Json;
using SchematicHQ.Client.Datastream;

namespace SchematicHQ.Client.Cache;

public static class SchematicCacheSerializerDefaults
{
    public static readonly JsonSerializerOptions Options = new JsonSerializerOptions
    {
        WriteIndented = false,
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        TypeInfoResolver = CompanyParent.Resolver(),
        Converters =
        {
            new ResilientEnumConverter() // Fallback for all enums
        }
    };
}