using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using SchematicHQ.Client.Core;

namespace SchematicHQ.Client;

[Serializable]
public record BillingCreditView : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("account_id")]
    public required string AccountId { get; set; }

    [JsonPropertyName("burn_strategy")]
    public required BillingCreditBurnStrategy BurnStrategy { get; set; }

    [JsonPropertyName("cost_editable")]
    public required bool CostEditable { get; set; }

    [JsonPropertyName("created_at")]
    public required DateTime CreatedAt { get; set; }

    [JsonPropertyName("currency_prices")]
    public IEnumerable<CreditCurrencyPrice> CurrencyPrices { get; set; } =
        new List<CreditCurrencyPrice>();

    [JsonPropertyName("default_expiry_unit")]
    public required BillingCreditExpiryUnit DefaultExpiryUnit { get; set; }

    [JsonPropertyName("default_expiry_unit_count")]
    public long? DefaultExpiryUnitCount { get; set; }

    [JsonPropertyName("default_rollover_policy")]
    public required BillingCreditRolloverPolicy DefaultRolloverPolicy { get; set; }

    [JsonPropertyName("description")]
    public required string Description { get; set; }

    [JsonPropertyName("environment_id")]
    public required string EnvironmentId { get; set; }

    [JsonPropertyName("icon")]
    public string? Icon { get; set; }

    [JsonPropertyName("id")]
    public required string Id { get; set; }

    [JsonPropertyName("ledger_authority")]
    public required BillingCreditLedgerAuthority LedgerAuthority { get; set; }

    [JsonPropertyName("name")]
    public required string Name { get; set; }

    [JsonPropertyName("plural_name")]
    public string? PluralName { get; set; }

    [JsonPropertyName("price")]
    public BillingPriceView? Price { get; set; }

    [JsonPropertyName("price_per_unit")]
    public long? PricePerUnit { get; set; }

    [JsonPropertyName("price_per_unit_decimal")]
    public string? PricePerUnitDecimal { get; set; }

    [JsonPropertyName("product")]
    public BillingProductRecordResponseData? Product { get; set; }

    [JsonPropertyName("singular_name")]
    public string? SingularName { get; set; }

    [JsonPropertyName("unpriced")]
    public required bool Unpriced { get; set; }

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
