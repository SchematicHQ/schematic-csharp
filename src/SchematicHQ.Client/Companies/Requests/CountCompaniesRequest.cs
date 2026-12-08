using global::System.Text.Json.Serialization;
using SchematicHQ.Client.Core;

namespace SchematicHQ.Client;

[Serializable]
public record CountCompaniesRequest
{
    /// <summary>
    /// If true, filter companies with an active subscription that is set to cancel at the end of the current period; if false, filter companies without one
    /// </summary>
    [JsonIgnore]
    public bool? CancelAtPeriodEnd { get; set; }

    /// <summary>
    /// Filter companies by their type label
    /// </summary>
    [JsonIgnore]
    public string? CompanyType { get; set; }

    /// <summary>
    /// Filter companies by one or more credit type IDs (each ID starts with bcrd_)
    /// </summary>
    [JsonIgnore]
    public IEnumerable<string> CreditTypeIds { get; set; } = new List<string>();

    /// <summary>
    /// If true, leave out companies that have a parent. Ignored when parent_id or ids is set.
    /// </summary>
    [JsonIgnore]
    public bool? ExcludeChildren { get; set; }

    /// <summary>
    /// If true, filter companies that have a pending scheduled downgrade; if false, filter companies that do not
    /// </summary>
    [JsonIgnore]
    public bool? HasScheduledDowngrade { get; set; }

    /// <summary>
    /// Filter companies by multiple company IDs (starts with comp_)
    /// </summary>
    [JsonIgnore]
    public IEnumerable<string> Ids { get; set; } = new List<string>();

    /// <summary>
    /// Filter companies that have monetized subscriptions
    /// </summary>
    [JsonIgnore]
    public bool? MonetizedSubscriptions { get; set; }

    /// <summary>
    /// Filter to the children of this company (starts with comp_)
    /// </summary>
    [JsonIgnore]
    public string? ParentId { get; set; }

    /// <summary>
    /// Filter companies by plan ID (starts with plan_)
    /// </summary>
    [JsonIgnore]
    public string? PlanId { get; set; }

    /// <summary>
    /// Filter companies by one or more plan IDs (each ID starts with plan_)
    /// </summary>
    [JsonIgnore]
    public IEnumerable<string> PlanIds { get; set; } = new List<string>();

    /// <summary>
    /// Filter companies by plan version ID (starts with plvr_)
    /// </summary>
    [JsonIgnore]
    public string? PlanVersionId { get; set; }

    /// <summary>
    /// Filter companies by one or more plan version IDs (each ID starts with plvr_). Takes precedence over plan_version_id when set.
    /// </summary>
    [JsonIgnore]
    public IEnumerable<string> PlanVersionIds { get; set; } = new List<string>();

    /// <summary>
    /// Filter companies assigned to a plan version that is no longer published, meaning the plan has since moved on to a newer version
    /// </summary>
    [JsonIgnore]
    public bool? PlanVersionUnpublished { get; set; }

    /// <summary>
    /// Search for companies by name, keys or string traits
    /// </summary>
    [JsonIgnore]
    public string? Q { get; set; }

    /// <summary>
    /// Column to sort by (e.g. name, created_at, last_seen_at)
    /// </summary>
    [JsonIgnore]
    public string? SortOrderColumn { get; set; }

    /// <summary>
    /// Direction to sort by (asc or desc)
    /// </summary>
    [JsonIgnore]
    public SortDirection? SortOrderDirection { get; set; }

    /// <summary>
    /// Filter companies by one or more subscription statuses
    /// </summary>
    [JsonIgnore]
    public IEnumerable<SubscriptionStatus> SubscriptionStatuses { get; set; } =
        new List<SubscriptionStatus>();

    /// <summary>
    /// Filter companies by one or more subscription types
    /// </summary>
    [JsonIgnore]
    public IEnumerable<SubscriptionType> SubscriptionTypes { get; set; } =
        new List<SubscriptionType>();

    /// <summary>
    /// Filter companies that have an entitlement (plan entitlement or company override) for the specified feature ID
    /// </summary>
    [JsonIgnore]
    public string? WithEntitlementFor { get; set; }

    /// <summary>
    /// Filter out companies that have an unexpired company override for the specified feature ID
    /// </summary>
    [JsonIgnore]
    public string? WithoutFeatureOverrideFor { get; set; }

    /// <summary>
    /// Filter out companies that have a plan
    /// </summary>
    [JsonIgnore]
    public bool? WithoutPlan { get; set; }

    /// <summary>
    /// Filter out companies that have a subscription
    /// </summary>
    [JsonIgnore]
    public bool? WithoutSubscription { get; set; }

    /// <summary>
    /// Filter companies that have a subscription
    /// </summary>
    [JsonIgnore]
    public bool? WithSubscription { get; set; }

    /// <summary>
    /// Page limit (default 100)
    /// </summary>
    [JsonIgnore]
    public long? Limit { get; set; }

    /// <summary>
    /// Page offset (default 0)
    /// </summary>
    [JsonIgnore]
    public long? Offset { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
