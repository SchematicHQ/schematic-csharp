using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using SchematicHQ.Client.Core;

namespace SchematicHQ.Client;

/// <summary>
/// Input parameters
/// </summary>
[Serializable]
public record CountCompaniesParams : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// If true, filter companies with an active subscription that is set to cancel at the end of the current period; if false, filter companies without one
    /// </summary>
    [JsonPropertyName("cancel_at_period_end")]
    public bool? CancelAtPeriodEnd { get; set; }

    /// <summary>
    /// Filter companies by their type label
    /// </summary>
    [JsonPropertyName("company_type")]
    public string? CompanyType { get; set; }

    /// <summary>
    /// Filter companies by one or more credit type IDs (each ID starts with bcrd_)
    /// </summary>
    [JsonPropertyName("credit_type_ids")]
    public IEnumerable<string>? CreditTypeIds { get; set; }

    /// <summary>
    /// If true, leave out companies that have a parent. Ignored when parent_id or ids is set.
    /// </summary>
    [JsonPropertyName("exclude_children")]
    public bool? ExcludeChildren { get; set; }

    /// <summary>
    /// If true, filter companies that have a pending scheduled downgrade; if false, filter companies that do not
    /// </summary>
    [JsonPropertyName("has_scheduled_downgrade")]
    public bool? HasScheduledDowngrade { get; set; }

    /// <summary>
    /// Filter companies by multiple company IDs (starts with comp_)
    /// </summary>
    [JsonPropertyName("ids")]
    public IEnumerable<string>? Ids { get; set; }

    /// <summary>
    /// Page limit (default 100)
    /// </summary>
    [JsonPropertyName("limit")]
    public long? Limit { get; set; }

    /// <summary>
    /// Filter companies that have monetized subscriptions
    /// </summary>
    [JsonPropertyName("monetized_subscriptions")]
    public bool? MonetizedSubscriptions { get; set; }

    /// <summary>
    /// Page offset (default 0)
    /// </summary>
    [JsonPropertyName("offset")]
    public long? Offset { get; set; }

    /// <summary>
    /// Filter to the children of this company (starts with comp_)
    /// </summary>
    [JsonPropertyName("parent_id")]
    public string? ParentId { get; set; }

    /// <summary>
    /// Filter companies by plan ID (starts with plan_)
    /// </summary>
    [JsonPropertyName("plan_id")]
    public string? PlanId { get; set; }

    /// <summary>
    /// Filter companies by one or more plan IDs (each ID starts with plan_)
    /// </summary>
    [JsonPropertyName("plan_ids")]
    public IEnumerable<string>? PlanIds { get; set; }

    /// <summary>
    /// Filter companies by plan version ID (starts with plvr_)
    /// </summary>
    [JsonPropertyName("plan_version_id")]
    public string? PlanVersionId { get; set; }

    /// <summary>
    /// Filter companies by one or more plan version IDs (each ID starts with plvr_). Takes precedence over plan_version_id when set.
    /// </summary>
    [JsonPropertyName("plan_version_ids")]
    public IEnumerable<string>? PlanVersionIds { get; set; }

    /// <summary>
    /// Filter companies assigned to a plan version that is no longer published, meaning the plan has since moved on to a newer version
    /// </summary>
    [JsonPropertyName("plan_version_unpublished")]
    public bool? PlanVersionUnpublished { get; set; }

    /// <summary>
    /// Search for companies by name, keys or string traits
    /// </summary>
    [JsonPropertyName("q")]
    public string? Q { get; set; }

    /// <summary>
    /// Column to sort by (e.g. name, created_at, last_seen_at)
    /// </summary>
    [JsonPropertyName("sort_order_column")]
    public string? SortOrderColumn { get; set; }

    /// <summary>
    /// Direction to sort by (asc or desc)
    /// </summary>
    [JsonPropertyName("sort_order_direction")]
    public SortDirection? SortOrderDirection { get; set; }

    /// <summary>
    /// Filter companies by one or more subscription statuses
    /// </summary>
    [JsonPropertyName("subscription_statuses")]
    public IEnumerable<SubscriptionStatus>? SubscriptionStatuses { get; set; }

    /// <summary>
    /// Filter companies by one or more subscription types
    /// </summary>
    [JsonPropertyName("subscription_types")]
    public IEnumerable<SubscriptionType>? SubscriptionTypes { get; set; }

    /// <summary>
    /// Filter companies that have an entitlement (plan entitlement or company override) for the specified feature ID
    /// </summary>
    [JsonPropertyName("with_entitlement_for")]
    public string? WithEntitlementFor { get; set; }

    /// <summary>
    /// Filter companies that have a subscription
    /// </summary>
    [JsonPropertyName("with_subscription")]
    public bool? WithSubscription { get; set; }

    /// <summary>
    /// Filter out companies that have an unexpired company override for the specified feature ID
    /// </summary>
    [JsonPropertyName("without_feature_override_for")]
    public string? WithoutFeatureOverrideFor { get; set; }

    /// <summary>
    /// Filter out companies that have a plan
    /// </summary>
    [JsonPropertyName("without_plan")]
    public bool? WithoutPlan { get; set; }

    /// <summary>
    /// Filter out companies that have a subscription
    /// </summary>
    [JsonPropertyName("without_subscription")]
    public bool? WithoutSubscription { get; set; }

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
