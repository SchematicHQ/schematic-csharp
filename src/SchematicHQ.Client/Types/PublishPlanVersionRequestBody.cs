using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using SchematicHQ.Client.Core;

namespace SchematicHQ.Client;

[Serializable]
public record PublishPlanVersionRequestBody : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// When the company gets the plan. On a custom-plan first publish, charging the default payment method always activates on payment. On a custom-plan republish, on_payment is only accepted when the amendment is invoiced today (migration_strategy immediate, proration_behavior always_invoice, collection_method send_invoice): the company stays on its current version until that invoice is paid.
    /// </summary>
    [JsonPropertyName("activation_strategy")]
    public CustomPlanActivationStrategy? ActivationStrategy { get; set; }

    [JsonPropertyName("address")]
    public CustomerBillingAddress? Address { get; set; }

    /// <summary>
    /// When true, the subscription renews on the same date as the subscriptions billing_entity_id pays for, and the partial first period is billed pro rata unless prorate_first_period is false. Requires billing_entity_id, and can't be combined with billing_cycle_anchor. Only honored on a first publish that starts a subscription.
    /// </summary>
    [JsonPropertyName("align_with_billing_entity")]
    public bool? AlignWithBillingEntity { get; set; }

    /// <summary>
    /// The date the subscription's billing period renews on. Only honored on a first publish that starts a subscription.
    /// </summary>
    [JsonPropertyName("billing_cycle_anchor")]
    public DateTime? BillingCycleAnchor { get; set; }

    /// <summary>
    /// The company that pays for the subscription a custom plan's first publish starts. Must already have a Stripe customer. Only honored on a first publish that starts a subscription, and not when Schematic bills the company.
    /// </summary>
    [JsonPropertyName("billing_entity_id")]
    public string? BillingEntityId { get; set; }

    /// <summary>
    /// The date the contract term starts. A past date backdates the subscription so the first invoice covers the term from this date to the renewal date, and requires billing_cycle_anchor. A future date, at most a year away, holds the publish: the company stays on its current plan, and the subscription starts on that date, renews one billing period later and sends its first invoice then. A future date takes no billing_cycle_anchor, prorate_first_period, trial or charge_automatically, and needs a company with no subscription. For a plan billed by Schematic a future date is moved to 00:00 UTC on its day and takes no discounts. Only honored on a first publish that starts a subscription.
    /// </summary>
    [JsonPropertyName("billing_start_date")]
    public DateTime? BillingStartDate { get; set; }

    /// <summary>
    /// How a custom plan's invoice is collected. send_invoice issues it for the company to pay; charge_automatically charges the default payment method straight away. On a first publish, omitted charges the default payment method when the company has one and the first period is billed, and sends the invoice otherwise. On a republish, omitted means send_invoice, and it is only accepted with migration_strategy immediate and proration_behavior always_invoice.
    /// </summary>
    [JsonPropertyName("collection_method")]
    public BillingCollectionMethod? CollectionMethod { get; set; }

    /// <summary>
    /// Who collects payment on the company's invoices: external or stripe_payments. Only when Schematic bills the company. Applies to the company's billing profile. Omitted keeps the billing profile's collector, which a new profile takes from the account's billing settings.
    /// </summary>
    [JsonPropertyName("collector")]
    public Collector? Collector { get; set; }

    /// <summary>
    /// A Stripe coupon to apply. On a custom-plan republish it discounts the amendment invoice and is only used when that invoice is raised today; it must exist in Stripe. It is attached to the subscription, so a repeating or forever coupon also discounts the renewals that follow.
    /// </summary>
    [JsonPropertyName("coupon_external_id")]
    public string? CouponExternalId { get; set; }

    [JsonPropertyName("custom_field_values")]
    public IEnumerable<CheckoutFieldValue>? CustomFieldValues { get; set; }

    [JsonPropertyName("customer_email")]
    public string? CustomerEmail { get; set; }

    /// <summary>
    /// Payment terms in days. On a custom-plan republish they apply to the amendment invoice only, leave the subscription's renewal terms unchanged, and are only used when that invoice is raised today and sent rather than charged. Defaults to the subscription's terms.
    /// </summary>
    [JsonPropertyName("days_until_due")]
    public long? DaysUntilDue { get; set; }

    /// <summary>
    /// Discounts the subscription a custom plan's first publish starts carries from its first invoice, by discount_id or defined inline with new. Only when Schematic bills the company, and not with a trial.
    /// </summary>
    [JsonPropertyName("discounts")]
    public IEnumerable<SetDiscount>? Discounts { get; set; }

    /// <summary>
    /// When a custom plan that doesn't renew ends: the subscription is canceled, the company moves to the fallback plan, and no renewal invoice is raised. Required when the version's renewal_policy is expire_to_default, and refused otherwise. Moved back to the last renewal on or before it, which must leave at least one whole billing period. Only honored on a first publish that starts a subscription.
    /// </summary>
    [JsonPropertyName("end_date")]
    public DateTime? EndDate { get; set; }

    [JsonPropertyName("excluded_company_ids")]
    public IEnumerable<string> ExcludedCompanyIds { get; set; } = new List<string>();

    /// <summary>
    /// With payment_gating revoke_after, how many days past due an invoice may go before the company loses the plan. 0 revokes at once. Only when Schematic bills the company. Applies to the company's contract and never creates a plan version. Omitted keeps the contract's setting.
    /// </summary>
    [JsonPropertyName("gating_days")]
    public long? GatingDays { get; set; }

    /// <summary>
    /// The name invoices are addressed to in place of the company's name. Stored on the company's billing profile and printed on invoices Schematic issues. Only honored on a first publish that starts a subscription. Omitted or blank keeps the billing profile's legal name.
    /// </summary>
    [JsonPropertyName("legal_name")]
    public string? LegalName { get; set; }

    [JsonPropertyName("migration_strategy")]
    public required PlanVersionMigrationStrategy MigrationStrategy { get; set; }

    /// <summary>
    /// What happens to the company's access when an invoice passes its due date. keep_serving keeps the plan and marks the subscription past due. revoke_after takes the plan away after gating_days, only when Schematic bills the company. When Stripe bills it, follow_stripe leaves access to the subscription's status, as on a standard plan, and default follows the plan, which keeps serving on a custom plan. Applies to every invoice on the company's contract and never creates a plan version. Omitted keeps the contract's setting.
    /// </summary>
    [JsonPropertyName("payment_gating")]
    public PaymentGating? PaymentGating { get; set; }

    [JsonPropertyName("phone")]
    public string? Phone { get; set; }

    /// <summary>
    /// When true, the partial period between the subscription starting and its renewal date is billed pro rata straight away. When false that period is free and no invoice is raised until the renewal date. Only applies alongside billing_cycle_anchor. Defaults to true.
    /// </summary>
    [JsonPropertyName("prorate_first_period")]
    public bool? ProrateFirstPeriod { get; set; }

    /// <summary>
    /// How Stripe handles the price difference when companies are migrated. With migration_strategy immediate, omitted means create_prorations. With end_of_billing_period only none is accepted and means the same as omitting it: the change lands on the renewal boundary, so there is nothing to prorate. With scheduled any value is accepted and omitted means none. Not accepted with leave.
    /// </summary>
    [JsonPropertyName("proration_behavior")]
    public MigrationProrationBehavior? ProrationBehavior { get; set; }

    /// <summary>
    /// A purchase order number printed on every invoice. Stored on the company's billing profile; when Stripe bills the company it is also added to the Stripe customer's invoice custom fields, at most 140 characters. Only honored on a first publish that starts a subscription. Omitted or blank keeps the billing profile's purchase order.
    /// </summary>
    [JsonPropertyName("purchase_order")]
    public string? PurchaseOrder { get; set; }

    /// <summary>
    /// Refuse the publish if any company would be migrated onto the new version
    /// </summary>
    [JsonPropertyName("require_no_migration")]
    public bool? RequireNoMigration { get; set; }

    /// <summary>
    /// When every company moves, for migration_strategy scheduled. Must be in the future; the migration runs within about a minute of this time. Not accepted with other strategies.
    /// </summary>
    [JsonPropertyName("scheduled_at")]
    public DateTime? ScheduledAt { get; set; }

    /// <summary>
    /// Whether Stripe emails the invoice when it is finalized. Defaults to true.
    /// </summary>
    [JsonPropertyName("send_invoice")]
    public bool? SendInvoice { get; set; }

    [JsonPropertyName("tax_id")]
    public TaxIdInput? TaxId { get; set; }

    /// <summary>
    /// Every tax ID printed on the company's invoices, replacing the ones it holds. Only honored on a first publish that starts a subscription. Not accepted with tax_id.
    /// </summary>
    [JsonPropertyName("tax_ids")]
    public IEnumerable<TaxIdInput>? TaxIds { get; set; }

    /// <summary>
    /// Which term a custom-plan republish covers. current_term, the default, changes the term the company is in. next_term starts a new term without prorating anything: with migration_strategy end_of_billing_period when the current term ends, or with scheduled on the last renewal on or before scheduled_at. A next term takes its own end_date (required when the version doesn't renew), collection_method, days_until_due, send_invoice and coupon_external_id, which apply to every invoice of the new term. Only for a custom plan billed through Stripe.
    /// </summary>
    [JsonPropertyName("term")]
    public PlanVersionTerm? Term { get; set; }

    /// <summary>
    /// Starts the custom plan with a trial that ends at this time. Nothing is invoiced until the trial ends, and the billing period renews from then. Only for a company Schematic bills itself, on a first publish that starts a subscription.
    /// </summary>
    [JsonPropertyName("trial_end")]
    public DateTime? TrialEnd { get; set; }

    /// <summary>
    /// What happens when the trial reaches its end date: subscribe starts billing, cancel moves the company off the plan. Defaults to subscribe. Requires trial_end.
    /// </summary>
    [JsonPropertyName("trial_end_behavior")]
    public BillingSubscriptionTrialEndSetting? TrialEndBehavior { get; set; }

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
