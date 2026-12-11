using global::System.Text.Json.Serialization;
using SchematicHQ.Client.Core;

namespace SchematicHQ.Client;

[Serializable]
public record CreateCustomPlanRequestBody
{
    /// <summary>
    /// Who bills the plan: stripe or schematic. Schematic needs Schematic Billing on, and Stripe needs a Stripe connection that bills. Omit it to bill through the environment's default provider.
    /// </summary>
    [JsonPropertyName("billing_provider")]
    public BillingProviderType? BillingProvider { get; set; }

    [JsonPropertyName("company_id")]
    public required string CompanyId { get; set; }

    [JsonPropertyName("copied_from_plan_id")]
    public string? CopiedFromPlanId { get; set; }

    [JsonPropertyName("copied_price_id")]
    public string? CopiedPriceId { get; set; }

    [JsonPropertyName("description")]
    public string? Description { get; set; }

    [JsonPropertyName("icon")]
    public PlanIcon? Icon { get; set; }

    [JsonPropertyName("name")]
    public required string Name { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
