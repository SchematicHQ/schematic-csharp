using global::System.Text.Json.Serialization;
using SchematicHQ.Client.Core;

namespace SchematicHQ.Client;

[Serializable]
public record CreateBillingSubscriptionRequestBody
{
    [JsonPropertyName("application_id")]
    public string? ApplicationId { get; set; }

    [JsonPropertyName("billing_cycle_anchor")]
    public DateTime? BillingCycleAnchor { get; set; }

    [JsonPropertyName("cancel_at")]
    public long? CancelAt { get; set; }

    [JsonPropertyName("cancel_at_period_end")]
    public required bool CancelAtPeriodEnd { get; set; }

    /// <summary>
    /// Why the provider canceled the subscription, such as payment_failed.
    /// </summary>
    [JsonPropertyName("cancellation_reason")]
    public string? CancellationReason { get; set; }

    [JsonPropertyName("company_id")]
    public string? CompanyId { get; set; }

    [JsonPropertyName("currency")]
    public required Currency Currency { get; set; }

    [JsonPropertyName("customer_external_id")]
    public required string CustomerExternalId { get; set; }

    [JsonPropertyName("default_payment_method_external_id")]
    public string? DefaultPaymentMethodExternalId { get; set; }

    [JsonPropertyName("default_payment_method_id")]
    public string? DefaultPaymentMethodId { get; set; }

    [JsonPropertyName("discounts")]
    public IEnumerable<BillingSubscriptionDiscount> Discounts { get; set; } =
        new List<BillingSubscriptionDiscount>();

    [JsonPropertyName("expired_at")]
    public required DateTime ExpiredAt { get; set; }

    [JsonPropertyName("interval")]
    public string? Interval { get; set; }

    [JsonPropertyName("metadata")]
    public Dictionary<string, object?>? Metadata { get; set; }

    /// <summary>
    /// How the provider treats invoices while payment collection is paused. Omit it to keep the current pause, send null to clear it, or send a behavior to set one.
    /// </summary>
    [JsonPropertyName("pause_behavior")]
    public BillingSubscriptionPauseBehavior? PauseBehavior { get; set; }

    [JsonPropertyName("pause_resumes_at")]
    public long? PauseResumesAt { get; set; }

    [JsonPropertyName("period_end")]
    public long? PeriodEnd { get; set; }

    [JsonPropertyName("period_start")]
    public long? PeriodStart { get; set; }

    [JsonPropertyName("product_external_ids")]
    public IEnumerable<BillingProductPricing> ProductExternalIds { get; set; } =
        new List<BillingProductPricing>();

    [JsonPropertyName("provider_type")]
    public BillingProviderType? ProviderType { get; set; }

    [JsonPropertyName("started_at")]
    public DateTime? StartedAt { get; set; }

    [JsonPropertyName("status")]
    public string? Status { get; set; }

    [JsonPropertyName("subscription_external_id")]
    public required string SubscriptionExternalId { get; set; }

    [JsonPropertyName("total_price")]
    public required long TotalPrice { get; set; }

    [JsonPropertyName("trial_end")]
    public long? TrialEnd { get; set; }

    [JsonPropertyName("trial_end_setting")]
    public BillingSubscriptionTrialEndSetting? TrialEndSetting { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
