using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using SchematicHQ.Client.Core;

namespace SchematicHQ.Client;

[Serializable]
public record ContractPostpaidZuoraResponseData : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The Zuora product rate plan charge the overage bills on.
    /// </summary>
    [JsonPropertyName("charge_id")]
    public required string ChargeId { get; set; }

    /// <summary>
    /// Credits used past the balance in the window.
    /// </summary>
    [JsonPropertyName("charged_credits")]
    public required double ChargedCredits { get; set; }

    [JsonPropertyName("period_start")]
    public required DateTime PeriodStart { get; set; }

    /// <summary>
    /// How much of charged_credits Zuora has as usage records.
    /// </summary>
    [JsonPropertyName("sent_credits")]
    public required double SentCredits { get; set; }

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
