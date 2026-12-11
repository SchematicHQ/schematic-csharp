using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using SchematicHQ.Client.Core;

namespace SchematicHQ.Client;

[Serializable]
public record CompanyDetailResponseData : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("add_ons")]
    public IEnumerable<CompanyPlanWithBillingSubView> AddOns { get; set; } =
        new List<CompanyPlanWithBillingSubView>();

    [JsonPropertyName("billing_credit_balances")]
    public Dictionary<string, double>? BillingCreditBalances { get; set; }

    [JsonPropertyName("billing_email")]
    public string? BillingEmail { get; set; }

    [JsonPropertyName("billing_profile")]
    public CompanyBillingProfileResponseData? BillingProfile { get; set; }

    [JsonPropertyName("billing_profiles")]
    public IEnumerable<CompanyBillingProfileResponseData>? BillingProfiles { get; set; }

    [JsonPropertyName("billing_subscription")]
    public BillingSubscriptionView? BillingSubscription { get; set; }

    [JsonPropertyName("billing_subscriptions")]
    public IEnumerable<BillingSubscriptionView> BillingSubscriptions { get; set; } =
        new List<BillingSubscriptionView>();

    /// <summary>
    /// How many companies have this company as their parent.
    /// </summary>
    [JsonPropertyName("children_count")]
    public required long ChildrenCount { get; set; }

    /// <summary>
    /// A label for the kind of company this is, such as account or store.
    /// </summary>
    [JsonPropertyName("company_type")]
    public string? CompanyType { get; set; }

    [JsonPropertyName("created_at")]
    public required DateTime CreatedAt { get; set; }

    [JsonPropertyName("custom_plan_billings")]
    public IEnumerable<CustomPlanBillingResponseData> CustomPlanBillings { get; set; } =
        new List<CustomPlanBillingResponseData>();

    /// <summary>
    /// Entitlement rules from the company's custom plan, evaluated alongside the company's rules. Empty while an unpaid invoice has revoked the company's access.
    /// </summary>
    [JsonPropertyName("custom_plan_rules")]
    public IEnumerable<Rule> CustomPlanRules { get; set; } = new List<Rule>();

    [JsonPropertyName("default_payment_method")]
    public PaymentMethodResponseData? DefaultPaymentMethod { get; set; }

    [JsonPropertyName("entitlements")]
    public IEnumerable<FeatureEntitlement> Entitlements { get; set; } =
        new List<FeatureEntitlement>();

    [JsonPropertyName("entity_traits")]
    public IEnumerable<EntityTraitDetailResponseData> EntityTraits { get; set; } =
        new List<EntityTraitDetailResponseData>();

    [JsonPropertyName("environment_id")]
    public required string EnvironmentId { get; set; }

    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// Rules this company inherits from its parent company, evaluated alongside the company's own rules. Empty when it has no parent.
    /// </summary>
    [JsonPropertyName("inherited_rules")]
    public IEnumerable<Rule> InheritedRules { get; set; } = new List<Rule>();

    [JsonPropertyName("keys")]
    public IEnumerable<EntityKeyDetailResponseData> Keys { get; set; } =
        new List<EntityKeyDetailResponseData>();

    [JsonPropertyName("last_seen_at")]
    public DateTime? LastSeenAt { get; set; }

    [JsonPropertyName("logo_url")]
    public string? LogoUrl { get; set; }

    [JsonPropertyName("metrics")]
    public IEnumerable<CompanyEventPeriodMetricsResponseData> Metrics { get; set; } =
        new List<CompanyEventPeriodMetricsResponseData>();

    [JsonPropertyName("name")]
    public required string Name { get; set; }

    /// <summary>
    /// A custom plan's next term that couldn't be set up in Stripe: still unattached within a day of its start, or past its start without it. Null otherwise.
    /// </summary>
    [JsonPropertyName("next_term_failure")]
    public NextTermFailureResponseData? NextTermFailure { get; set; }

    /// <summary>
    /// The company this company belongs to. Null when it has no parent.
    /// </summary>
    [JsonPropertyName("parent")]
    public CompanyParentResponseData? Parent { get; set; }

    [JsonPropertyName("payment_methods")]
    public IEnumerable<PaymentMethodResponseData> PaymentMethods { get; set; } =
        new List<PaymentMethodResponseData>();

    [JsonPropertyName("pending_migration")]
    public PendingMigrationResponseData? PendingMigration { get; set; }

    [JsonPropertyName("plan")]
    public CompanyPlanWithBillingSubView? Plan { get; set; }

    [JsonPropertyName("plans")]
    public IEnumerable<GenericPreviewObject> Plans { get; set; } = new List<GenericPreviewObject>();

    [JsonPropertyName("rules")]
    public IEnumerable<Rule> Rules { get; set; } = new List<Rule>();

    [JsonPropertyName("scheduled_downgrade")]
    public ScheduledDowngradeResponseData? ScheduledDowngrade { get; set; }

    /// <summary>
    /// What the company's subscriptions disagree on, such as two base plans. Absent when they agree.
    /// </summary>
    [JsonPropertyName("subscription_conflicts")]
    public IEnumerable<SubscriptionConflictResponseData>? SubscriptionConflicts { get; set; }

    /// <summary>
    /// A map of trait names to trait values
    /// </summary>
    [JsonPropertyName("traits")]
    public Dictionary<string, object?>? Traits { get; set; }

    [JsonPropertyName("updated_at")]
    public required DateTime UpdatedAt { get; set; }

    [JsonPropertyName("user_count")]
    public required long UserCount { get; set; }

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
