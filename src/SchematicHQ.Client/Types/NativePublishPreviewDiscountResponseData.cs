using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using SchematicHQ.Client.Core;

namespace SchematicHQ.Client;

[Serializable]
public record NativePublishPreviewDiscountResponseData : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// What the discount takes off the first invoice, in minor units. Zero on a credit's usage billed in arrears, which is reduced at close.
    /// </summary>
    [JsonPropertyName("amount_off")]
    public required long AmountOff { get; set; }

    [JsonPropertyName("applies_to")]
    public required DiscountTarget AppliesTo { get; set; }

    [JsonPropertyName("line_key")]
    public string? LineKey { get; set; }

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
