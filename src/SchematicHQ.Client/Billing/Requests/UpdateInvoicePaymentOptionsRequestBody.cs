using global::System.Text.Json.Serialization;
using SchematicHQ.Client.Core;

namespace SchematicHQ.Client;

[Serializable]
public record UpdateInvoicePaymentOptionsRequestBody
{
    /// <summary>
    /// Who collects the invoice: external, when you collect it yourself, or stripe_payments, which lets the customer pay by card from the invoice page and charges the card on the billing profile when there is one.
    /// </summary>
    [JsonPropertyName("collector")]
    public required Collector Collector { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
