using System.Text.Json;
using OpenApiStub.Generation.Models;

namespace OpenApiStub.Generation.Parsing;

internal static class OpenApiOperationModelFactory
{
    private static readonly HashSet<string> HttpMethods =
    [
        "get", "post", "put", "delete", "patch", "options", "head",
    ];

    public static List<OpenApiOperationModel> Create(
        JsonElement root,
        IReadOnlyDictionary<string, JsonElement> componentSchemas)
    {
        var operations = new List<OpenApiOperationModel>();

        if (!root.TryGetProperty("paths", out var paths) || paths.ValueKind != JsonValueKind.Object)
        {
            return operations;
        }

        foreach (var pathNode in paths.EnumerateObject())
        {
            if (pathNode.Value.ValueKind != JsonValueKind.Object)
            {
                continue;
            }

            foreach (var methodNode in pathNode.Value.EnumerateObject())
            {
                if (!HttpMethods.Contains(methodNode.Name))
                {
                    continue;
                }

                var operationNode = methodNode.Value;
                var operationId = ResolveOperationId(operationNode, methodNode.Name, pathNode.Name);
                var queryParameters = ReadQueryParameters(operationNode);
                var requestBody = ReadRequestBody(operationNode);
                var response = ReadResponse(operationNode, componentSchemas);

                operations.Add(new OpenApiOperationModel(
                    operationId,
                    methodNode.Name.ToUpperInvariant(),
                    pathNode.Name,
                    queryParameters,
                    requestBody.TypeName,
                    requestBody.Required,
                    response.TypeName,
                    response.StatusCode,
                    response.ContentType));
            }
        }

        return operations;
    }

    private static IReadOnlyList<OpenApiQueryParameterModel> ReadQueryParameters(JsonElement operationNode)
    {
        var result = new List<OpenApiQueryParameterModel>();

        if (!operationNode.TryGetProperty("parameters", out var parameters) || parameters.ValueKind != JsonValueKind.Array)
        {
            return result;
        }

        foreach (var parameter in parameters.EnumerateArray())
        {
            if (parameter.ValueKind != JsonValueKind.Object)
            {
                continue;
            }

            if (!parameter.TryGetProperty("in", out var inNode) || inNode.ValueKind != JsonValueKind.String)
            {
                continue;
            }

            if (!string.Equals(inNode.GetString(), "query", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            if (!parameter.TryGetProperty("name", out var nameNode) || nameNode.ValueKind != JsonValueKind.String)
            {
                continue;
            }

            var required = parameter.TryGetProperty("required", out var requiredNode) && requiredNode.ValueKind == JsonValueKind.True;

            var typeName = "string";
            if (parameter.TryGetProperty("schema", out var schemaNode) && schemaNode.ValueKind == JsonValueKind.Object)
            {
                typeName = OpenApiClrTypeMapper.Resolve(schemaNode).TypeName;
            }

            result.Add(new OpenApiQueryParameterModel(nameNode.GetString()!, typeName, required));
        }

        return result;
    }

    private static (string? TypeName, bool Required) ReadRequestBody(
        JsonElement operationNode)
    {
        if (!operationNode.TryGetProperty("requestBody", out var requestBodyNode) || requestBodyNode.ValueKind != JsonValueKind.Object)
        {
            return (null, false);
        }

        var required = requestBodyNode.TryGetProperty("required", out var requiredNode) && requiredNode.ValueKind == JsonValueKind.True;

        if (!requestBodyNode.TryGetProperty("content", out var contentNode) || contentNode.ValueKind != JsonValueKind.Object)
        {
            return (null, required);
        }

        var schema = ReadSchemaForContentType(contentNode, "application/json") ?? ReadSchemaForFirstContent(contentNode);
        if (schema is null)
        {
            return (null, required);
        }

        var resolvedType = OpenApiClrTypeMapper.Resolve(schema.Value).TypeName;
        return (resolvedType, required);
    }

    private static (int StatusCode, string ContentType, string? TypeName) ReadResponse(
        JsonElement operationNode,
        IReadOnlyDictionary<string, JsonElement> componentSchemas)
    {
        if (!operationNode.TryGetProperty("responses", out var responses) || responses.ValueKind != JsonValueKind.Object)
        {
            return (200, "application/json", null);
        }

        var responseNode = SelectResponseNode(responses, out var statusCode);
        if (responseNode is null)
        {
            return (statusCode, "application/json", null);
        }

        if (!responseNode.Value.TryGetProperty("content", out var contentNode) || contentNode.ValueKind != JsonValueKind.Object)
        {
            return (statusCode, "application/json", null);
        }

        var contentType = SelectContentType(contentNode) ?? "application/json";
        var schemaNode = ReadSchemaForContentType(contentNode, contentType);
        if (schemaNode is null)
        {
            return (statusCode, contentType, null);
        }

        var responseType = OpenApiClrTypeMapper.Resolve(schemaNode.Value).TypeName;
        return (statusCode, contentType, responseType);
    }

    private static JsonElement? SelectResponseNode(JsonElement responses, out int statusCode)
    {
        if (TryReadResponse(responses, "200", out var exact200))
        {
            statusCode = 200;
            return exact200;
        }

        if (TryReadResponse(responses, "201", out var exact201))
        {
            statusCode = 201;
            return exact201;
        }

        var first2xx = responses
            .EnumerateObject()
            .Where(x => x.Name.Length == 3 && x.Name.StartsWith('2') && int.TryParse(x.Name, out _))
            .OrderBy(x => x.Name)
            .FirstOrDefault();

        if (!string.IsNullOrWhiteSpace(first2xx.Name))
        {
            statusCode = int.Parse(first2xx.Name);
            return first2xx.Value;
        }

        var first = responses.EnumerateObject().FirstOrDefault();
        if (!string.IsNullOrWhiteSpace(first.Name))
        {
            statusCode = int.TryParse(first.Name, out var parsedStatusCode) ? parsedStatusCode : 200;
            return first.Value;
        }

        statusCode = 200;
        return null;
    }

    private static JsonElement? ReadSchemaForContentType(JsonElement contentNode, string contentType)
    {
        if (!contentNode.TryGetProperty(contentType, out var mediaType) || mediaType.ValueKind != JsonValueKind.Object)
        {
            return null;
        }

        if (!mediaType.TryGetProperty("schema", out var schema) || schema.ValueKind != JsonValueKind.Object)
        {
            return null;
        }

        return schema;
    }

    private static JsonElement? ReadSchemaForFirstContent(JsonElement contentNode)
    {
        foreach (var mediaType in contentNode.EnumerateObject())
        {
            if (mediaType.Value.ValueKind != JsonValueKind.Object)
            {
                continue;
            }

            if (mediaType.Value.TryGetProperty("schema", out var schema) && schema.ValueKind == JsonValueKind.Object)
            {
                return schema;
            }
        }

        return null;
    }

    private static string? SelectContentType(JsonElement contentNode)
    {
        if (contentNode.TryGetProperty("application/json", out _))
        {
            return "application/json";
        }

        if (contentNode.TryGetProperty("text/json", out _))
        {
            return "text/json";
        }

        return contentNode.EnumerateObject().Select(x => x.Name).FirstOrDefault();
    }

    private static string ResolveOperationId(JsonElement operationNode, string method, string path)
    {
        if (operationNode.TryGetProperty("operationId", out var operationIdNode) &&
            operationIdNode.ValueKind == JsonValueKind.String)
        {
            var operationId = operationIdNode.GetString();
            if (!string.IsNullOrWhiteSpace(operationId))
            {
                return operationId;
            }
        }

        var pathPart = path
            .Trim('/')
            .Replace("/", "_")
            .Replace("{", string.Empty)
            .Replace("}", string.Empty);

        if (string.IsNullOrWhiteSpace(pathPart))
        {
            pathPart = "Root";
        }

        return $"{method}_{pathPart}";
    }

    private static bool TryReadResponse(JsonElement responses, string name, out JsonElement response)
    {
        if (responses.TryGetProperty(name, out response) && response.ValueKind == JsonValueKind.Object)
        {
            return true;
        }

        response = default;
        return false;
    }
}
