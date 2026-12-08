using global::System.Text.Json.Serialization;
using SchematicHQ.Client.Core;

namespace SchematicHQ.Client;

[Serializable]
public record SetCompanyParentRequestBody
{
    /// <summary>
    /// The ID of the parent company (starts with comp_). Send this or parent_keys.
    /// </summary>
    [JsonPropertyName("parent_company_id")]
    public string? ParentCompanyId { get; set; }

    /// <summary>
    /// Keys that identify the parent company. Send this or parent_company_id.
    /// </summary>
    [JsonPropertyName("parent_keys")]
    public Dictionary<string, string>? ParentKeys { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
