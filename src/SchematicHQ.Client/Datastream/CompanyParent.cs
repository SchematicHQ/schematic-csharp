using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace SchematicHQ.Client.Datastream
{
    /// <summary>
    /// The parent company id the datastream sends on a child company.
    /// </summary>
    /// <remarks>
    /// The generated <see cref="RulesengineCompany"/> has no parent_id property yet, so
    /// the id rides in the model's extension data, which the rules engine payload
    /// already serializes. Once a regeneration adds the property, read and write it
    /// here instead and drop <see cref="AddParentIdProperty"/>.
    /// </remarks>
    internal static class CompanyParent
    {
        internal const string Field = "parent_id";

        private static readonly FieldInfo ExtensionDataField = typeof(RulesengineCompany)
          .GetFields(BindingFlags.Instance | BindingFlags.NonPublic)
          .First(f => f.GetCustomAttribute<JsonExtensionDataAttribute>() != null);

        internal static string? GetParentId(this RulesengineCompany company)
        {
            if (ExtensionData(company).TryGetValue(Field, out var value) && value.ValueKind == JsonValueKind.String)
            {
                var id = value.GetString();
                return string.IsNullOrEmpty(id) ? null : id;
            }
            return null;
        }

        // Records copied with `with` share this dictionary, so only set it on a
        // company the caller has just built or deserialized.
        internal static void SetParentId(this RulesengineCompany company, string? parentId)
        {
            var data = ExtensionData(company);
            if (string.IsNullOrEmpty(parentId))
            {
                data.Remove(Field);
                return;
            }
            data[Field] = JsonSerializer.SerializeToElement(parentId);
        }

        /// <summary>
        /// Maps parent_id onto <see cref="RulesengineCompany"/> for serializer options
        /// that, unlike the generated client's, do not read the model's extension data:
        /// the datastream's company parser and the Redis cache.
        /// </summary>
        internal static void AddParentIdProperty(JsonTypeInfo typeInfo)
        {
            if (typeInfo.Type != typeof(RulesengineCompany) || typeInfo.Properties.Any(p => p.Name == Field))
            {
                return;
            }

            var property = typeInfo.CreateJsonPropertyInfo(typeof(string), Field);
            property.Get = company => ((RulesengineCompany)company).GetParentId();
            property.Set = (company, value) => ((RulesengineCompany)company).SetParentId((string?)value);
            property.ShouldSerialize = (_, value) => value != null;
            typeInfo.Properties.Add(property);
        }

        internal static IJsonTypeInfoResolver Resolver() =>
          new DefaultJsonTypeInfoResolver { Modifiers = { AddParentIdProperty } };

        private static IDictionary<string, JsonElement> ExtensionData(RulesengineCompany company) =>
          (IDictionary<string, JsonElement>)ExtensionDataField.GetValue(company)!;
    }
}
