using global::System.Text.Json.Serialization;
using SchematicHQ.Client.Core;

namespace SchematicHQ.Client;

[Serializable]
public record CreatePlanGroupRequestBody
{
    [JsonPropertyName("add_on_compatibilities")]
    public IEnumerable<CompatiblePlans>? AddOnCompatibilities { get; set; }

    /// <summary>
    /// Use OrderedAddOns instead
    /// </summary>
    [JsonPropertyName("add_on_ids")]
    public IEnumerable<string> AddOnIds { get; set; } = new List<string>();

    [JsonPropertyName("checkout_bundle_purchase_behavior")]
    public CheckoutBundlePurchaseBehavior? CheckoutBundlePurchaseBehavior { get; set; }

    [JsonPropertyName("checkout_collect_address")]
    public required bool CheckoutCollectAddress { get; set; }

    [JsonPropertyName("checkout_collect_email")]
    public required bool CheckoutCollectEmail { get; set; }

    [JsonPropertyName("checkout_collect_phone")]
    public required bool CheckoutCollectPhone { get; set; }

    [JsonPropertyName("checkout_collect_tax_id")]
    public required bool CheckoutCollectTaxId { get; set; }

    [JsonPropertyName("custom_checkout_fields")]
    public IEnumerable<CheckoutFieldInput>? CustomCheckoutFields { get; set; }

    [JsonPropertyName("custom_plan_config")]
    public CustomPlanConfig? CustomPlanConfig { get; set; }

    [JsonPropertyName("custom_plan_id")]
    public string? CustomPlanId { get; set; }

    [JsonPropertyName("enable_tax_collection")]
    public required bool EnableTaxCollection { get; set; }

    [JsonPropertyName("fallback_plan_id")]
    public string? FallbackPlanId { get; set; }

    [JsonPropertyName("initial_plan_id")]
    public string? InitialPlanId { get; set; }

    [JsonPropertyName("initial_plan_price_id")]
    public string? InitialPlanPriceId { get; set; }

    [JsonPropertyName("opt_in_enabled")]
    public required bool OptInEnabled { get; set; }

    [JsonPropertyName("opt_in_text")]
    public string? OptInText { get; set; }

    [JsonPropertyName("opt_in_title")]
    public string? OptInTitle { get; set; }

    [JsonPropertyName("ordered_add_ons")]
    public IEnumerable<OrderedPlansInGroup> OrderedAddOns { get; set; } =
        new List<OrderedPlansInGroup>();

    [JsonPropertyName("ordered_bundle_list")]
    public IEnumerable<PlanGroupBundleOrder> OrderedBundleList { get; set; } =
        new List<PlanGroupBundleOrder>();

    [JsonPropertyName("ordered_plans")]
    public IEnumerable<OrderedPlansInGroup> OrderedPlans { get; set; } =
        new List<OrderedPlansInGroup>();

    [JsonPropertyName("prevent_downgrades_when_over_limit")]
    public required bool PreventDowngradesWhenOverLimit { get; set; }

    [JsonPropertyName("prevent_self_service_downgrade")]
    public required bool PreventSelfServiceDowngrade { get; set; }

    [JsonPropertyName("prevent_self_service_downgrade_button_text")]
    public string? PreventSelfServiceDowngradeButtonText { get; set; }

    [JsonPropertyName("prevent_self_service_downgrade_url")]
    public string? PreventSelfServiceDowngradeUrl { get; set; }

    [JsonPropertyName("proration_behavior")]
    public required ProrationBehavior ProrationBehavior { get; set; }

    [JsonPropertyName("scheduled_downgrade_behavior")]
    public ScheduledDowngradeConfigBehavior? ScheduledDowngradeBehavior { get; set; }

    [JsonPropertyName("scheduled_downgrade_prevent_when_over_limit")]
    public bool? ScheduledDowngradePreventWhenOverLimit { get; set; }

    [JsonPropertyName("show_as_monthly_prices")]
    public required bool ShowAsMonthlyPrices { get; set; }

    [JsonPropertyName("show_credits")]
    public required bool ShowCredits { get; set; }

    [JsonPropertyName("show_estimated_total")]
    public required bool ShowEstimatedTotal { get; set; }

    [JsonPropertyName("show_feature_description")]
    public required bool ShowFeatureDescription { get; set; }

    [JsonPropertyName("show_hard_limit")]
    public required bool ShowHardLimit { get; set; }

    [JsonPropertyName("show_period_toggle")]
    public required bool ShowPeriodToggle { get; set; }

    [JsonPropertyName("show_zero_price_as_free")]
    public required bool ShowZeroPriceAsFree { get; set; }

    [JsonPropertyName("sync_customer_billing_details")]
    public required bool SyncCustomerBillingDetails { get; set; }

    [JsonPropertyName("trial_days")]
    public long? TrialDays { get; set; }

    [JsonPropertyName("trial_eligibility_per_plan")]
    public bool? TrialEligibilityPerPlan { get; set; }

    [JsonPropertyName("trial_expiry_plan_id")]
    public string? TrialExpiryPlanId { get; set; }

    [JsonPropertyName("trial_expiry_plan_price_id")]
    public string? TrialExpiryPlanPriceId { get; set; }

    [JsonPropertyName("trial_payment_method_required")]
    public bool? TrialPaymentMethodRequired { get; set; }

    [JsonPropertyName("upgrade_activation")]
    public UpgradeActivation? UpgradeActivation { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
