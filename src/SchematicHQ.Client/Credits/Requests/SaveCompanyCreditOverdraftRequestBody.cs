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
    /// The most the company's balance may go below zero, in credits. Caps the plan's default and any limit the company sets itself; it never raises them. Omit to leave the admin limit as it is.
    /// </summary>
    [JsonPropertyName("overdraft_limit")]
    public double? OverdraftLimit { get; set; }

    /// <summary>
    /// Whether the company is billed in arrears for this credit. False stops usage at a zero balance; charges already accrued still invoice. Turning it off needs the plan's credit grant to allow it; turning it back on is always allowed. Omit to leave it as it is.
    /// </summary>
    [JsonPropertyName("postpaid_enabled")]
    public bool? PostpaidEnabled { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
