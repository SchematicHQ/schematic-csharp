using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using SchematicHQ.Client.Core;

namespace SchematicHQ.Client;

/// <summary>
/// Why the last attempt to create the payment and order callouts in Zuora failed; absent once one succeeds
/// </summary>
[Serializable]
public record ZuoraIntegrationConfigCalloutSetupError : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The callout events Zuora refused, such as payment-changed and order-processed
    /// </summary>
    [JsonPropertyName("events")]
    public IEnumerable<string> Events { get; set; } = new List<string>();

    [JsonPropertyName("failed_at")]
    public required DateTime FailedAt { get; set; }

    /// <summary>
    /// What failed, in words fit to show the customer
    /// </summary>
    [JsonPropertyName("message")]
    public required string Message { get; set; }

    /// <summary>
    /// The reasons Zuora gave, as it worded them
    /// </summary>
    [JsonPropertyName("reasons")]
    public IEnumerable<string> Reasons { get; set; } = new List<string>();

    /// <summary>
    /// The HTTP status the failure stands for, such as 403 when the Zuora API user lacks permission
    /// </summary>
    [JsonPropertyName("status_code")]
    public int? StatusCode { get; set; }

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
