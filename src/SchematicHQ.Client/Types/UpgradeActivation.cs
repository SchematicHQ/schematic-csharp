using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using SchematicHQ.Client.Core;

namespace SchematicHQ.Client;

[JsonConverter(typeof(UpgradeActivation.UpgradeActivationSerializer))]
[Serializable]
public readonly record struct UpgradeActivation : IStringEnum
{
    public static readonly UpgradeActivation Immediate = new(Values.Immediate);

    public static readonly UpgradeActivation OnPayment = new(Values.OnPayment);

    public UpgradeActivation(string value)
    {
        Value = value;
    }

    /// <summary>
    /// The string value of the enum.
    /// </summary>
    public string Value { get; }

    /// <summary>
    /// Create a string enum with the given value.
    /// </summary>
    public static UpgradeActivation FromCustom(string value)
    {
        return new UpgradeActivation(value);
    }

    public bool Equals(string? other)
    {
        return Value.Equals(other);
    }

    /// <summary>
    /// Returns the string value of the enum.
    /// </summary>
    public override string ToString()
    {
        return Value;
    }

    public static bool operator ==(UpgradeActivation value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(UpgradeActivation value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(UpgradeActivation value) => value.Value;

    public static explicit operator UpgradeActivation(string value) => new(value);

    internal class UpgradeActivationSerializer : JsonConverter<UpgradeActivation>
    {
        public override UpgradeActivation Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue =
                reader.GetString()
                ?? throw new global::System.Exception(
                    "The JSON value could not be read as a string."
                );
            return new UpgradeActivation(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            UpgradeActivation value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override UpgradeActivation ReadAsPropertyName(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue =
                reader.GetString()
                ?? throw new global::System.Exception(
                    "The JSON property name could not be read as a string."
                );
            return new UpgradeActivation(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            UpgradeActivation value,
            JsonSerializerOptions options
        )
        {
            writer.WritePropertyName(value.Value);
        }
    }

    /// <summary>
    /// Constant strings for enum values
    /// </summary>
    [Serializable]
    public static class Values
    {
        public const string Immediate = "immediate";

        public const string OnPayment = "on_payment";
    }
}
