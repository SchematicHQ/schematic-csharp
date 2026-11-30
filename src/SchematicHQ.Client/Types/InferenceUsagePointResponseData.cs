using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using SchematicHQ.Client.Core;

namespace SchematicHQ.Client;

[Serializable]
public record InferenceUsagePointResponseData : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Summed cost of the day's priced events, one entry per currency
    /// </summary>
    [JsonPropertyName("costs")]
    public IEnumerable<InferenceCostAmountResponseData> Costs { get; set; } =
        new List<InferenceCostAmountResponseData>();

    /// <summary>
    /// Credits that inference events burned on the day, one entry per credit. A burn counts on the day it was recorded, which for a backdated event is later than the day the event counts on
    /// </summary>
    [JsonPropertyName("credit_burns")]
    public IEnumerable<InferenceCreditBurnResponseData> CreditBurns { get; set; } =
        new List<InferenceCreditBurnResponseData>();

    /// <summary>
    /// Number of inference events captured on the day
    /// </summary>
    [JsonPropertyName("event_count")]
    public required long EventCount { get; set; }

    /// <summary>
    /// Input tokens summed over the day's events
    /// </summary>
    [JsonPropertyName("input_tokens")]
    public required long InputTokens { get; set; }

    /// <summary>
    /// Output tokens summed over the day's events
    /// </summary>
    [JsonPropertyName("output_tokens")]
    public required long OutputTokens { get; set; }

    /// <summary>
    /// Requests summed over the day's events
    /// </summary>
    [JsonPropertyName("requests")]
    public required long Requests { get; set; }

    /// <summary>
    /// Start of the UTC day
    /// </summary>
    [JsonPropertyName("timestamp")]
    public required DateTime Timestamp { get; set; }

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
