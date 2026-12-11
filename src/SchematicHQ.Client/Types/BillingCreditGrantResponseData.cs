using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using SchematicHQ.Client.Core;

namespace SchematicHQ.Client;

[Serializable]
public record BillingCreditGrantResponseData : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("company_id")]
    public required string CompanyId { get; set; }

    /// <summary>
    /// The license instance this grant was issued for. Set only when a per-license plan grant issued it; null on a plan's own grant.
    /// </summary>
    [JsonPropertyName("company_license_id")]
    public string? CompanyLicenseId { get; set; }

    [JsonPropertyName("company_name")]
    public required string CompanyName { get; set; }

    [JsonPropertyName("created_at")]
    public required DateTime CreatedAt { get; set; }

    /// <summary>
    /// The catalog bundle this grant was issued from, when the company bought one.
    /// </summary>
    [JsonPropertyName("credit_bundle_id")]
    public string? CreditBundleId { get; set; }

    /// <summary>
    /// Name of the catalog bundle this grant was issued from.
    /// </summary>
    [JsonPropertyName("credit_bundle_name")]
    public string? CreditBundleName { get; set; }

    [JsonPropertyName("credit_icon")]
    public string? CreditIcon { get; set; }

    [JsonPropertyName("credit_id")]
    public required string CreditId { get; set; }

    [JsonPropertyName("credit_name")]
    public required string CreditName { get; set; }

    [JsonPropertyName("currency")]
    public Currency? Currency { get; set; }

    [JsonPropertyName("expires_at")]
    public DateTime? ExpiresAt { get; set; }

    [JsonPropertyName("grant_reason")]
    public required BillingCreditGrantReason GrantReason { get; set; }

    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// Name of the license this grant was issued for, when it came from a per-license plan grant.
    /// </summary>
    [JsonPropertyName("license_name")]
    public string? LicenseName { get; set; }

    [JsonPropertyName("plan_id")]
    public string? PlanId { get; set; }

    [JsonPropertyName("plan_name")]
    public string? PlanName { get; set; }

    /// <summary>
    /// What the postpaid charges costs, in the currency's minor unit.
    /// </summary>
    [JsonPropertyName("postpaid_charge_amount")]
    public long? PostpaidChargeAmount { get; set; }

    [JsonPropertyName("postpaid_charge_currency")]
    public Currency? PostpaidChargeCurrency { get; set; }

    /// <summary>
    /// Credits consumed past a zero balance in the window still open.
    /// </summary>
    [JsonPropertyName("postpaid_charged_credits")]
    public double? PostpaidChargedCredits { get; set; }

    [JsonPropertyName("price")]
    public BillingPriceResponseData? Price { get; set; }

    [JsonPropertyName("quantity")]
    public required double Quantity { get; set; }

    [JsonPropertyName("quantity_remaining")]
    public required double QuantityRemaining { get; set; }

    [JsonPropertyName("quantity_used")]
    public required double QuantityUsed { get; set; }

    [JsonPropertyName("renewal_enabled")]
    public required bool RenewalEnabled { get; set; }

    [JsonPropertyName("renewal_period")]
    public BillingPlanCreditGrantResetCadence? RenewalPeriod { get; set; }

    [JsonPropertyName("reserved")]
    public double? Reserved { get; set; }

    [JsonPropertyName("settled")]
    public double? Settled { get; set; }

    /// <summary>
    /// For rollover grants, the ID of the source grant that this grant rolled from.
    /// </summary>
    [JsonPropertyName("source_grant_id")]
    public string? SourceGrantId { get; set; }

    /// <summary>
    /// Deprecated; compose the label from grant_reason, plan_name, license_name, credit_bundle_name and price.
    /// </summary>
    [JsonPropertyName("source_label")]
    public required string SourceLabel { get; set; }

    [JsonPropertyName("transfers")]
    public IEnumerable<CreditTransferResponseData>? Transfers { get; set; }

    [JsonPropertyName("updated_at")]
    public required DateTime UpdatedAt { get; set; }

    [JsonPropertyName("valid_from")]
    public DateTime? ValidFrom { get; set; }

    [JsonPropertyName("zeroed_out_date")]
    public DateTime? ZeroedOutDate { get; set; }

    [JsonPropertyName("zeroed_out_reason")]
    public BillingCreditGrantZeroedOutReason? ZeroedOutReason { get; set; }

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
