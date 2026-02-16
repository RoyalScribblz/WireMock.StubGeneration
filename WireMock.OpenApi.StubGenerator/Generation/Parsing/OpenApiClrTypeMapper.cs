using System.Text.Json;

namespace OpenApiStub.Generation.Parsing;

internal static class OpenApiClrTypeMapper
{
    public static (string TypeName, bool IsValueType, bool IsCollection) Resolve(JsonElement schema)
    {
        if (schema.TryGetProperty("$ref", out var refNode) && refNode.ValueKind == JsonValueKind.String)
        {
            var schemaName = OpenApiReferenceUtility.TryReadComponentSchemaName(refNode.GetString());
            if (!string.IsNullOrWhiteSpace(schemaName))
            {
                return (schemaName, false, false);
            }
        }

        if (schema.TryGetProperty("type", out var typeNode) && typeNode.ValueKind == JsonValueKind.String)
        {
            var type = typeNode.GetString();
            switch (type)
            {
                case "integer":
                    return ResolveIntegerType(schema);
                case "number":
                    return ResolveNumberType(schema);
                case "boolean":
                    return ("bool", true, false);
                case "string":
                    return ResolveStringType(schema);
                case "array":
                {
                    if (schema.TryGetProperty("items", out var items) && items.ValueKind == JsonValueKind.Object)
                    {
                        var itemType = Resolve(items);
                        return ($"IEnumerable<{itemType.TypeName}>", false, true);
                    }

                    return ("IEnumerable<object>", false, true);
                }
                case "object":
                    return ResolveObjectType(schema);
            }
        }

        return schema.TryGetProperty("properties", out _)
            ? ("object", false, false)
            : ("string", false, false);
    }

    private static (string TypeName, bool IsValueType, bool IsCollection) ResolveIntegerType(JsonElement schema)
    {
        if (!schema.TryGetProperty("format", out var formatNode) || formatNode.ValueKind != JsonValueKind.String)
        {
            return ("int", true, false);
        }

        return formatNode.GetString() switch
        {
            "int64" => ("long", true, false),
            "int32" => ("int", true, false),
            _ => ("int", true, false),
        };
    }

    private static (string TypeName, bool IsValueType, bool IsCollection) ResolveNumberType(JsonElement schema)
    {
        if (!schema.TryGetProperty("format", out var formatNode) || formatNode.ValueKind != JsonValueKind.String)
        {
            return ("decimal", true, false);
        }

        return formatNode.GetString() switch
        {
            "float" => ("float", true, false),
            "decimal" => ("decimal", true, false),
            _ => ("decimal", true, false),
        };
    }

    private static (string TypeName, bool IsValueType, bool IsCollection) ResolveStringType(JsonElement schema)
    {
        if (!schema.TryGetProperty("format", out var formatNode) || formatNode.ValueKind != JsonValueKind.String)
        {
            return ("string", false, false);
        }

        return formatNode.GetString() switch
        {
            "uuid" => ("Guid", true, false),
            "date-time" => ("DateTimeOffset", true, false),
            "date" => ("DateOnly", true, false),
            "time" => ("TimeOnly", true, false),
            "byte" => ("byte[]", false, false),
            "binary" => ("byte[]", false, false),
            "uri" => ("Uri", false, false),
            _ => ("string", false, false),
        };
    }

    private static (string TypeName, bool IsValueType, bool IsCollection) ResolveObjectType(JsonElement schema)
    {
        if (!schema.TryGetProperty("additionalProperties", out var additionalProperties))
        {
            return ("object", false, false);
        }

        if (additionalProperties.ValueKind == JsonValueKind.True)
        {
            return ("Dictionary<string, object>", false, false);
        }

        if (additionalProperties.ValueKind == JsonValueKind.Object)
        {
            var valueType = Resolve(additionalProperties).TypeName;
            return ($"Dictionary<string, {valueType}>", false, false);
        }

        return ("object", false, false);
    }
}
