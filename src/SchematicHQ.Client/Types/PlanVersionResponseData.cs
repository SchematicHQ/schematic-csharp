using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using SchematicHQ.Client.Core;

namespace SchematicHQ.Client;

[Serializable]
public record PlanVersionResponseData : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The version a draft was forked from. A draft forked from a scheduled version edits a custom plan's next term.
    /// </summary>
    [JsonPropertyName("base_version_id")]
    public string? BaseVersionId { get; set; }

    [JsonPropertyName("created_at")]
    public required DateTime CreatedAt { get; set; }

    [JsonPropertyName("description")]
    public required string Description { get; set; }

    [JsonPropertyName("environment_id")]
    public required string EnvironmentId { get; set; }

    [JsonPropertyName("icon")]
    public required PlanIcon Icon { get; set; }

    [JsonPropertyName("id")]
    public required string Id { get; set; }

    [JsonPropertyName("name")]
    public required string Name { get; set; }

    [JsonPropertyName("original_plan_id")]
    public string? OriginalPlanId { get; set; }

    [JsonPropertyName("plan_type")]
    public required PlanType PlanType { get; set; }

    /// <summary>
    /// Where the company moves at term end when renewal_policy is migrate_to_plan. Null for any other policy.
    /// </summary>
    [JsonPropertyName("renewal_destination")]
    public RenewalDestinationResponseData? RenewalDestination { get; set; }

    [JsonPropertyName("renewal_policy")]
    public required RenewalPolicy RenewalPolicy { get; set; }

    /// <summary>
    /// When a scheduled version is published. Null for any other status.
    /// </summary>
    [JsonPropertyName("starts_at")]
    public DateTime? StartsAt { get; set; }

    [JsonPropertyName("status")]
    public required PlanVersionStatus Status { get; set; }

    [JsonPropertyName("updated_at")]
    public required DateTime UpdatedAt { get; set; }

    [JsonPropertyName("version")]
    public required long Version { get; set; }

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
