using global::System.Text.Json.Serialization;
using SchematicHQ.Client.Core;

namespace SchematicHQ.Client;

[Serializable]
public record UpsertZuoraCreditBundleMappingRequestBody
{
    /// <summary>
    /// The credit bundle a payment for the rate plan grants
    /// </summary>
    [JsonPropertyName("credit_bundle_id")]
    public required string CreditBundleId { get; set; }

    /// <summary>
    /// ID of the Zuora product rate plan the credit bundle is sold as
    /// </summary>
    [JsonPropertyName("rate_plan_id")]
    public required string RatePlanId { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
