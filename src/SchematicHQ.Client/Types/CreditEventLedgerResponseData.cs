using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using SchematicHQ.Client.Core;

namespace SchematicHQ.Client;

[Serializable]
public record CreditEventLedgerResponseData : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("amount")]
    public required double Amount { get; set; }

    [JsonPropertyName("auto_topup_log_id")]
    public string? AutoTopupLogId { get; set; }

    [JsonPropertyName("billing_credit_bundle_id")]
    public string? BillingCreditBundleId { get; set; }

    [JsonPropertyName("billing_credit_id")]
    public string? BillingCreditId { get; set; }

    /// <summary>
    /// The part of the draw this row covers: one line per priced quantity, including the request line, summing to the row amount. When one of the entitlement's per-model rates priced the draw, every line carries that rate's provider and model; both are absent when the default rates priced it. Set on inference-driven draws only.
    /// </summary>
    [JsonPropertyName("burn_breakdown")]
    public IEnumerable<CreditBurnBreakdownLine>? BurnBreakdown { get; set; }

    [JsonPropertyName("company")]
    public CompanyLedgerResponseData? Company { get; set; }

    [JsonPropertyName("company_id")]
    public required string CompanyId { get; set; }

    /// <summary>
    /// The inference call's cost as a decimal amount in cost_currency (dollars, not cents, for usd). Absent unless one priced inference event drew the row. A draw that spans several grants repeats the whole cost on each row.
    /// </summary>
    [JsonPropertyName("cost")]
    public string? Cost { get; set; }

    /// <summary>
    /// Lowercase ISO currency code for cost. Absent when cost is.
    /// </summary>
    [JsonPropertyName("cost_currency")]
    public string? CostCurrency { get; set; }

    [JsonPropertyName("credit")]
    public BillingCreditLedgerResponseData? Credit { get; set; }

    [JsonPropertyName("credit_name")]
    public required string CreditName { get; set; }

    [JsonPropertyName("currency")]
    public Currency? Currency { get; set; }

    [JsonPropertyName("environment_id")]
    public required string EnvironmentId { get; set; }

    [JsonPropertyName("event_at")]
    public required DateTime EventAt { get; set; }

    [JsonPropertyName("event_id")]
    public required string EventId { get; set; }

    [JsonPropertyName("event_ids")]
    public IEnumerable<string> EventIds { get; set; } = new List<string>();

    [JsonPropertyName("event_type")]
    public required CreditEventType EventType { get; set; }

    [JsonPropertyName("expiry_type")]
    public BillingCreditExpiryType? ExpiryType { get; set; }

    [JsonPropertyName("expiry_unit")]
    public BillingCreditExpiryUnit? ExpiryUnit { get; set; }

    [JsonPropertyName("expiry_unit_count")]
    public long? ExpiryUnitCount { get; set; }

    [JsonPropertyName("feature")]
    public FeatureLedgerResponseData? Feature { get; set; }

    [JsonPropertyName("feature_id")]
    public string? FeatureId { get; set; }

    [JsonPropertyName("from_grant_id")]
    public string? FromGrantId { get; set; }

    [JsonPropertyName("grant_expires_at")]
    public DateTime? GrantExpiresAt { get; set; }

    [JsonPropertyName("grant_id")]
    public string? GrantId { get; set; }

    [JsonPropertyName("grant_quantity")]
    public double? GrantQuantity { get; set; }

    [JsonPropertyName("grant_quantity_remaining")]
    public double? GrantQuantityRemaining { get; set; }

    [JsonPropertyName("grant_reason")]
    public BillingCreditGrantReason? GrantReason { get; set; }

    [JsonPropertyName("grant_valid_from")]
    public DateTime? GrantValidFrom { get; set; }

    [JsonPropertyName("kind")]
    public required CreditLedgerEntryKind Kind { get; set; }

    [JsonPropertyName("plan_id")]
    public string? PlanId { get; set; }

    [JsonPropertyName("quantity_consumed")]
    public double? QuantityConsumed { get; set; }

    [JsonPropertyName("quantity_remaining_at_zero_out")]
    public double? QuantityRemainingAtZeroOut { get; set; }

    /// <summary>
    /// Always 0. Use source_id_string.
    /// </summary>
    [JsonPropertyName("source_id")]
    public required long SourceId { get; set; }

    [JsonPropertyName("source_id_string")]
    public string? SourceIdString { get; set; }

    [JsonPropertyName("source_type")]
    public CreditLedgerSourceType? SourceType { get; set; }

    [JsonPropertyName("to_grant_id")]
    public string? ToGrantId { get; set; }

    [JsonPropertyName("transfer_reason")]
    public CreditTransferReason? TransferReason { get; set; }

    [JsonPropertyName("usage_event_id")]
    public string? UsageEventId { get; set; }

    [JsonPropertyName("usage_reason")]
    public CreditUsageReason? UsageReason { get; set; }

    [JsonPropertyName("user_id")]
    public string? UserId { get; set; }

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
