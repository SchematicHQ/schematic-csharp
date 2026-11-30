using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using SchematicHQ.Client.Core;

namespace SchematicHQ.Client;

[JsonConverter(typeof(DiscountDuration.DiscountDurationSerializer))]
[Serializable]
public readonly record struct DiscountDuration : IStringEnum
{
    public static readonly DiscountDuration Forever = new(Values.Forever);

    public static readonly DiscountDuration Once = new(Values.Once);

    public static readonly DiscountDuration Repeating = new(Values.Repeating);

    public DiscountDuration(string value)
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
    public static DiscountDuration FromCustom(string value)
    {
        return new DiscountDuration(value);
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

    public static bool operator ==(DiscountDuration value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(DiscountDuration value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(DiscountDuration value) => value.Value;

    public static explicit operator DiscountDuration(string value) => new(value);

    internal class DiscountDurationSerializer : JsonConverter<DiscountDuration>
    {
        public override DiscountDuration Read(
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
            return new DiscountDuration(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            DiscountDuration value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override DiscountDuration ReadAsPropertyName(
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
            return new DiscountDuration(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            DiscountDuration value,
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
        public const string Forever = "forever";

        public const string Once = "once";

        public const string Repeating = "repeating";
    }
}
