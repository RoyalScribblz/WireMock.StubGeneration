using System.Text.Json;
using OpenApiStub.Generation.CodeGen;

namespace OpenApiStub.Generation.Parsing;

internal static class OpenApiApiNameResolver
{
    private const string DefaultApiName = "GeneratedApi";

    public static string Resolve(JsonElement root)
    {
        return TryGetTitle(root, out var title)
            ? NormalizeApiName(title)
            : DefaultApiName;
    }

    private static bool TryGetTitle(JsonElement root, out string title)
    {
        title = string.Empty;

        if (!root.TryGetProperty("info", out var info) || info.ValueKind != JsonValueKind.Object)
            return false;

        if (!info.TryGetProperty("title", out var titleNode) || titleNode.ValueKind != JsonValueKind.String)
            return false;

        var value = titleNode.GetString();
        if (string.IsNullOrWhiteSpace(value))
            return false;

        title = value;
        return true;
    }

    private static string NormalizeApiName(string title)
    {
        var pascalCaseName = CSharpIdentifierFormatter.ToPascalCase(title);
        return CSharpIdentifierFormatter.EnsureIdentifier(pascalCaseName);
    }
}
