using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using SchematicHQ.Client.Core;

namespace SchematicHQ.Client;

[Serializable]
public record CompanyInferenceUsageResponseData : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The company the usage belongs to
    /// </summary>
    [JsonPropertyName("company_id")]
    public required string CompanyId { get; set; }

    /// <summary>
    /// End of the window (exclusive)
    /// </summary>
    [JsonPropertyName("end_time")]
    public required DateTime EndTime { get; set; }

    /// <summary>
    /// The inference event label the usage was read for; empty when it covers every label
    /// </summary>
    [JsonPropertyName("event_subtype")]
    public required string EventSubtype { get; set; }

    /// <summary>
    /// One entry per UTC day that had events or credit burns, oldest first. Days with neither are omitted
    /// </summary>
    [JsonPropertyName("points")]
    public IEnumerable<InferenceUsagePointResponseData> Points { get; set; } =
        new List<InferenceUsagePointResponseData>();

    /// <summary>
    /// Start of the window (inclusive)
    /// </summary>
    [JsonPropertyName("start_time")]
    public required DateTime StartTime { get; set; }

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
