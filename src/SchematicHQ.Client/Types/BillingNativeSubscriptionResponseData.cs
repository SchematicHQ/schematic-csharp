using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using SchematicHQ.Client.Core;

namespace SchematicHQ.Client;

[Serializable]
public record BillingNativeSubscriptionResponseData : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The company's balance on its contract, in minor units of the currency. Below zero is credit the next invoice takes off what is due. Zero when the company has no billing profile.
    /// </summary>
    [JsonPropertyName("balance")]
    public required long Balance { get; set; }

    [JsonPropertyName("cancel_at")]
    public DateTime? CancelAt { get; set; }

    [JsonPropertyName("company_id")]
    public required string CompanyId { get; set; }

    [JsonPropertyName("currency")]
    public required Currency Currency { get; set; }

    /// <summary>
    /// Every discount the subscription has carried, oldest first, with where each is in its duration.
    /// </summary>
    [JsonPropertyName("discounts")]
    public IEnumerable<BillingAppliedDiscountResponseData> Discounts { get; set; } =
        new List<BillingAppliedDiscountResponseData>();

    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The lines in effect now.
    /// </summary>
    [JsonPropertyName("lines")]
    public IEnumerable<BillingNativeSubscriptionLineResponseData> Lines { get; set; } =
        new List<BillingNativeSubscriptionLineResponseData>();

    [JsonPropertyName("period_end")]
    public required DateTime PeriodEnd { get; set; }

    [JsonPropertyName("period_start")]
    public required DateTime PeriodStart { get; set; }

    /// <summary>
    /// Changes that take effect later, earliest first.
    /// </summary>
    [JsonPropertyName("scheduled_changes")]
    public IEnumerable<BillingNativeSubscriptionChangeResponseData> ScheduledChanges { get; set; } =
        new List<BillingNativeSubscriptionChangeResponseData>();

    [JsonPropertyName("started_at")]
    public DateTime? StartedAt { get; set; }

    /// <summary>
    /// The charges not yet invoiced on the company's contract. Null when the company has no billing profile.
    /// </summary>
    [JsonPropertyName("statement")]
    public BillingStatementResponseData? Statement { get; set; }

    [JsonPropertyName("status")]
    public required SubscriptionStatus Status { get; set; }

    /// <summary>
    /// The contract terms in force. Null when the company has no billing profile.
    /// </summary>
    [JsonPropertyName("terms")]
    public BillingInvoiceTermsResponseData? Terms { get; set; }

    /// <summary>
    /// When the subscription's trial ends, or ended. Null when it never had a trial.
    /// </summary>
    [JsonPropertyName("trial_end")]
    public DateTime? TrialEnd { get; set; }

    /// <summary>
    /// What happens when the trial ends: subscribe starts billing, cancel ends the subscription.
    /// </summary>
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
