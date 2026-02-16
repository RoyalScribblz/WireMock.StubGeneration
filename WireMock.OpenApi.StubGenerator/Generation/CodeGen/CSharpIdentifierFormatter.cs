namespace OpenApiStub.Generation.CodeGen;

internal static class CSharpIdentifierFormatter
{
    public static string ToPascalCase(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return "Generated";
        }

        var parts = value
            .Split(['-', '_', '.', ' ', '/', '\\'], StringSplitOptions.RemoveEmptyEntries)
            .Select(part => part.Trim())
            .Where(part => part.Length > 0);

        return string.Concat(parts.Select(part => char.ToUpperInvariant(part[0]) + part[1..]));
    }

    public static string ToCamelCase(string value)
    {
        var pascal = ToPascalCase(value);
        if (string.IsNullOrWhiteSpace(pascal))
        {
            return "value";
        }

        return char.ToLowerInvariant(pascal[0]) + pascal[1..];
    }

    public static string EnsureIdentifier(string value)
    {
        var filtered = new string(value.Where(ch => char.IsLetterOrDigit(ch) || ch == '_').ToArray());
        if (string.IsNullOrWhiteSpace(filtered))
        {
            return "GeneratedApi";
        }

        if (!char.IsLetter(filtered[0]) && filtered[0] != '_')
        {
            return "_" + filtered;
        }

        return filtered;
    }
}
