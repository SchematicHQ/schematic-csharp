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
    /// The company_type label written to each Zuora account's company
    /// </summary>
    [JsonPropertyName("account_company_type")]
    public string? AccountCompanyType { get; set; }

    /// <summary>
    /// REST endpoint of the connected Zuora tenant, such as https://rest.zuora.com
    /// </summary>
    [JsonPropertyName("base_url")]
    public string? BaseUrl { get; set; }

    /// <summary>
    /// Why the last attempt to create the payment and order callouts in Zuora failed; absent once one succeeds
    /// </summary>
    [JsonPropertyName("callout_setup_error")]
    public ZuoraIntegrationConfigCalloutSetupError? CalloutSetupError { get; set; }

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
    /// The company_type label written to child companies, from keyed subscriptions or child Zuora accounts
    /// </summary>
    [JsonPropertyName("child_company_type")]
    public string? ChildCompanyType { get; set; }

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

    /// <summary>
    /// Whether imports create child companies: one for each Zuora child account at any level, under its top-level account, and one for each subscription_company_key_field value
    /// </summary>
    [JsonPropertyName("import_account_hierarchy")]
    public bool? ImportAccountHierarchy { get; set; }

    /// <summary>
    /// The Zuora subscription field whose value keys the child company a subscription imports onto. Applies only when import_account_hierarchy is true; otherwise subscriptions import onto their account's company.
    /// </summary>
    [JsonPropertyName("subscription_company_key_field")]
    public string? SubscriptionCompanyKeyField { get; set; }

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
