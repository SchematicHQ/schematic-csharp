using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using SchematicHQ.Client.Core;

namespace SchematicHQ.Client;

[Serializable]
public record CompanyPlanCreditGrantView : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("billing_credit_arrears_anchor")]
    public BillingArrearsAnchor? BillingCreditArrearsAnchor { get; set; }

    [JsonPropertyName("billing_credit_arrears_cadence")]
    public BillingArrearsCadence? BillingCreditArrearsCadence { get; set; }

    [JsonPropertyName("billing_credit_auto_topup_amount")]
    public long? BillingCreditAutoTopupAmount { get; set; }

    [JsonPropertyName("billing_credit_auto_topup_amount_type")]
    public string? BillingCreditAutoTopupAmountType { get; set; }

    [JsonPropertyName("billing_credit_auto_topup_availability")]
    public BillingCreditAutoTopupAvailability? BillingCreditAutoTopupAvailability { get; set; }

    [JsonPropertyName("billing_credit_auto_topup_enabled")]
    public required bool BillingCreditAutoTopupEnabled { get; set; }

    [JsonPropertyName("billing_credit_auto_topup_expiry_type")]
    public BillingCreditExpiryType? BillingCreditAutoTopupExpiryType { get; set; }

    [JsonPropertyName("billing_credit_auto_topup_expiry_unit")]
    public BillingCreditExpiryUnit? BillingCreditAutoTopupExpiryUnit { get; set; }

    [JsonPropertyName("billing_credit_auto_topup_expiry_unit_count")]
    public long? BillingCreditAutoTopupExpiryUnitCount { get; set; }

    [JsonPropertyName("billing_credit_auto_topup_self_service")]
    public required bool BillingCreditAutoTopupSelfService { get; set; }

    [JsonPropertyName("billing_credit_auto_topup_threshold_credits")]
    public long? BillingCreditAutoTopupThresholdCredits { get; set; }

    [JsonPropertyName("billing_credit_auto_topup_threshold_percent")]
    public long? BillingCreditAutoTopupThresholdPercent { get; set; }

    [JsonPropertyName("billing_credit_can_buy_bundles")]
    public required bool BillingCreditCanBuyBundles { get; set; }

    [JsonPropertyName("billing_credit_overdraft_limit")]
    public double? BillingCreditOverdraftLimit { get; set; }

    [JsonPropertyName("billing_credit_overdraft_max_limit")]
    public double? BillingCreditOverdraftMaxLimit { get; set; }

    [JsonPropertyName("billing_credit_overdraft_user_controlled")]
    public required bool BillingCreditOverdraftUserControlled { get; set; }

    [JsonPropertyName("billing_credit_postpaid_enabled")]
    public required bool BillingCreditPostpaidEnabled { get; set; }

    [JsonPropertyName("billing_credit_postpaid_rate_per_unit")]
    public long? BillingCreditPostpaidRatePerUnit { get; set; }

    [JsonPropertyName("billing_credit_postpaid_rate_per_unit_decimal")]
    public string? BillingCreditPostpaidRatePerUnitDecimal { get; set; }

    [JsonPropertyName("billing_credit_postpaid_user_controlled")]
    public required bool BillingCreditPostpaidUserControlled { get; set; }

    [JsonPropertyName("billing_mode")]
    public required BillingPlanCreditGrantBillingMode BillingMode { get; set; }

    [JsonPropertyName("billing_product_price_id")]
    public string? BillingProductPriceId { get; set; }

    [JsonPropertyName("company_auto_topup_amount")]
    public long? CompanyAutoTopupAmount { get; set; }

    [JsonPropertyName("company_auto_topup_enabled")]
    public bool? CompanyAutoTopupEnabled { get; set; }

    [JsonPropertyName("company_auto_topup_threshold_credits")]
    public long? CompanyAutoTopupThresholdCredits { get; set; }

    [JsonPropertyName("company_credit_amount")]
    public required long CompanyCreditAmount { get; set; }

    [JsonPropertyName("created_at")]
    public required DateTime CreatedAt { get; set; }

    [JsonPropertyName("credit")]
    public BillingCreditView? Credit { get; set; }

    [JsonPropertyName("credit_amount")]
    public required long CreditAmount { get; set; }

    /// <summary>
    /// Deprecated field, will be removed in the future. Use Credit.Description instead.
    /// </summary>
    [JsonPropertyName("credit_description")]
    public required string CreditDescription { get; set; }

    /// <summary>
    /// Deprecated field, will be removed in the future. Use Credit.Icon instead.
    /// </summary>
    [JsonPropertyName("credit_icon")]
    public string? CreditIcon { get; set; }

    [JsonPropertyName("credit_id")]
    public required string CreditId { get; set; }

    /// <summary>
    /// Deprecated field, will be removed in the future. Use Credit.Name instead.
    /// </summary>
    [JsonPropertyName("credit_name")]
    public required string CreditName { get; set; }

    [JsonPropertyName("expiry_type")]
    public BillingCreditExpiryType? ExpiryType { get; set; }

    [JsonPropertyName("expiry_unit")]
    public BillingCreditExpiryUnit? ExpiryUnit { get; set; }

    [JsonPropertyName("expiry_unit_count")]
    public long? ExpiryUnitCount { get; set; }

    [JsonPropertyName("id")]
    public required string Id { get; set; }

    [JsonPropertyName("license_id")]
    public string? LicenseId { get; set; }

    [JsonPropertyName("plan")]
    public GenericPreviewObject? Plan { get; set; }

    [JsonPropertyName("plan_id")]
    public required string PlanId { get; set; }

    [JsonPropertyName("plan_version_id")]
    public string? PlanVersionId { get; set; }

    /// <summary>
    /// Deprecated field, will be removed in the future. Use Credit.PluralName instead.
    /// </summary>
    [JsonPropertyName("plural_name")]
    public string? PluralName { get; set; }

    [JsonPropertyName("price")]
    public BillingPriceView? Price { get; set; }

    [JsonPropertyName("reset_cadence")]
    public BillingPlanCreditGrantResetCadence? ResetCadence { get; set; }

    [JsonPropertyName("reset_start")]
    public BillingPlanCreditGrantResetStart? ResetStart { get; set; }

    [JsonPropertyName("reset_type")]
    public required BillingPlanCreditGrantResetType ResetType { get; set; }

    [JsonPropertyName("rollover_percentage")]
    public required long RolloverPercentage { get; set; }

    [JsonPropertyName("scaling")]
    public required PlanCreditGrantScaling Scaling { get; set; }

    /// <summary>
    /// Deprecated field, will be removed in the future. Use Credit.SingularName instead.
    /// </summary>
    [JsonPropertyName("singular_name")]
    public string? SingularName { get; set; }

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
