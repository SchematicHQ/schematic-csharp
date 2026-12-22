using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using SchematicHQ.Client.Core;

namespace SchematicHQ.Client;

/// <summary>
/// Exports the environment's plans and add-ons with their entitlements, features, flags, credit types and credit bundles as one CSV. A Record Type column names each row's kind, and only the columns that apply to it are filled. Each plan exports its published version, or its draft if it was never published, followed by that version's entitlements. Company-scoped custom plans are left out. Prices are in the currency's minor unit.
/// </summary>
[Serializable]
public record ConfigurationExportMetadata : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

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
