using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using SchematicHQ.Client.Core;

namespace SchematicHQ.Client;

[Serializable]
public record BillingDiscountResponseData : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// For a fixed discount, the amount off in minor units of currency.
    /// </summary>
    [JsonPropertyName("amount_off")]
    public long? AmountOff { get; set; }

    /// <summary>
    /// How many subscriptions the discount was applied to, ended ones included. Set when listing or reading discounts.
    /// </summary>
    [JsonPropertyName("applied_count")]
    public long? AppliedCount { get; set; }

    /// <summary>
    /// What the discount reduces: the plan base price, one line, or the whole subscription after any discount on a line.
    /// </summary>
    [JsonPropertyName("applies_to")]
    public required DiscountTarget AppliesTo { get; set; }

    /// <summary>
    /// When the discount stopped being offered. Subscriptions that carry it keep it.
    /// </summary>
    [JsonPropertyName("archived_at")]
    public DateTime? ArchivedAt { get; set; }

    [JsonPropertyName("created_at")]
    public required DateTime CreatedAt { get; set; }

    [JsonPropertyName("currency")]
    public Currency? Currency { get; set; }

    /// <summary>
    /// A note for dashboard users.
    /// </summary>
    [JsonPropertyName("description")]
    public string? Description { get; set; }

    /// <summary>
    /// What the discount has taken off invoices, one total per currency, in minor units. Filled when listing or reading discounts.
    /// </summary>
    [JsonPropertyName("discounted_to_date")]
    public IEnumerable<BillingDiscountAmountResponseData> DiscountedToDate { get; set; } =
        new List<BillingDiscountAmountResponseData>();

    [JsonPropertyName("duration")]
    public required DiscountDuration Duration { get; set; }

    /// <summary>
    /// For a discount that repeats, how many billing periods it lasts.
    /// </summary>
    [JsonPropertyName("duration_periods")]
    public long? DurationPeriods { get; set; }

    [JsonPropertyName("id")]
    public required string Id { get; set; }

    [JsonPropertyName("kind")]
    public required DiscountKind Kind { get; set; }

    /// <summary>
    /// For a discount on one line, the line: feature:, addon:, credit::grant_billed or credit::arrears.
    /// </summary>
    [JsonPropertyName("line_key")]
    public string? LineKey { get; set; }

    [JsonPropertyName("name")]
    public required string Name { get; set; }

    /// <summary>
    /// For a percentage discount, the percentage off.
    /// </summary>
    [JsonPropertyName("percent_off")]
    public double? PercentOff { get; set; }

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
