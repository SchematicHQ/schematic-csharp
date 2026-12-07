using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using SchematicHQ.Client.Core;

namespace SchematicHQ.Client;

[Serializable]
public record BillingDiscountApplicationResponseData : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// For a discount still to run, what it takes off a full period of the subscription's recurring lines, in minor units of currency. Usage billed in arrears is left out.
    /// </summary>
    [JsonPropertyName("amount_off_per_period")]
    public long? AmountOffPerPeriod { get; set; }

    [JsonPropertyName("applies_to")]
    public required DiscountTarget AppliesTo { get; set; }

    [JsonPropertyName("company_id")]
    public required string CompanyId { get; set; }

    [JsonPropertyName("company_name")]
    public required string CompanyName { get; set; }

    [JsonPropertyName("created_at")]
    public required DateTime CreatedAt { get; set; }

    /// <summary>
    /// What amount_off_per_period is in: the subscription's currency when the discount starts.
    /// </summary>
    [JsonPropertyName("currency")]
    public Currency? Currency { get; set; }

    [JsonPropertyName("discount")]
    public BillingDiscountResponseData? Discount { get; set; }

    /// <summary>
    /// When the discount was ended. Null while it runs or waits to begin.
    /// </summary>
    [JsonPropertyName("ended_at")]
    public DateTime? EndedAt { get; set; }

    [JsonPropertyName("id")]
    public required string Id { get; set; }

    [JsonPropertyName("line_key")]
    public string? LineKey { get; set; }

    /// <summary>
    /// How many billing periods the discount has taken money off.
    /// </summary>
    [JsonPropertyName("periods_used")]
    public required long PeriodsUsed { get; set; }

    [JsonPropertyName("starts_at")]
    public required DateTime StartsAt { get; set; }

    /// <summary>
    /// scheduled until it begins, active while it reduces what is billed, then used_up when its duration has run out or ended when it was ended.
    /// </summary>
    [JsonPropertyName("status")]
    public required DiscountStatus Status { get; set; }

    [JsonPropertyName("subscription_id")]
    public required string SubscriptionId { get; set; }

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
