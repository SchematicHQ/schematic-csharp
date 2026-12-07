using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using SchematicHQ.Client.Core;

namespace SchematicHQ.Client;

[JsonConverter(typeof(PaymentGatingSource.PaymentGatingSourceSerializer))]
[Serializable]
public readonly record struct PaymentGatingSource : IStringEnum
{
    public static readonly PaymentGatingSource Contract = new(Values.Contract);

    public static readonly PaymentGatingSource Plan = new(Values.Plan);

    public PaymentGatingSource(string value)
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
    public static PaymentGatingSource FromCustom(string value)
    {
        return new PaymentGatingSource(value);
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

    public static bool operator ==(PaymentGatingSource value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(PaymentGatingSource value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(PaymentGatingSource value) => value.Value;

    public static explicit operator PaymentGatingSource(string value) => new(value);

    internal class PaymentGatingSourceSerializer : JsonConverter<PaymentGatingSource>
    {
        public override PaymentGatingSource Read(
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
            return new PaymentGatingSource(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            PaymentGatingSource value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override PaymentGatingSource ReadAsPropertyName(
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
            return new PaymentGatingSource(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            PaymentGatingSource value,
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
        public const string Contract = "contract";

        public const string Plan = "plan";
    }
}
