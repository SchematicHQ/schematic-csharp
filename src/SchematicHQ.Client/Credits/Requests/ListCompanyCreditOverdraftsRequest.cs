using global::System.Text.Json.Serialization;
using SchematicHQ.Client.Core;

namespace SchematicHQ.Client;

[Serializable]
public record ListCompanyCreditOverdraftsRequest
{
    /// <summary>
    /// The company whose overdraft limits to list.
    /// </summary>
    [JsonIgnore]
    public required string CompanyId { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
