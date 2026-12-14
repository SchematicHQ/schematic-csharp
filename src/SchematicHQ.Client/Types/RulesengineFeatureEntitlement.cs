using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using SchematicHQ.Client.Core;

namespace SchematicHQ.Client;

[Serializable]
public record RulesengineFeatureEntitlement : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// If the company has a numeric entitlement for this feature, the allocated amount
    /// </summary>
    [JsonPropertyName("allocation")]
    public long? Allocation { get; set; }

    /// <summary>
    /// If the company has a credit-based entitlement for this feature, the credit cost per unit of usage
    /// </summary>
    [JsonPropertyName("consumption_rate")]
    public double? ConsumptionRate { get; set; }

    /// <summary>
    /// If the company has a credit-based entitlement for this feature, the ID of the credit
    /// </summary>
    [JsonPropertyName("credit_id")]
    public string? CreditId { get; set; }

    /// <summary>
    /// If the company has a credit-based entitlement for this feature, the credit available to fund new consumption or a new lease hold — open lease holds are excluded. Clients that hold a lease should gate on this plus their own unspent hold; clients with no lease awareness should use credit_settled instead
    /// </summary>
    [JsonPropertyName("credit_remaining")]
    public double? CreditRemaining { get; set; }

    /// <summary>
    /// If the company has a credit-based entitlement for this feature, the unspent amount held by an open credit lease. Returns to credit_remaining when the lease is released
    /// </summary>
    [JsonPropertyName("credit_reserved")]
    public double? CreditReserved { get; set; }

    /// <summary>
    /// If the company has a credit-based entitlement for this feature, when a plan or add-on grant next replenishes the credit. Null when no plan or add-on grant for the credit renews
    /// </summary>
    [JsonPropertyName("credit_reset_at")]
    public DateTime? CreditResetAt { get; set; }

    /// <summary>
    /// If the company has a credit-based entitlement for this feature, the balance net of actual consumption, unaffected by open lease holds (credit_remaining plus credit_reserved). The number to display to end users
    /// </summary>
    [JsonPropertyName("credit_settled")]
    public double? CreditSettled { get; set; }

    /// <summary>
    /// If the company has a credit-based entitlement for this feature, the total credit amount
    /// </summary>
    [JsonPropertyName("credit_total")]
    public double? CreditTotal { get; set; }

    /// <summary>
    /// If the company has a credit-based entitlement for this feature, the amount of credit used
    /// </summary>
    [JsonPropertyName("credit_used")]
    public double? CreditUsed { get; set; }

    /// <summary>
    /// If the feature is event-based, the name of the event tracked for usage
    /// </summary>
    [JsonPropertyName("event_name")]
    public string? EventName { get; set; }

    /// <summary>
    /// For event-based or credit-metered feature entitlements, the event subtype whose usage is tracked
    /// </summary>
    [JsonPropertyName("event_subtype")]
    public string? EventSubtype { get; set; }

    /// <summary>
    /// The ID of the feature
    /// </summary>
    [JsonPropertyName("feature_id")]
    public required string FeatureId { get; set; }

    /// <summary>
    /// The key of the flag associated with the feature
    /// </summary>
    [JsonPropertyName("feature_key")]
    public required string FeatureKey { get; set; }

    /// <summary>
    /// For event-based feature entitlements, the period over which usage is tracked. Deprecated for credit-based entitlements, whose period is not tied to the credit grant; use credit_reset_at instead
    /// </summary>
    [JsonPropertyName("metric_period")]
    public RulesengineMetricPeriod? MetricPeriod { get; set; }

    /// <summary>
    /// For event-based feature entitlements, when the usage period will reset. Not meaningful for credit-based entitlements, whose period is not tied to the credit grant; use credit_reset_at instead
    /// </summary>
    [JsonPropertyName("metric_reset_at")]
    public DateTime? MetricResetAt { get; set; }

    /// <summary>
    /// For event-based feature entitlements that have a monthly period, whether that monthly reset is based on the calendar month or a billing cycle. Deprecated for credit-based entitlements, whose period is not tied to the credit grant; use credit_reset_at instead
    /// </summary>
    [JsonPropertyName("month_reset")]
    public RulesengineMetricPeriodMonthReset? MonthReset { get; set; }

    /// <summary>
    /// If the company has a credit-based entitlement for this feature, the credit cost per unit of each quantity an event carries, keyed by quantity key (per token for inference features). Absent when the entitlement prices requests only
    /// </summary>
    [JsonPropertyName("quantity_rates")]
    public Dictionary<string, double>? QuantityRates { get; set; }

    /// <summary>
    /// For usage-based pricing, the soft limit for overage charges or the next tier boundary
    /// </summary>
    [JsonPropertyName("soft_limit")]
    public long? SoftLimit { get; set; }

    /// <summary>
    /// If the company has a numeric entitlement for this feature, the current usage amount. Deprecated for credit-based entitlements, where it counts events over metric_period rather than credits; use credit_used instead
    /// </summary>
    [JsonPropertyName("usage")]
    public long? Usage { get; set; }

    /// <summary>
    /// The type of the entitlement value
    /// </summary>
    [JsonPropertyName("value_type")]
    public required RulesengineEntitlementValueType ValueType { get; set; }

    /// <summary>
    /// Customer-defined usage warning thresholds configured on this entitlement
    /// </summary>
    [JsonPropertyName("warning_tiers")]
    public IEnumerable<RulesengineWarningTier>? WarningTiers { get; set; }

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
