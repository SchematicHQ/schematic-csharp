using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using SchematicHQ.Client.Core;

namespace SchematicHQ.Client;

[Serializable]
public record NativePublishPreviewResponseData : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("currency")]
    public required Currency Currency { get; set; }

    /// <summary>
    /// What the discounts take off the first invoice, in minor units.
    /// </summary>
    [JsonPropertyName("discount")]
    public required long Discount { get; set; }

    /// <summary>
    /// Each discount in the request, in its order.
    /// </summary>
    [JsonPropertyName("discounts")]
    public IEnumerable<NativePublishPreviewDiscountResponseData> Discounts { get; set; } =
        new List<NativePublishPreviewDiscountResponseData>();

    /// <summary>
    /// What the first invoice bills before discounts, in minor units.
    /// </summary>
    [JsonPropertyName("subtotal")]
    public required long Subtotal { get; set; }

    /// <summary>
    /// What the first invoice bills after discounts, in minor units. Schematic billing adds no tax yet.
    /// </summary>
    [JsonPropertyName("total")]
    public required long Total { get; set; }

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
