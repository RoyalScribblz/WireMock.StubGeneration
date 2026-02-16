namespace OpenApiStub.Generation.Parsing;

internal static class OpenApiReferenceUtility
{
    public static string? TryReadComponentSchemaName(string? refValue)
    {
        if (string.IsNullOrWhiteSpace(refValue))
        {
            return null;
        }

        const string prefix = "#/components/schemas/";
        if (!refValue.StartsWith(prefix, StringComparison.Ordinal))
        {
            return null;
        }

        return refValue[prefix.Length..];
    }
}
