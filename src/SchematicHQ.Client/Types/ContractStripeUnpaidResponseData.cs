using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using SchematicHQ.Client.Core;

namespace SchematicHQ.Client;

[Serializable]
public record ContractStripeUnpaidResponseData : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Whether the contract keeps the company's plan while the invoice is unpaid.
    /// </summary>
    [JsonPropertyName("access_kept")]
    public required bool AccessKept { get; set; }

    /// <summary>
    /// The due date of the oldest invoice still open on the subscription. Null when Schematic has none synced.
    /// </summary>
    [JsonPropertyName("since")]
    public DateTime? Since { get; set; }

    [JsonPropertyName("subscription_status")]
    public required SubscriptionStatus SubscriptionStatus { get; set; }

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
