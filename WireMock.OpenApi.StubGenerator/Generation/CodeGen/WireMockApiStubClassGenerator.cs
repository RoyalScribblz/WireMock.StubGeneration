using System.Text;
using OpenApiStub.Generation.Models;

namespace OpenApiStub.Generation.CodeGen;

public sealed class WireMockApiStubClassGenerator
{
    public GeneratedStubClass Generate(
        IReadOnlyList<OpenApiOperationModel> operations,
        string targetNamespace,
        string apiClassName)
    {
        var sourceCode = BuildSource(operations, targetNamespace, apiClassName);
        return new GeneratedStubClass(apiClassName, $"{apiClassName}.g.cs", sourceCode);
    }

    private static string BuildSource(
        IReadOnlyList<OpenApiOperationModel> operations,
        string targetNamespace,
        string apiClassName)
    {
        var sb = new StringBuilder();
        sb.AppendLine("#nullable enable");
        sb.AppendLine();
        sb.AppendLine("using System.Text.Json;");
        sb.AppendLine("using System.Text.Json.Serialization;");
        sb.AppendLine("using WireMock.Matchers;");
        sb.AppendLine("using WireMock.RequestBuilders;");
        sb.AppendLine("using WireMock.ResponseBuilders;");
        sb.AppendLine("using WireMock.Server;");
        sb.AppendLine();
        sb.AppendLine($"namespace {targetNamespace};");
        sb.AppendLine();
        sb.AppendLine($"public static class {apiClassName}");
        sb.AppendLine("{");
        sb.AppendLine("    private static readonly JsonSerializerOptions SerializationOptions = new()");
        sb.AppendLine("    {");
        sb.AppendLine("        Converters = { new JsonStringEnumConverter() },");
        sb.AppendLine("    };");
        sb.AppendLine();

        foreach (var operation in operations)
        {
            sb.Append(GenerateOperationMethod(operation));
            sb.AppendLine();
        }

        sb.AppendLine("}");
        return sb.ToString();
    }

    private static string GenerateOperationMethod(OpenApiOperationModel operation)
    {
        var methodSuffix = operation.HttpMethod.ToLowerInvariant() switch
        {
            "get" => "Get",
            "post" => "Post",
            "put" => "Put",
            "delete" => "Delete",
            "patch" => "Patch",
            "head" => "Head",
            "options" => "Options",
            _ => "Get",
        };

        var methodName = "Setup" + CSharpIdentifierFormatter.ToPascalCase(operation.OperationId);
        var parameters = new List<string> { "WireMockServer server" };

        if (!string.IsNullOrWhiteSpace(operation.RequestBodyTypeName))
        {
            var bodyParamType = operation.RequestBodyRequired
                ? operation.RequestBodyTypeName!
                : operation.RequestBodyTypeName + "?";

            parameters.Add($"{bodyParamType} bodyInput");
        }

        foreach (var queryParameter in operation.QueryParameters)
        {
            var parameterName = CSharpIdentifierFormatter.ToCamelCase(queryParameter.Name);
            if (queryParameter.Required)
            {
                parameters.Add($"{queryParameter.TypeName} {parameterName}");
            }
            else
            {
                var nullableType = CSharpTypeNullability.MakeNullable(
                    queryParameter.TypeName,
                    CSharpTypeNullability.IsValueType(queryParameter.TypeName),
                    queryParameter.TypeName.StartsWith("IEnumerable<", StringComparison.Ordinal));

                parameters.Add($"{nullableType} {parameterName} = null");
            }
        }

        var outputType = operation.ResponseBodyTypeName ?? "object";
        parameters.Add($"{outputType}? bodyOutput = null");
        parameters.Add($"int statusCode = {operation.ResponseStatusCode}");

        var sb = new StringBuilder();
        sb.AppendLine($"    public static void {methodName}(");

        for (var i = 0; i < parameters.Count; i++)
        {
            var terminator = i == parameters.Count - 1 ? ")" : ",";
            sb.AppendLine($"        {parameters[i]}{terminator}");
        }

        sb.AppendLine("    {");
        sb.AppendLine("        ArgumentNullException.ThrowIfNull(server);");

        if (!string.IsNullOrWhiteSpace(operation.RequestBodyTypeName) && operation.RequestBodyRequired)
        {
            sb.AppendLine("        ArgumentNullException.ThrowIfNull(bodyInput);");
        }

        sb.AppendLine("        var requestBuilder = Request.Create()");
        sb.AppendLine($"            .WithPath(\"{CSharpStringEscaper.Escape(operation.Path)}\")");
        sb.AppendLine($"            .Using{methodSuffix}();");
        sb.AppendLine();

        if (!string.IsNullOrWhiteSpace(operation.RequestBodyTypeName))
        {
            if (operation.RequestBodyRequired)
            {
                sb.AppendLine("        var requestBodyJson = JsonSerializer.Serialize(bodyInput, SerializationOptions);");
                sb.AppendLine("        requestBuilder = requestBuilder.WithBody(new JsonMatcher(requestBodyJson));");
            }
            else
            {
                sb.AppendLine("        if (bodyInput is not null)");
                sb.AppendLine("        {");
                sb.AppendLine("            var requestBodyJson = JsonSerializer.Serialize(bodyInput, SerializationOptions);");
                sb.AppendLine("            requestBuilder = requestBuilder.WithBody(new JsonMatcher(requestBodyJson));");
                sb.AppendLine("        }");
            }

            sb.AppendLine();
        }

        foreach (var queryParameter in operation.QueryParameters)
        {
            var parameterName = CSharpIdentifierFormatter.ToCamelCase(queryParameter.Name);

            if (queryParameter.Required)
            {
                sb.AppendLine($"        requestBuilder = requestBuilder.WithParam(\"{queryParameter.Name}\", {parameterName}.ToString()!);");
            }
            else
            {
                sb.AppendLine($"        if ({parameterName} is not null)");
                sb.AppendLine("        {");
                sb.AppendLine($"            requestBuilder = requestBuilder.WithParam(\"{queryParameter.Name}\", {parameterName}.ToString()!);");
                sb.AppendLine("        }");
            }

            sb.AppendLine();
        }

        sb.AppendLine("        var responseBuilder = Response.Create()");
        sb.AppendLine("            .WithStatusCode(statusCode)");
        sb.AppendLine($"            .WithHeader(\"Content-Type\", \"{CSharpStringEscaper.Escape(operation.ResponseContentType)}\");");
        sb.AppendLine();
        sb.AppendLine("        if (bodyOutput is not null)");
        sb.AppendLine("        {");
        sb.AppendLine("            var responseBodyJson = JsonSerializer.Serialize(bodyOutput, SerializationOptions);");
        sb.AppendLine("            responseBuilder = responseBuilder.WithBody(responseBodyJson);");
        sb.AppendLine("        }");
        sb.AppendLine();
        sb.AppendLine("        server");
        sb.AppendLine("            .Given(requestBuilder)");
        sb.AppendLine("            .RespondWith(responseBuilder);");
        sb.AppendLine("    }");

        return sb.ToString();
    }
}
