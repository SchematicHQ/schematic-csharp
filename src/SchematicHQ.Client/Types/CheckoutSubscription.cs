using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using SchematicHQ.Client.Core;

namespace SchematicHQ.Client;

[Serializable]
public record CheckoutSubscription : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("access_revoked_at")]
    public DateTime? AccessRevokedAt { get; set; }

    [JsonPropertyName("application_id")]
    public string? ApplicationId { get; set; }

    [JsonPropertyName("cancel_at")]
    public long? CancelAt { get; set; }

    [JsonPropertyName("cancel_at_period_end")]
    public required bool CancelAtPeriodEnd { get; set; }

    [JsonPropertyName("company_id")]
    public string? CompanyId { get; set; }

    [JsonPropertyName("confirm_payment_intent_client_secret")]
    public string? ConfirmPaymentIntentClientSecret { get; set; }

    [JsonPropertyName("confirm_payment_intent_id")]
    public string? ConfirmPaymentIntentId { get; set; }

    [JsonPropertyName("created_at")]
    public required DateTime CreatedAt { get; set; }

    [JsonPropertyName("currency")]
    public required Currency Currency { get; set; }

    [JsonPropertyName("customer_external_id")]
    public required string CustomerExternalId { get; set; }

    [JsonPropertyName("default_payment_method_id")]
    public string? DefaultPaymentMethodId { get; set; }

    [JsonPropertyName("expired_at")]
    public DateTime? ExpiredAt { get; set; }

    /// <summary>
    /// Set while the billing provider holds the change until its payment succeeds. The hold lapses at this time, and nothing has changed yet.
    /// </summary>
    [JsonPropertyName("held_until")]
    public DateTime? HeldUntil { get; set; }

    [JsonPropertyName("id")]
    public required string Id { get; set; }

    [JsonPropertyName("interval")]
    public required string Interval { get; set; }

    [JsonPropertyName("invoice_id")]
    public string? InvoiceId { get; set; }

    [JsonPropertyName("invoice_url")]
    public string? InvoiceUrl { get; set; }

    [JsonPropertyName("metadata")]
    public Dictionary<string, object?>? Metadata { get; set; }

    [JsonPropertyName("pause_behavior")]
    public BillingSubscriptionPauseBehavior? PauseBehavior { get; set; }

    [JsonPropertyName("pause_resumes_at")]
    public long? PauseResumesAt { get; set; }

    [JsonPropertyName("paused_at")]
    public DateTime? PausedAt { get; set; }

    [JsonPropertyName("payment_failure")]
    public PaymentFailureResponseData? PaymentFailure { get; set; }

    [JsonPropertyName("period_end")]
    public required long PeriodEnd { get; set; }

    [JsonPropertyName("period_start")]
    public required long PeriodStart { get; set; }

    [JsonPropertyName("provider_type")]
    public required BillingProviderType ProviderType { get; set; }

    [JsonPropertyName("status")]
    public required string Status { get; set; }

    [JsonPropertyName("subscription_external_id")]
    public required string SubscriptionExternalId { get; set; }

    [JsonPropertyName("total_price")]
    public required long TotalPrice { get; set; }

    [JsonPropertyName("trial_end")]
    public long? TrialEnd { get; set; }

    [JsonPropertyName("trial_end_setting")]
    public BillingSubscriptionTrialEndSetting? TrialEndSetting { get; set; }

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
