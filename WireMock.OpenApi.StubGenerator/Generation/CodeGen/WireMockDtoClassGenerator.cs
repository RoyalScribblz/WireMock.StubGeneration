using System.Text;
using OpenApiStub.Generation.Models;

namespace OpenApiStub.Generation.CodeGen;

public sealed class WireMockDtoClassGenerator
{
    public GeneratedStubClass Generate(
        IReadOnlyList<OpenApiSchemaModel> schemas,
        string targetNamespace,
        string fileBaseName)
    {
        var sourceCode = BuildSource(schemas, targetNamespace);
        return new GeneratedStubClass(fileBaseName, $"{fileBaseName}.g.cs", sourceCode);
    }

    private static string BuildSource(IReadOnlyList<OpenApiSchemaModel> schemas, string targetNamespace)
    {
        var sb = new StringBuilder();
        sb.AppendLine("#nullable enable");
        sb.AppendLine();
        sb.AppendLine("using System.Runtime.Serialization;");
        sb.AppendLine("using System.Text.Json.Serialization;");
        sb.AppendLine();
        sb.AppendLine($"namespace {targetNamespace};");
        sb.AppendLine();
        foreach (var schema in schemas)
        {
            if (schema.IsEnum)
            {
                AppendEnum(sb, schema);
                continue;
            }

            sb.AppendLine($"public sealed class {schema.Name}");
            sb.AppendLine("{");
            foreach (var property in schema.Properties)
            {
                var propertyName = CSharpIdentifierFormatter.ToPascalCase(property.Name);
                var propertyType = property.IsNullable
                    ? CSharpTypeNullability.MakeNullable(property.TypeName, property.IsValueType, property.IsCollection)
                    : property.TypeName;

                sb.AppendLine($"    [JsonPropertyName(\"{property.Name}\")]");
                sb.Append($"    public {propertyType} {propertyName} {{ get; init; }}");

                if (!property.IsNullable)
                {
                    if (property.TypeName == "string")
                    {
                        sb.Append(" = string.Empty;");
                    }
                    else if (property.IsCollection)
                    {
                        sb.Append(" = [];");
                    }
                }

                sb.AppendLine();
                sb.AppendLine();
            }
            sb.AppendLine("}");
            sb.AppendLine();
        }

        return sb.ToString();
    }

    private static void AppendEnum(StringBuilder sb, OpenApiSchemaModel schema)
    {
        sb.AppendLine("[JsonConverter(typeof(JsonStringEnumConverter))]");
        sb.AppendLine($"public enum {schema.Name}");
        sb.AppendLine("{");

        var usedNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var enumValue in schema.EnumValues)
        {
            var memberName = CSharpIdentifierFormatter.EnsureIdentifier(CSharpIdentifierFormatter.ToPascalCase(enumValue));
            if (string.IsNullOrWhiteSpace(memberName))
            {
                memberName = "Unknown";
            }

            var uniqueName = memberName;
            var index = 2;
            while (!usedNames.Add(uniqueName))
            {
                uniqueName = memberName + index;
                index++;
            }

            sb.AppendLine($"    [EnumMember(Value = \"{enumValue}\")]");
            sb.AppendLine($"    {uniqueName},");
        }

        sb.AppendLine("}");
        sb.AppendLine();
    }
}
