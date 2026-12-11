using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using SchematicHQ.Client.Core;

namespace SchematicHQ.Client;

[Serializable]
public record CompanyPlanDetailResponseData : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("active_version")]
    public PlanVersionResponseData? ActiveVersion { get; set; }

    [JsonPropertyName("audience_type")]
    public string? AudienceType { get; set; }

    [JsonPropertyName("available_periods")]
    public IEnumerable<PlanPriceCadence> AvailablePeriods { get; set; } =
        new List<PlanPriceCadence>();

    [JsonPropertyName("billing_linked_resource")]
    public BillingLinkedResourceResponseData? BillingLinkedResource { get; set; }

    [JsonPropertyName("billing_product")]
    public BillingProductDetailResponseData? BillingProduct { get; set; }

    /// <summary>
    /// Who bills the plan in this environment: the provider chosen for it here, or else the provider of its prices. Null when the plan has neither in this environment, so its first prices go to the environment's default provider.
    /// </summary>
    [JsonPropertyName("billing_provider")]
    public BillingProviderType? BillingProvider { get; set; }

    [JsonPropertyName("billing_strategy")]
    public required BillingStrategy BillingStrategy { get; set; }

    [JsonPropertyName("catalogs")]
    public IEnumerable<PlanCatalogMembershipResponseData>? Catalogs { get; set; }

    [JsonPropertyName("charge_type")]
    public required ChargeType ChargeType { get; set; }

    [JsonPropertyName("company_can_trial")]
    public required bool CompanyCanTrial { get; set; }

    [JsonPropertyName("company_count")]
    public required long CompanyCount { get; set; }

    [JsonPropertyName("company_id")]
    public string? CompanyId { get; set; }

    [JsonPropertyName("company_logo_url")]
    public string? CompanyLogoUrl { get; set; }

    [JsonPropertyName("company_name")]
    public string? CompanyName { get; set; }

    [JsonPropertyName("compatible_plan_ids")]
    public IEnumerable<string> CompatiblePlanIds { get; set; } = new List<string>();

    [JsonPropertyName("controlled_by")]
    public required BillingProviderType ControlledBy { get; set; }

    [JsonPropertyName("copied_from_plan_id")]
    public string? CopiedFromPlanId { get; set; }

    [JsonPropertyName("created_at")]
    public required DateTime CreatedAt { get; set; }

    [JsonPropertyName("credit_visibility")]
    public IEnumerable<PlanCreditVisibility>? CreditVisibility { get; set; }

    [JsonPropertyName("credits")]
    public IEnumerable<BillingCreditResponseData> Credits { get; set; } =
        new List<BillingCreditResponseData>();

    [JsonPropertyName("currency_prices")]
    public IEnumerable<PlanCurrencyPricesResponseData> CurrencyPrices { get; set; } =
        new List<PlanCurrencyPricesResponseData>();

    [JsonPropertyName("current")]
    public required bool Current { get; set; }

    [JsonPropertyName("custom")]
    public required bool Custom { get; set; }

    [JsonPropertyName("custom_plan_config")]
    public CustomPlanConfig? CustomPlanConfig { get; set; }

    [JsonPropertyName("description")]
    public required string Description { get; set; }

    [JsonPropertyName("draft_version")]
    public PlanVersionResponseData? DraftVersion { get; set; }

    [JsonPropertyName("entitlements")]
    public IEnumerable<PlanEntitlementResponseData>? Entitlements { get; set; }

    [JsonPropertyName("estimated_totals")]
    public IEnumerable<EstimatedPlanTotal>? EstimatedTotals { get; set; }

    [JsonPropertyName("features")]
    public IEnumerable<FeatureInPlanResponseData> Features { get; set; } =
        new List<FeatureInPlanResponseData>();

    [JsonPropertyName("icon")]
    public required PlanIcon Icon { get; set; }

    [JsonPropertyName("id")]
    public required string Id { get; set; }

    [JsonPropertyName("included_credit_grants")]
    public IEnumerable<PlanCreditGrantView> IncludedCreditGrants { get; set; } =
        new List<PlanCreditGrantView>();

    [JsonPropertyName("invalid_reason")]
    public CompanyPlanInvalidReason? InvalidReason { get; set; }

    [JsonPropertyName("is_custom")]
    public required bool IsCustom { get; set; }

    [JsonPropertyName("is_default")]
    public required bool IsDefault { get; set; }

    /// <summary>
    /// Deprecated: reports the plan's charge type, not its price. Read the plan's prices to tell whether it costs anything, or billing_strategy to tell how it is billed.
    /// </summary>
    [JsonPropertyName("is_free")]
    public bool? IsFree { get; set; }

    [JsonPropertyName("is_trialable")]
    public required bool IsTrialable { get; set; }

    [JsonPropertyName("monthly_price")]
    public BillingPriceResponseData? MonthlyPrice { get; set; }

    [JsonPropertyName("name")]
    public required string Name { get; set; }

    [JsonPropertyName("one_time_price")]
    public BillingPriceResponseData? OneTimePrice { get; set; }

    [JsonPropertyName("plan_type")]
    public required PlanType PlanType { get; set; }

    [JsonPropertyName("quarterly_price")]
    public BillingPriceResponseData? QuarterlyPrice { get; set; }

    [JsonPropertyName("trial_days")]
    public long? TrialDays { get; set; }

    [JsonPropertyName("updated_at")]
    public required DateTime UpdatedAt { get; set; }

    [JsonPropertyName("usage_violations")]
    public IEnumerable<FeatureUsageResponseData> UsageViolations { get; set; } =
        new List<FeatureUsageResponseData>();

    [JsonPropertyName("valid")]
    public required bool Valid { get; set; }

    [JsonPropertyName("versions")]
    public IEnumerable<PlanVersionResponseData> Versions { get; set; } =
        new List<PlanVersionResponseData>();

    [JsonPropertyName("yearly_price")]
    public BillingPriceResponseData? YearlyPrice { get; set; }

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
