using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using SchematicHQ.Client.Core;

namespace SchematicHQ.Client;

[JsonConverter(typeof(CreditOverdraftLimitSource.CreditOverdraftLimitSourceSerializer))]
[Serializable]
public readonly record struct CreditOverdraftLimitSource : IStringEnum
{
    public static readonly CreditOverdraftLimitSource Admin = new(Values.Admin);

    public static readonly CreditOverdraftLimitSource Company = new(Values.Company);

    public static readonly CreditOverdraftLimitSource Contract = new(Values.Contract);

    public static readonly CreditOverdraftLimitSource Plan = new(Values.Plan);

    public CreditOverdraftLimitSource(string value)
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
    public static CreditOverdraftLimitSource FromCustom(string value)
    {
        return new CreditOverdraftLimitSource(value);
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

    public static bool operator ==(CreditOverdraftLimitSource value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(CreditOverdraftLimitSource value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(CreditOverdraftLimitSource value) => value.Value;

    public static explicit operator CreditOverdraftLimitSource(string value) => new(value);

    internal class CreditOverdraftLimitSourceSerializer : JsonConverter<CreditOverdraftLimitSource>
    {
        public override CreditOverdraftLimitSource Read(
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
            return new CreditOverdraftLimitSource(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            CreditOverdraftLimitSource value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override CreditOverdraftLimitSource ReadAsPropertyName(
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
            return new CreditOverdraftLimitSource(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            CreditOverdraftLimitSource value,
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
        public const string Admin = "admin";

        public const string Company = "company";

        public const string Contract = "contract";

        public const string Plan = "plan";
    }
}
