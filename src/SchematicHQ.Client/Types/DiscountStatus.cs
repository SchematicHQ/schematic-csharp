using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using SchematicHQ.Client.Core;

namespace SchematicHQ.Client;

[JsonConverter(typeof(DiscountStatus.DiscountStatusSerializer))]
[Serializable]
public readonly record struct DiscountStatus : IStringEnum
{
    public static readonly DiscountStatus Active = new(Values.Active);

    public static readonly DiscountStatus Ended = new(Values.Ended);

    public static readonly DiscountStatus Scheduled = new(Values.Scheduled);

    public static readonly DiscountStatus UsedUp = new(Values.UsedUp);

    public DiscountStatus(string value)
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
    public static DiscountStatus FromCustom(string value)
    {
        return new DiscountStatus(value);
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

    public static bool operator ==(DiscountStatus value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(DiscountStatus value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(DiscountStatus value) => value.Value;

    public static explicit operator DiscountStatus(string value) => new(value);

    internal class DiscountStatusSerializer : JsonConverter<DiscountStatus>
    {
        public override DiscountStatus Read(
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
            return new DiscountStatus(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            DiscountStatus value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override DiscountStatus ReadAsPropertyName(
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
            return new DiscountStatus(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            DiscountStatus value,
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
        public const string Active = "active";

        public const string Ended = "ended";

        public const string Scheduled = "scheduled";

        public const string UsedUp = "used_up";
    }
}
