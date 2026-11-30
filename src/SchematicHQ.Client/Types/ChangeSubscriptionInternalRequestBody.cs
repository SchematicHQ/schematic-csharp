using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using SchematicHQ.Client.Core;

namespace SchematicHQ.Client;

[Serializable]
public record ChangeSubscriptionInternalRequestBody : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("add_on_ids")]
    public IEnumerable<UpdateAddOnRequestBody> AddOnIds { get; set; } =
        new List<UpdateAddOnRequestBody>();

    [JsonPropertyName("auto_topup_overrides")]
    public IEnumerable<UpdateAutoTopupOverrideRequestBody> AutoTopupOverrides { get; set; } =
        new List<UpdateAutoTopupOverrideRequestBody>();

    [JsonPropertyName("billing_entity_id")]
    public string? BillingEntityId { get; set; }

    [JsonPropertyName("company_id")]
    public required string CompanyId { get; set; }

    [JsonPropertyName("coupon_external_id")]
    public string? CouponExternalId { get; set; }

    [JsonPropertyName("credit_bundles")]
    public IEnumerable<UpdateCreditBundleRequestBody> CreditBundles { get; set; } =
        new List<UpdateCreditBundleRequestBody>();

    /// <summary>
    /// ISO 4217 currency this cart is being built in. Prices are still selected by id; this records the intent, and a cart that prices in another currency is reported as a problem.
    /// </summary>
    [JsonPropertyName("currency")]
    public Currency? Currency { get; set; }

    /// <summary>
    /// Credits bought in a custom amount, each under a catalog's custom credit amount rule for that credit type.
    /// </summary>
    [JsonPropertyName("custom_credit_amounts")]
    public IEnumerable<UpdateCustomCreditAmountRequestBody> CustomCreditAmounts { get; set; } =
        new List<UpdateCustomCreditAmountRequestBody>();

    [JsonPropertyName("custom_field_values")]
    public IEnumerable<CheckoutFieldValue> CustomFieldValues { get; set; } =
        new List<CheckoutFieldValue>();

    [JsonPropertyName("new_plan_id")]
    public required string NewPlanId { get; set; }

    [JsonPropertyName("new_price_id")]
    public required string NewPriceId { get; set; }

    [JsonPropertyName("opt_in_accepted")]
    public bool? OptInAccepted { get; set; }

    [JsonPropertyName("pay_in_advance")]
    public IEnumerable<UpdatePayInAdvanceRequestBody> PayInAdvance { get; set; } =
        new List<UpdatePayInAdvanceRequestBody>();

    [JsonPropertyName("payment_method_id")]
    public string? PaymentMethodId { get; set; }

    [JsonPropertyName("promo_code")]
    public string? PromoCode { get; set; }

    [JsonPropertyName("skip_trial")]
    public required bool SkipTrial { get; set; }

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
