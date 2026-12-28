using global::System.Text.Json.Serialization;
using SchematicHQ.Client.Core;

namespace SchematicHQ.Client;

[Serializable]
public record UpdateBillingSettingsRequestBody
{
    /// <summary>
    /// Who the invoices Schematic issues come from, printed on each one. They replace the details held, and a field left blank clears it. Left out, they stay as they are. An issued invoice keeps the details it was issued with.
    /// </summary>
    [JsonPropertyName("business_details")]
    public BusinessDetailsRequestBody? BusinessDetails { get; set; }

    [JsonPropertyName("default_collector")]
    public Collector? DefaultCollector { get; set; }

    /// <summary>
    /// The provider that bills new plans and contracts when nothing else names one. Stripe needs a Stripe connection that bills, and Schematic needs Schematic Billing on. Send null to use the connected provider.
    /// </summary>
    [JsonPropertyName("default_provider_type")]
    public BillingProviderType? DefaultProviderType { get; set; }

    /// <summary>
    /// Who Schematic emails each invoice it finalizes to. customer sends it to the billing email on the invoice and needs invoice_reply_to_email. none sends no invoice email. Left out, it stays as it is.
    /// </summary>
    [JsonPropertyName("invoice_email_mode")]
    public InvoiceEmailMode? InvoiceEmailMode { get; set; }

    /// <summary>
    /// Where a payer's reply to an invoice email goes. Send null to clear it, which needs invoice_email_mode to be none.
    /// </summary>
    [JsonPropertyName("invoice_reply_to_email")]
    public string? InvoiceReplyToEmail { get; set; }

    /// <summary>
    /// Free text printed under the total of each invoice Schematic issues, such as bank details. Send null to clear it.
    /// </summary>
    [JsonPropertyName("payment_instructions")]
    public string? PaymentInstructions { get; set; }

    /// <summary>
    /// Whether Schematic can bill new plans in this environment. Turning it off stops new Schematic-billed plans. Companies Schematic already bills stay on Schematic.
    /// </summary>
    [JsonPropertyName("schematic_billing_enabled")]
    public bool? SchematicBillingEnabled { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
