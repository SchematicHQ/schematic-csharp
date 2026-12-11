using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using SchematicHQ.Client.Core;

namespace SchematicHQ.Client;

[Serializable]
public record NextTermFailureResponseData : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// What Stripe said when the next term was last tried, if it was.
    /// </summary>
    [JsonPropertyName("error_message")]
    public string? ErrorMessage { get; set; }

    /// <summary>
    /// The next term's migration. Retry with its retry-next-term endpoint before the start, cancel it with its cancel endpoint, and after the start reopen its version as a draft with its reopen-next-term endpoint.
    /// </summary>
    [JsonPropertyName("migration_id")]
    public required string MigrationId { get; set; }

    /// <summary>
    /// The custom plan the next term belongs to. The company may have left it if the current term ended.
    /// </summary>
    [JsonPropertyName("plan_id")]
    public required string PlanId { get; set; }

    /// <summary>
    /// True once the start has passed. The subscription renewed or ended on the current term, and the next term can't be retried.
    /// </summary>
    [JsonPropertyName("started")]
    public required bool Started { get; set; }

    [JsonPropertyName("starts_at")]
    public DateTime? StartsAt { get; set; }

    [JsonPropertyName("to_plan_version_id")]
    public required string ToPlanVersionId { get; set; }

    [JsonIgnore]
    public ReadOnlyAdditionalProperties AdditionalProperties { get; private set; } = new();

    void IJsonOnDeserialized.OnDeserialized() =>
        AdditionalProperties.CopyFromExtensionData(_extensionData);

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
