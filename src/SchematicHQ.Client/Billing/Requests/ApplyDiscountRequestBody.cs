using global::System.Text.Json.Serialization;
using SchematicHQ.Client.Core;

namespace SchematicHQ.Client;

[Serializable]
public record ApplyDiscountRequestBody
{
    [JsonPropertyName("discount_id")]
    public required string DiscountId { get; set; }

    /// <summary>
    /// When the discount begins. Defaults to the subscription's next period.
    /// </summary>
    [JsonPropertyName("start")]
    public DiscountStart? Start { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
