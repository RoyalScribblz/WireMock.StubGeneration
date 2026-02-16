using System.Text.Json;
using OpenApiStub.Generation.Models;

namespace OpenApiStub.Generation.Parsing;

internal static class OpenApiSchemaModelFactory
{
    public static List<OpenApiSchemaModel> Create(IReadOnlyDictionary<string, JsonElement> componentSchemas)
    {
        var models = new List<OpenApiSchemaModel>();

        foreach (var (name, schema) in componentSchemas)
        {
            if (TryCreateEnumSchema(name, schema, out var enumSchema))
            {
                models.Add(enumSchema);
                continue;
            }

            var properties = new List<OpenApiPropertyModel>();
            var required = ReadRequiredSet(schema);

            if (schema.TryGetProperty("properties", out var propertyCollection) && propertyCollection.ValueKind == JsonValueKind.Object)
            {
                foreach (var propertyNode in propertyCollection.EnumerateObject())
                {
                    var propertyType = OpenApiClrTypeMapper.Resolve(propertyNode.Value);
                    var isRequired = required.Contains(propertyNode.Name);
                    var nullableBySchema =
                        propertyNode.Value.TryGetProperty("nullable", out var nullableNode) &&
                        nullableNode.ValueKind == JsonValueKind.True;

                    var isNullable = !isRequired || nullableBySchema;
                    if (propertyType.IsCollection)
                    {
                        isNullable = !isRequired;
                    }

                    properties.Add(new OpenApiPropertyModel(
                        propertyNode.Name,
                        propertyType.TypeName,
                        isNullable,
                        propertyType.IsValueType,
                        propertyType.IsCollection));
                }
            }

            models.Add(new OpenApiSchemaModel(name, properties, IsEnum: false, EnumValues: []));
        }

        return models;
    }

    private static HashSet<string> ReadRequiredSet(JsonElement schema)
    {
        var required = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        if (!schema.TryGetProperty("required", out var requiredNode) || requiredNode.ValueKind != JsonValueKind.Array)
        {
            return required;
        }

        foreach (var item in requiredNode.EnumerateArray())
        {
            if (item.ValueKind != JsonValueKind.String)
            {
                continue;
            }
            
            var name = item.GetString();
            if (!string.IsNullOrWhiteSpace(name))
            {
                required.Add(name);
            }
        }

        return required;
    }

    private static bool TryCreateEnumSchema(string name, JsonElement schema, out OpenApiSchemaModel enumSchema)
    {
        enumSchema = null!;

        if (!schema.TryGetProperty("enum", out var enumNode) || enumNode.ValueKind != JsonValueKind.Array)
        {
            return false;
        }

        var enumValues = enumNode
            .EnumerateArray()
            .Where(item => item.ValueKind == JsonValueKind.String)
            .Select(item => item.GetString())
            .Where(value => !string.IsNullOrWhiteSpace(value))
            .Cast<string>()
            .ToList();

        enumSchema = new OpenApiSchemaModel(name, Properties: [], IsEnum: true, EnumValues: enumValues);
        return true;
    }
}
