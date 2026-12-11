using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using SchematicHQ.Client.Core;

namespace SchematicHQ.Client;

[Serializable]
public record CreditCompanyGrantView : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("arrears_cadence")]
    public BillingArrearsCadence? ArrearsCadence { get; set; }

    [JsonPropertyName("billing_credit_bundle_id")]
    public string? BillingCreditBundleId { get; set; }

    [JsonPropertyName("billing_credit_id")]
    public required string BillingCreditId { get; set; }

    [JsonPropertyName("company_id")]
    public required string CompanyId { get; set; }

    [JsonPropertyName("company_license_id")]
    public string? CompanyLicenseId { get; set; }

    [JsonPropertyName("company_name")]
    public required string CompanyName { get; set; }

    [JsonPropertyName("created_at")]
    public required DateTime CreatedAt { get; set; }

    [JsonPropertyName("credit_bundle_name")]
    public string? CreditBundleName { get; set; }

    [JsonPropertyName("credit_description")]
    public required string CreditDescription { get; set; }

    [JsonPropertyName("credit_icon")]
    public string? CreditIcon { get; set; }

    [JsonPropertyName("credit_name")]
    public required string CreditName { get; set; }

    [JsonPropertyName("currency")]
    public Currency? Currency { get; set; }

    [JsonPropertyName("exhausted_at")]
    public DateTime? ExhaustedAt { get; set; }

    [JsonPropertyName("expires_at")]
    public DateTime? ExpiresAt { get; set; }

    [JsonPropertyName("expiry_type")]
    public BillingCreditExpiryType? ExpiryType { get; set; }

    [JsonPropertyName("expiry_unit")]
    public BillingCreditExpiryUnit? ExpiryUnit { get; set; }

    [JsonPropertyName("expiry_unit_count")]
    public long? ExpiryUnitCount { get; set; }

    [JsonPropertyName("grant_reason")]
    public required BillingCreditGrantReason GrantReason { get; set; }

    [JsonPropertyName("id")]
    public required string Id { get; set; }

    [JsonPropertyName("license_name")]
    public string? LicenseName { get; set; }

    [JsonPropertyName("plan_id")]
    public string? PlanId { get; set; }

    [JsonPropertyName("plan_name")]
    public string? PlanName { get; set; }

    [JsonPropertyName("plural_name")]
    public string? PluralName { get; set; }

    [JsonPropertyName("postpaid_charge_amount")]
    public long? PostpaidChargeAmount { get; set; }

    [JsonPropertyName("postpaid_charge_currency")]
    public Currency? PostpaidChargeCurrency { get; set; }

    [JsonPropertyName("postpaid_charged_credits")]
    public double? PostpaidChargedCredits { get; set; }

    [JsonPropertyName("postpaid_period_end")]
    public DateTime? PostpaidPeriodEnd { get; set; }

    [JsonPropertyName("postpaid_rate")]
    public long? PostpaidRate { get; set; }

    [JsonPropertyName("postpaid_rate_decimal")]
    public string? PostpaidRateDecimal { get; set; }

    [JsonPropertyName("price")]
    public BillingProductPriceResponseData? Price { get; set; }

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

    [JsonPropertyName("singular_name")]
    public string? SingularName { get; set; }

    [JsonPropertyName("source_grant_id")]
    public string? SourceGrantId { get; set; }

    [JsonPropertyName("source_label")]
    public required string SourceLabel { get; set; }

    [JsonPropertyName("transfers")]
    public IEnumerable<CreditTransferView>? Transfers { get; set; }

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
