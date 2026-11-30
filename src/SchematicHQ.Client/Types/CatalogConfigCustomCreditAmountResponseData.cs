using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using SchematicHQ.Client.Core;

namespace SchematicHQ.Client;

[Serializable]
public record CatalogConfigCustomCreditAmountResponseData : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("credit_id")]
    public required string CreditId { get; set; }

    /// <summary>
    /// The catalog's own per-credit prices, one per currency. A currency not listed sells at the credit's own price.
    /// </summary>
    [JsonPropertyName("currency_prices")]
    public IEnumerable<CatalogConfigCustomCreditAmountPriceResponseData> CurrencyPrices { get; set; } =
        new List<CatalogConfigCustomCreditAmountPriceResponseData>();

    [JsonPropertyName("expiry_type")]
    public required BillingCreditExpiryType ExpiryType { get; set; }

    [JsonPropertyName("expiry_unit")]
    public BillingCreditExpiryUnit? ExpiryUnit { get; set; }

    [JsonPropertyName("expiry_unit_count")]
    public long? ExpiryUnitCount { get; set; }

    [JsonPropertyName("max_quantity")]
    public required long MaxQuantity { get; set; }

    [JsonPropertyName("min_quantity")]
    public required long MinQuantity { get; set; }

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
