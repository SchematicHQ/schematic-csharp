using global::System.Text.Json.Serialization;
using SchematicHQ.Client.Core;

namespace SchematicHQ.Client;

[Serializable]
public record RunIntegrationPartialRequestBody
{
    /// <summary>
    /// The resource types to import, such as products, customers or subscriptions.
    /// </summary>
    [JsonPropertyName("resource_types")]
    public IEnumerable<string> ResourceTypes { get; set; } = new List<string>();

    /// <summary>
    /// Import only records updated on or after this time. Zuora applies it to accounts and subscriptions; other integrations and catalogs ignore it. When omitted, everything is imported.
    /// </summary>
    [JsonPropertyName("since")]
    public DateTime? Since { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
