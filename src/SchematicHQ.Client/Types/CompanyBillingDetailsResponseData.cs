using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using SchematicHQ.Client.Core;

namespace SchematicHQ.Client;

[Serializable]
public record CompanyBillingDetailsResponseData : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("address")]
    public CompanyBillingAddressView? Address { get; set; }

    [JsonPropertyName("checkout_settings")]
    public required CompanyBillingCheckoutSettings CheckoutSettings { get; set; }

    [JsonPropertyName("custom_fields")]
    public IEnumerable<CheckoutFieldWithValue> CustomFields { get; set; } =
        new List<CheckoutFieldWithValue>();

    [JsonPropertyName("email")]
    public string? Email { get; set; }

    /// <summary>
    /// Whether the company has been sent an invoice, by Schematic or by Stripe. Drafts and upcoming previews don't count.
    /// </summary>
    [JsonPropertyName("invoiced")]
    public required bool Invoiced { get; set; }

    [JsonPropertyName("legal_name")]
    public string? LegalName { get; set; }

    [JsonPropertyName("phone")]
    public string? Phone { get; set; }

    /// <summary>
    /// The purchase order on the company's default billing profile, printed on every invoice.
    /// </summary>
    [JsonPropertyName("purchase_order")]
    public string? PurchaseOrder { get; set; }

    [JsonPropertyName("tax_ids")]
    public IEnumerable<CompanyTaxIdView> TaxIds { get; set; } = new List<CompanyTaxIdView>();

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
