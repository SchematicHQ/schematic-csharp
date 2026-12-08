using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using SchematicHQ.Client.Core;

namespace SchematicHQ.Client;

[Serializable]
public record BillingDiscountUsageResponseData : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The subscriptions the discount was applied to, newest first.
    /// </summary>
    [JsonPropertyName("applications")]
    public IEnumerable<BillingDiscountApplicationResponseData> Applications { get; set; } =
        new List<BillingDiscountApplicationResponseData>();

    /// <summary>
    /// The invoices the discount took money off, newest first.
    /// </summary>
    [JsonPropertyName("invoices")]
    public IEnumerable<BillingDiscountInvoiceResponseData> Invoices { get; set; } =
        new List<BillingDiscountInvoiceResponseData>();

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
