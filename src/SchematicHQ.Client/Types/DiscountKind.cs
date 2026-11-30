using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using SchematicHQ.Client.Core;

namespace SchematicHQ.Client;

[JsonConverter(typeof(DiscountKind.DiscountKindSerializer))]
[Serializable]
public readonly record struct DiscountKind : IStringEnum
{
    public static readonly DiscountKind Fixed = new(Values.Fixed);

    public static readonly DiscountKind Percent = new(Values.Percent);

    public DiscountKind(string value)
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
    public static DiscountKind FromCustom(string value)
    {
        return new DiscountKind(value);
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

    public static bool operator ==(DiscountKind value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(DiscountKind value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(DiscountKind value) => value.Value;

    public static explicit operator DiscountKind(string value) => new(value);

    internal class DiscountKindSerializer : JsonConverter<DiscountKind>
    {
        public override DiscountKind Read(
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
            return new DiscountKind(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            DiscountKind value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override DiscountKind ReadAsPropertyName(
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
            return new DiscountKind(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            DiscountKind value,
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
        public const string Fixed = "fixed";

        public const string Percent = "percent";
    }
}
