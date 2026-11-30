using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using SchematicHQ.Client.Core;

namespace SchematicHQ.Client;

[Serializable]
public record CatalogCustomCreditAmountResponseData : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("catalog_id")]
    public required string CatalogId { get; set; }

    [JsonPropertyName("credit_icon")]
    public string? CreditIcon { get; set; }

    [JsonPropertyName("credit_id")]
    public required string CreditId { get; set; }

    [JsonPropertyName("credit_name")]
    public required string CreditName { get; set; }

    [JsonPropertyName("credit_plural_name")]
    public string? CreditPluralName { get; set; }

    [JsonPropertyName("credit_singular_name")]
    public string? CreditSingularName { get; set; }

    [JsonPropertyName("currency_prices")]
    public IEnumerable<CatalogBundleCurrencyPriceResponseData> CurrencyPrices { get; set; } =
        new List<CatalogBundleCurrencyPriceResponseData>();

    [JsonPropertyName("expiry_type")]
    public required BillingCreditExpiryType ExpiryType { get; set; }

    [JsonPropertyName("expiry_unit")]
    public BillingCreditExpiryUnit? ExpiryUnit { get; set; }

    [JsonPropertyName("expiry_unit_count")]
    public long? ExpiryUnitCount { get; set; }

    /// <summary>
    /// The most credits a buyer may purchase at once.
    /// </summary>
    [JsonPropertyName("max_quantity")]
    public required long MaxQuantity { get; set; }

    /// <summary>
    /// The fewest credits a buyer may purchase at once.
    /// </summary>
    [JsonPropertyName("min_quantity")]
    public required long MinQuantity { get; set; }

    /// <summary>
    /// The price of one credit in the credit's primary currency. A price the catalog sets replaces the credit's own price. currency_prices carries every currency.
    /// </summary>
    [JsonPropertyName("unit_price")]
    public CatalogPriceResponseData? UnitPrice { get; set; }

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
