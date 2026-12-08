using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using SchematicHQ.Client.Core;

namespace SchematicHQ.Client;

[Serializable]
public record UpsertDiscountRequestBody : IJsonOnDeserialized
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
    /// What the discount reduces: the plan base price, one line, or the whole subscription after any discount on a line.
    /// </summary>
    [JsonPropertyName("applies_to")]
    public required DiscountTarget AppliesTo { get; set; }

    /// <summary>
    /// For a fixed discount, the currency of amount_off. It must match the subscriptions it is applied to.
    /// </summary>
    [JsonPropertyName("currency")]
    public Currency? Currency { get; set; }

    /// <summary>
    /// A note for dashboard users. Customers never see it.
    /// </summary>
    [JsonPropertyName("description")]
    public string? Description { get; set; }

    [JsonPropertyName("duration")]
    public required DiscountDuration Duration { get; set; }

    /// <summary>
    /// For a discount that repeats, how many billing periods it lasts.
    /// </summary>
    [JsonPropertyName("duration_periods")]
    public long? DurationPeriods { get; set; }

    [JsonPropertyName("kind")]
    public required DiscountKind Kind { get; set; }

    /// <summary>
    /// For a discount on one line, the line: feature: for the plan's line for that feature, such as seats, addon: for an add-on's price, one-time charges included, credit::grant_billed for the plan's grant of a credit billed per credit, or credit::arrears for that credit's usage billed in arrears past its grant. It follows the subscription through plan changes.
    /// </summary>
    [JsonPropertyName("line_key")]
    public string? LineKey { get; set; }

    [JsonPropertyName("name")]
    public required string Name { get; set; }

    /// <summary>
    /// For a percentage discount, the percentage off, above 0 and up to 100.
    /// </summary>
    [JsonPropertyName("percent_off")]
    public double? PercentOff { get; set; }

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
