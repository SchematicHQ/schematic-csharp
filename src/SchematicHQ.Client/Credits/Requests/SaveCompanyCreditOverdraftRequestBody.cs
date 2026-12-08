using global::System.Text.Json.Serialization;
using SchematicHQ.Client.Core;

namespace SchematicHQ.Client;

[Serializable]
public record SaveCompanyCreditOverdraftRequestBody
{
    /// <summary>
    /// The company the limit applies to.
    /// </summary>
    [JsonPropertyName("company_id")]
    public required string CompanyId { get; set; }

    /// <summary>
    /// The credit the limit applies to.
    /// </summary>
    [JsonPropertyName("credit_id")]
    public required string CreditId { get; set; }

    /// <summary>
    /// The most the company's balance may go below zero, in credits. Caps the plan's default and any limit the company sets itself; it never raises them.
    /// </summary>
    [JsonPropertyName("overdraft_limit")]
    public double? OverdraftLimit { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
