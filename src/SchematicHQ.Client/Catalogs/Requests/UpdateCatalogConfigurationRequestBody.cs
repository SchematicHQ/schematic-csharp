using global::System.Text.Json.Serialization;
using SchematicHQ.Client.Core;

namespace SchematicHQ.Client;

[Serializable]
public record UpdateCatalogConfigurationRequestBody
{
    /// <summary>
    /// Who bills this catalog's plans in the request environment: stripe or schematic. The catalog then offers only the plans, add-ons and credit bundles that provider bills, and plans that bill nothing. Send null to offer them all.
    /// </summary>
    [JsonPropertyName("billing_provider")]
    public BillingProviderType? BillingProvider { get; set; }

    /// <summary>
    /// Credit types buyers may purchase in any amount, one entry per credit type, replacing the request environment's rules. An empty list turns the rule off.
    /// </summary>
    [JsonPropertyName("custom_credit_amounts")]
    public IEnumerable<CatalogCustomCreditAmount>? CustomCreditAmounts { get; set; }

    [JsonPropertyName("custom_plan_cta_text")]
    public string? CustomPlanCtaText { get; set; }

    [JsonPropertyName("custom_plan_cta_url")]
    public string? CustomPlanCtaUrl { get; set; }

    [JsonPropertyName("custom_plan_id")]
    public string? CustomPlanId { get; set; }

    [JsonPropertyName("custom_plan_price_text")]
    public string? CustomPlanPriceText { get; set; }

    [JsonPropertyName("custom_plans_visible")]
    public bool? CustomPlansVisible { get; set; }

    [JsonPropertyName("ordered_add_ons")]
    public IEnumerable<CatalogConfigOrderedPlan>? OrderedAddOns { get; set; }

    [JsonPropertyName("ordered_bundles")]
    public IEnumerable<CatalogConfigOrderedBundle>? OrderedBundles { get; set; }

    [JsonPropertyName("ordered_plans")]
    public IEnumerable<CatalogConfigOrderedPlan>? OrderedPlans { get; set; }

    [JsonPropertyName("pricing_model")]
    public string? PricingModel { get; set; }

    [JsonPropertyName("pricing_url")]
    public string? PricingUrl { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
