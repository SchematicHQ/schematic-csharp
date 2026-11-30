using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using SchematicHQ.Client.Core;

namespace SchematicHQ.Client;

[Serializable]
public record ZuoraIntegrationConfig : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// REST endpoint of the connected Zuora tenant, such as https://rest.zuora.com
    /// </summary>
    [JsonPropertyName("base_url")]
    public string? BaseUrl { get; set; }

    /// <summary>
    /// The callout signing secret's first three characters followed by ten asterisks; absent when no secret is set
    /// </summary>
    [JsonPropertyName("callout_signing_secret_masked")]
    public string? CalloutSigningSecretMasked { get; set; }

    /// <summary>
    /// When the callout signing secret was last set; absent when no secret is set
    /// </summary>
    [JsonPropertyName("callout_signing_secret_set_at")]
    public DateTime? CalloutSigningSecretSetAt { get; set; }

    /// <summary>
    /// OAuth client ID Schematic uses to authenticate with the Zuora tenant
    /// </summary>
    [JsonPropertyName("client_id")]
    public string? ClientId { get; set; }

    /// <summary>
    /// Whether a callout signing secret is set. The secret itself is never returned.
    /// </summary>
    [JsonPropertyName("has_callout_signing_secret")]
    public required bool HasCalloutSigningSecret { get; set; }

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
