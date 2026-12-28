using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using SchematicHQ.Client.Core;

namespace SchematicHQ.Client;

[Serializable]
public record BillingSettingsResponseData : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Who the invoices Schematic issues come from. Null until set.
    /// </summary>
    [JsonPropertyName("business_details")]
    public BusinessDetailsResponseData? BusinessDetails { get; set; }

    [JsonPropertyName("default_collector")]
    public required Collector DefaultCollector { get; set; }

    [JsonPropertyName("default_provider_type")]
    public BillingProviderType? DefaultProviderType { get; set; }

    /// <summary>
    /// Who Schematic emails each invoice it finalizes to: the billing email on the invoice, or no one.
    /// </summary>
    [JsonPropertyName("invoice_email_mode")]
    public required InvoiceEmailMode InvoiceEmailMode { get; set; }

    /// <summary>
    /// Where a payer's reply to an invoice email goes. Null until set.
    /// </summary>
    [JsonPropertyName("invoice_reply_to_email")]
    public string? InvoiceReplyToEmail { get; set; }

    /// <summary>
    /// Printed under the total of each invoice Schematic issues. Null until set.
    /// </summary>
    [JsonPropertyName("payment_instructions")]
    public string? PaymentInstructions { get; set; }

    /// <summary>
    /// Whether Schematic can bill new plans in this environment.
    /// </summary>
    [JsonPropertyName("schematic_billing_enabled")]
    public required bool SchematicBillingEnabled { get; set; }

    [JsonIgnore]
    public ReadOnlyAdditionalProperties AdditionalProperties { get; private set; } = new();

    void IJsonOnDeserialized.OnDeserialized() =>
        AdditionalProperties.CopyFromExtensionData(_extensionData);

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
