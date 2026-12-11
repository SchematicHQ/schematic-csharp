using global::System.Text.Json.Serialization;
using SchematicHQ.Client.Core;

namespace SchematicHQ.Client;

[Serializable]
public record UpdateCompanyBillingDetailsRequestBody
{
    [JsonPropertyName("address")]
    public CustomerBillingAddress? Address { get; set; }

    [JsonPropertyName("email")]
    public string? Email { get; set; }

    /// <summary>
    /// The legal entity a Schematic invoice is addressed to, in place of the company name. A blank one clears it. Stripe does not receive it.
    /// </summary>
    [JsonPropertyName("legal_name")]
    public string? LegalName { get; set; }

    [JsonPropertyName("phone")]
    public string? Phone { get; set; }

    [JsonPropertyName("tax_id")]
    public TaxIdInput? TaxId { get; set; }

    [JsonPropertyName("values")]
    public IEnumerable<CheckoutFieldValue> Values { get; set; } = new List<CheckoutFieldValue>();

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
