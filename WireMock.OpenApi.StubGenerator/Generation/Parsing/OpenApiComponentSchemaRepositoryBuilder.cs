using System.Text.Json;

namespace OpenApiStub.Generation.Parsing;

internal static class OpenApiComponentSchemaRepositoryBuilder
{
    public static Dictionary<string, JsonElement> Build(JsonElement root)
    {
        if (!TryGetSchemaCollection(root, out var schemaCollection))
            return new Dictionary<string, JsonElement>(StringComparer.OrdinalIgnoreCase);

        var schemas = new Dictionary<string, JsonElement>(StringComparer.OrdinalIgnoreCase);

        foreach (var schema in schemaCollection.EnumerateObject())
        {
            schemas[schema.Name] = schema.Value.Clone();
        }

        return schemas;
    }

    private static bool TryGetSchemaCollection(JsonElement root, out JsonElement schemaCollection)
    {
        schemaCollection = default;

        if (!root.TryGetProperty("components", out var components))
            return false;

        if (components.ValueKind != JsonValueKind.Object)
            return false;

        if (!components.TryGetProperty("schemas", out schemaCollection))
            return false;

        return schemaCollection.ValueKind == JsonValueKind.Object;
    }
}
