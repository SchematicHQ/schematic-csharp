using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using SchematicHQ.Client.Core;

namespace SchematicHQ.Client;

[JsonConverter(typeof(DiscountTarget.DiscountTargetSerializer))]
[Serializable]
public readonly record struct DiscountTarget : IStringEnum
{
    public static readonly DiscountTarget Base = new(Values.Base);

    public static readonly DiscountTarget Line = new(Values.Line);

    public static readonly DiscountTarget Subscription = new(Values.Subscription);

    public DiscountTarget(string value)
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
    public static DiscountTarget FromCustom(string value)
    {
        return new DiscountTarget(value);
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

    public static bool operator ==(DiscountTarget value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(DiscountTarget value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(DiscountTarget value) => value.Value;

    public static explicit operator DiscountTarget(string value) => new(value);

    internal class DiscountTargetSerializer : JsonConverter<DiscountTarget>
    {
        public override DiscountTarget Read(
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
            return new DiscountTarget(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            DiscountTarget value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override DiscountTarget ReadAsPropertyName(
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
            return new DiscountTarget(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            DiscountTarget value,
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
        public const string Base = "base";

        public const string Line = "line";

        public const string Subscription = "subscription";
    }
}
