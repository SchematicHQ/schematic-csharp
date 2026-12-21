using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using SchematicHQ.Client.Core;

namespace SchematicHQ.Client;

[Serializable]
public record ZuoraCreditBundleMapping : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("created_at")]
    public required DateTime CreatedAt { get; set; }

    [JsonPropertyName("credit_bundle_id")]
    public required string CreditBundleId { get; set; }

    [JsonPropertyName("credit_bundle_name")]
    public required string CreditBundleName { get; set; }

    [JsonPropertyName("credit_bundle_quantity")]
    public long? CreditBundleQuantity { get; set; }

    [JsonPropertyName("credit_bundle_status")]
    public required BillingCreditBundleStatus CreditBundleStatus { get; set; }

    [JsonPropertyName("credit_id")]
    public required string CreditId { get; set; }

    [JsonPropertyName("credit_name")]
    public required string CreditName { get; set; }

    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// ID of the Zuora product rate plan the credit bundle is sold as
    /// </summary>
    [JsonPropertyName("rate_plan_id")]
    public required string RatePlanId { get; set; }

    /// <summary>
    /// Name of the rate plan in the Zuora catalog mirrored by Refresh Data
    /// </summary>
    [JsonPropertyName("rate_plan_name")]
    public string? RatePlanName { get; set; }

    [JsonPropertyName("updated_at")]
    public required DateTime UpdatedAt { get; set; }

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
