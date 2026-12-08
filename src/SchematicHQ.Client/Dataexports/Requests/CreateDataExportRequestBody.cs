using global::System.Text.Json.Serialization;
using SchematicHQ.Client.Core;

namespace SchematicHQ.Client;

[Serializable]
public record CreateDataExportRequestBody
{
    [JsonPropertyName("export_type")]
    public required DataExportType ExportType { get; set; }

    [JsonPropertyName("metadata")]
    public DataExportMetadata? Metadata { get; set; }

    /// <summary>
    /// Account member emails to notify when the export completes; empty means the artifact is only retrievable via the API
    /// </summary>
    [JsonPropertyName("notification_email_recipient_email_addresses")]
    public IEnumerable<string>? NotificationEmailRecipientEmailAddresses { get; set; }

    [JsonPropertyName("output_file_type")]
    public required DataExportOutputFileType OutputFileType { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
