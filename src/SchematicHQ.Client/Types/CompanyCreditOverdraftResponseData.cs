using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using SchematicHQ.Client.Core;

namespace SchematicHQ.Client;

[Serializable]
public record CompanyCreditOverdraftResponseData : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The cap an admin set for this company, in credits; null when none is set. It only ever lowers the limit in force.
    /// </summary>
    [JsonPropertyName("admin_limit")]
    public double? AdminLimit { get; set; }

    /// <summary>
    /// Whether the company's plan lets it set its own overdraft limit for this credit.
    /// </summary>
    [JsonPropertyName("can_change_limit")]
    public required bool CanChangeLimit { get; set; }

    /// <summary>
    /// The limit the company set itself, in credits; null when it has not set one. Ignored while the plan doesn't let it choose, and capped by max_limit.
    /// </summary>
    [JsonPropertyName("company_limit")]
    public double? CompanyLimit { get; set; }

    [JsonPropertyName("credit_id")]
    public required string CreditId { get; set; }

    /// <summary>
    /// The currency postpaid_rate_per_unit is in.
    /// </summary>
    [JsonPropertyName("currency")]
    public Currency? Currency { get; set; }

    /// <summary>
    /// How far the balance is below zero, in credits.
    /// </summary>
    [JsonPropertyName("debt")]
    public required double Debt { get; set; }

    /// <summary>
    /// Who set overdraft_limit: the plan's default, the company, or an admin's cap.
    /// </summary>
    [JsonPropertyName("limit_source")]
    public required CreditOverdraftLimitSource LimitSource { get; set; }

    /// <summary>
    /// The highest overdraft limit the company may set, in credits: the plan's maximum, or the admin limit when lower; null when neither is set.
    /// </summary>
    [JsonPropertyName("max_limit")]
    public double? MaxLimit { get; set; }

    /// <summary>
    /// How far the balance may go below zero, in credits; null for no limit.
    /// </summary>
    [JsonPropertyName("overdraft_limit")]
    public double? OverdraftLimit { get; set; }

    /// <summary>
    /// The plan's overdraft limit for a company that has not set its own, in credits; null for no limit.
    /// </summary>
    [JsonPropertyName("plan_default_limit")]
    public double? PlanDefaultLimit { get; set; }

    /// <summary>
    /// The highest limit the plan lets a company choose, in credits, before any admin limit; null when the plan sets no maximum.
    /// </summary>
    [JsonPropertyName("plan_max_limit")]
    public double? PlanMaxLimit { get; set; }

    /// <summary>
    /// Amount charged per credit consumed past zero, in the currency's minor unit.
    /// </summary>
    [JsonPropertyName("postpaid_rate_per_unit")]
    public long? PostpaidRatePerUnit { get; set; }

    /// <summary>
    /// Decimal form of postpaid_rate_per_unit, for rates finer than one minor unit.
    /// </summary>
    [JsonPropertyName("postpaid_rate_per_unit_decimal")]
    public string? PostpaidRatePerUnitDecimal { get; set; }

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
