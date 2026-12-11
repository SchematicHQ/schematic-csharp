using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using SchematicHQ.Client.Core;

namespace SchematicHQ.Client;

[Serializable]
public record CustomPlanBillingResponseData : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("activation_strategy")]
    public required CustomPlanActivationStrategy ActivationStrategy { get; set; }

    /// <summary>
    /// True while a first publish waits for its billing_start_date. No subscription exists yet, the company stays on its current plan, and the subscription starts on that date. Cancel it with the cancel endpoint.
    /// </summary>
    [JsonPropertyName("awaiting_start")]
    public required bool AwaitingStart { get; set; }

    /// <summary>
    /// The billing period renewal date pinned when the subscription started, when one was set. When no invoice exists yet, the first invoice is raised on this date.
    /// </summary>
    [JsonPropertyName("billing_cycle_anchor")]
    public DateTime? BillingCycleAnchor { get; set; }

    /// <summary>
    /// The company that pays for the subscription, when it isn't the plan's company. Null when the company pays for itself.
    /// </summary>
    [JsonPropertyName("billing_entity_id")]
    public string? BillingEntityId { get; set; }

    /// <summary>
    /// The date the contract term starts, when the operator pinned one. A past date was backdated onto the subscription so the first period runs from the contract date rather than from finalization. While awaiting_start is true, the date the subscription will start.
    /// </summary>
    [JsonPropertyName("billing_start_date")]
    public DateTime? BillingStartDate { get; set; }

    /// <summary>
    /// The checkout this billing record was created from, when it was created from one.
    /// </summary>
    [JsonPropertyName("checkout_id")]
    public string? CheckoutId { get; set; }

    /// <summary>
    /// How the invoices this record covers are collected: sent to the customer, or charged to the payment method on file.
    /// </summary>
    [JsonPropertyName("collection_method")]
    public required BillingCollectionMethod CollectionMethod { get; set; }

    [JsonPropertyName("company_id")]
    public required string CompanyId { get; set; }

    /// <summary>
    /// The Stripe coupon this record applies, when it has one.
    /// </summary>
    [JsonPropertyName("coupon_external_id")]
    public string? CouponExternalId { get; set; }

    [JsonPropertyName("created_at")]
    public required DateTime CreatedAt { get; set; }

    [JsonPropertyName("days_until_due")]
    public required long DaysUntilDue { get; set; }

    /// <summary>
    /// When a custom plan that doesn't renew ends: the renewal the subscription stops on and the company moves to the fallback plan. Null for a plan that renews.
    /// </summary>
    [JsonPropertyName("end_date")]
    public DateTime? EndDate { get; set; }

    [JsonPropertyName("external_invoice_id")]
    public string? ExternalInvoiceId { get; set; }

    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The plan version migration this amendment invoice belongs to. Null for a first publish or a plan assigned through Manage Plan.
    /// </summary>
    [JsonPropertyName("migration_id")]
    public string? MigrationId { get; set; }

    [JsonPropertyName("paid_at")]
    public DateTime? PaidAt { get; set; }

    /// <summary>
    /// The flow that created this billing record: a custom plan's first publish, an amendment of a live custom plan, or a standard plan assigned by invoice through Manage Plan.
    /// </summary>
    [JsonPropertyName("plan_billing_source")]
    public required PlanBillingSource PlanBillingSource { get; set; }

    [JsonPropertyName("plan_id")]
    public required string PlanId { get; set; }

    /// <summary>
    /// What the linked checkout still reports wrong, in the order found. Empty when there is no linked checkout or it completed cleanly.
    /// </summary>
    [JsonPropertyName("problems")]
    public IEnumerable<CheckoutProblemResponseData> Problems { get; set; } =
        new List<CheckoutProblemResponseData>();

    /// <summary>
    /// Whether the shortened period the renewal date created was billed pro rata when the subscription started. False means that period is free and the first invoice is the one raised on the renewal date.
    /// </summary>
    [JsonPropertyName("prorate_first_period")]
    public bool? ProrateFirstPeriod { get; set; }

    [JsonPropertyName("published_at")]
    public DateTime? PublishedAt { get; set; }

    [JsonPropertyName("send_invoice")]
    public required bool SendInvoice { get; set; }

    [JsonPropertyName("status")]
    public required CustomPlanBillingStatus Status { get; set; }

    [JsonPropertyName("stripe_invoice_url")]
    public string? StripeInvoiceUrl { get; set; }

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
