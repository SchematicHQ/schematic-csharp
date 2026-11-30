using global::System.Text.Json.Serialization;
using SchematicHQ.Client.Core;

namespace SchematicHQ.Client;

[Serializable]
public record GetCompanyInferenceUsageRequest
{
    /// <summary>
    /// End of the window (exclusive). Pass together with start_time; when both are omitted, the company's current billing period is used
    /// </summary>
    [JsonIgnore]
    public DateTime? EndTime { get; set; }

    /// <summary>
    /// The inference event label to read, as set on an inference feature's event_subtype. Omit to read every label together
    /// </summary>
    [JsonIgnore]
    public string? EventSubtype { get; set; }

    /// <summary>
    /// Start of the window (inclusive). Pass together with end_time; when both are omitted, the company's current billing period is used
    /// </summary>
    [JsonIgnore]
    public DateTime? StartTime { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
