using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using SchematicHQ.Client.Core;

namespace SchematicHQ.Client;

[Serializable]
public record BillingPlanCreditGrantResponseData : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Which boundary closes a monthly arrears window. Only meaningful when arrears_cadence is monthly.
    /// </summary>
    [JsonPropertyName("arrears_anchor")]
    public BillingArrearsAnchor? ArrearsAnchor { get; set; }

    /// <summary>
    /// How often postpaid charges are closed and invoiced. Defaults to end_of_billing_period.
    /// </summary>
    [JsonPropertyName("arrears_cadence")]
    public BillingArrearsCadence? ArrearsCadence { get; set; }

    [JsonPropertyName("auto_topup_amount")]
    public long? AutoTopupAmount { get; set; }

    [JsonPropertyName("auto_topup_amount_type")]
    public string? AutoTopupAmountType { get; set; }

    [JsonPropertyName("auto_topup_availability")]
    public required BillingCreditAutoTopupAvailability AutoTopupAvailability { get; set; }

    /// <summary>
    /// Derived from auto_topup_availability; use that instead.
    /// </summary>
    [JsonPropertyName("auto_topup_enabled")]
    public required bool AutoTopupEnabled { get; set; }

    [JsonPropertyName("auto_topup_expiry_type")]
    public BillingCreditExpiryType? AutoTopupExpiryType { get; set; }

    [JsonPropertyName("auto_topup_expiry_unit")]
    public BillingCreditExpiryUnit? AutoTopupExpiryUnit { get; set; }

    [JsonPropertyName("auto_topup_expiry_unit_count")]
    public long? AutoTopupExpiryUnitCount { get; set; }

    /// <summary>
    /// Derived from auto_topup_availability; use that instead.
    /// </summary>
    [JsonPropertyName("auto_topup_self_service")]
    public required bool AutoTopupSelfService { get; set; }

    [JsonPropertyName("auto_topup_threshold_credits")]
    public long? AutoTopupThresholdCredits { get; set; }

    [JsonPropertyName("auto_topup_threshold_percent")]
    public long? AutoTopupThresholdPercent { get; set; }

    /// <summary>
    /// Whether the credits are included in the plan price (granted) or billed as their own subscription line at a price per credit (billed).
    /// </summary>
    [JsonPropertyName("billing_mode")]
    public required BillingPlanCreditGrantBillingMode BillingMode { get; set; }

    /// <summary>
    /// Deprecated: bundle availability is a per-bundle plan compatibility set now; use compatible_plan_ids on credit bundles instead.
    /// </summary>
    [JsonPropertyName("can_buy_bundles")]
    public required bool CanBuyBundles { get; set; }

    /// <summary>
    /// Credits granted once per company on top of the per-license amount. Always 0 when scaling is fixed.
    /// </summary>
    [JsonPropertyName("company_credit_amount")]
    public required long CompanyCreditAmount { get; set; }

    [JsonPropertyName("created_at")]
    public required DateTime CreatedAt { get; set; }

    [JsonPropertyName("credit")]
    public BillingCreditResponseData? Credit { get; set; }

    [JsonPropertyName("credit_amount")]
    public required long CreditAmount { get; set; }

    [JsonPropertyName("credit_id")]
    public required string CreditId { get; set; }

    /// <summary>
    /// Use credit.name from the nested credit object instead
    /// </summary>
    [JsonPropertyName("credit_name")]
    public required string CreditName { get; set; }

    /// <summary>
    /// Use plural_name from the nested credit object instead
    /// </summary>
    [JsonPropertyName("credit_plural_name")]
    public string? CreditPluralName { get; set; }

    /// <summary>
    /// Use singular_name from the nested credit object instead
    /// </summary>
    [JsonPropertyName("credit_singular_name")]
    public string? CreditSingularName { get; set; }

    [JsonPropertyName("expiry_type")]
    public BillingCreditExpiryType? ExpiryType { get; set; }

    [JsonPropertyName("expiry_unit")]
    public BillingCreditExpiryUnit? ExpiryUnit { get; set; }

    [JsonPropertyName("expiry_unit_count")]
    public long? ExpiryUnitCount { get; set; }

    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The license whose quantity scales this grant. Set only when scaling is per_license.
    /// </summary>
    [JsonPropertyName("license_id")]
    public string? LicenseId { get; set; }

    /// <summary>
    /// Optional limit on how far the balance may go below zero, in credits. A floor on the balance, not an allowance per invoice window: consumption is denied once the balance would fall below minus this figure, and stays denied until a new grant lands or the negative balance is settled. Absent means no limit.
    /// </summary>
    [JsonPropertyName("overdraft_limit")]
    public double? OverdraftLimit { get; set; }

    /// <summary>
    /// The highest overdraft limit a company may set for itself, in credits. Absent means a company may pick any limit.
    /// </summary>
    [JsonPropertyName("overdraft_max_limit")]
    public double? OverdraftMaxLimit { get; set; }

    /// <summary>
    /// Whether companies on this plan may set their own overdraft limit for this credit. When true, overdraft_limit is the default for a company that has not set one.
    /// </summary>
    [JsonPropertyName("overdraft_user_controlled")]
    public required bool OverdraftUserControlled { get; set; }

    [JsonPropertyName("plan")]
    public PreviewObjectResponseData? Plan { get; set; }

    [JsonPropertyName("plan_id")]
    public required string PlanId { get; set; }

    /// <summary>
    /// Use plan.name from the nested plan object instead
    /// </summary>
    [JsonPropertyName("plan_name")]
    public required string PlanName { get; set; }

    [JsonPropertyName("plan_version_id")]
    public string? PlanVersionId { get; set; }

    /// <summary>
    /// Whether consumption may continue past a zero balance, accruing at postpaid_rate_per_unit rather than being denied.
    /// </summary>
    [JsonPropertyName("postpaid_enabled")]
    public required bool PostpaidEnabled { get; set; }

    /// <summary>
    /// Amount charged per credit consumed past zero, in the currency's minor unit. Defaults to the credit's own cost basis when postpaid is enabled without one.
    /// </summary>
    [JsonPropertyName("postpaid_rate_per_unit")]
    public long? PostpaidRatePerUnit { get; set; }

    /// <summary>
    /// Decimal form of postpaid_rate_per_unit, for rates finer than one minor unit.
    /// </summary>
    [JsonPropertyName("postpaid_rate_per_unit_decimal")]
    public string? PostpaidRatePerUnitDecimal { get; set; }

    /// <summary>
    /// Whether companies on this plan may turn billing in arrears off for this credit, which stops their usage at a zero balance. An admin can also turn it off or back on for one company, and the company can change it again.
    /// </summary>
    [JsonPropertyName("postpaid_user_controlled")]
    public required bool PostpaidUserControlled { get; set; }

    /// <summary>
    /// The Stripe price a billed grant bills through. Minted when the plan version is published.
    /// </summary>
    [JsonPropertyName("price")]
    public BillingPriceResponseData? Price { get; set; }

    /// <summary>
    /// Tier table pricing the credits, cheapest bound first. Empty unless billing_mode is billed and the credits are priced on tiers.
    /// </summary>
    [JsonPropertyName("price_tiers")]
    public IEnumerable<BillingPlanCreditGrantPriceTierResponseData> PriceTiers { get; set; } =
        new List<BillingPlanCreditGrantPriceTierResponseData>();

    [JsonPropertyName("reset_cadence")]
    public BillingPlanCreditGrantResetCadence? ResetCadence { get; set; }

    [JsonPropertyName("reset_start")]
    public BillingPlanCreditGrantResetStart? ResetStart { get; set; }

    [JsonPropertyName("reset_type")]
    public BillingPlanCreditGrantResetType? ResetType { get; set; }

    /// <summary>
    /// Percentage of unused credits that carry over when this grant resets. Only meaningful when reset_type is plan_period.
    /// </summary>
    [JsonPropertyName("rollover_percentage")]
    public required long RolloverPercentage { get; set; }

    /// <summary>
    /// Whether the grant is a fixed amount per company, or issued once per license the company holds.
    /// </summary>
    [JsonPropertyName("scaling")]
    public required PlanCreditGrantScaling Scaling { get; set; }

    /// <summary>
    /// How price_tiers apply: volume prices every credit at the rate of the tier the total lands in, graduated prices each tier's own credits at its own rate. Set only when price_tiers is non-empty.
    /// </summary>
    [JsonPropertyName("tier_mode")]
    public BillingTiersMode? TierMode { get; set; }

    /// <summary>
    /// Price per credit in the plan currency's smallest unit. Set only when billing_mode is billed and the credits are priced at one rate.
    /// </summary>
    [JsonPropertyName("unit_price")]
    public long? UnitPrice { get; set; }

    /// <summary>
    /// Price per credit as a decimal in the plan currency's smallest unit. Set only when billing_mode is billed and the rate is below one cent.
    /// </summary>
    [JsonPropertyName("unit_price_decimal")]
    public string? UnitPriceDecimal { get; set; }

    [JsonPropertyName("updated_at")]
    public required DateTime UpdatedAt { get; set; }

    /// <summary>
    /// Usage-warning thresholds, in credits remaining in the company's balance, highest first. Schematic sends a credit.usage_warning_reached webhook when the balance drops to each one. Empty when none are set.
    /// </summary>
    [JsonPropertyName("warning_tiers")]
    public IEnumerable<BillingPlanCreditGrantWarningTierResponseData> WarningTiers { get; set; } =
        new List<BillingPlanCreditGrantWarningTierResponseData>();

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
