using global::System.Text.Json.Serialization;
using SchematicHQ.Client.Core;

namespace SchematicHQ.Client;

[Serializable]
public record SetStripePaymentsOnlyRequestBody
{
    /// <summary>
    /// True to have Stripe only collect payments on the invoices Schematic issues. False to have Stripe bill as well.
    /// </summary>
    [JsonPropertyName("payments_only")]
    public bool? PaymentsOnly { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
