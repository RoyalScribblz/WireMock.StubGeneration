namespace OpenApiStub.Generation.CodeGen;

internal static class CSharpStringEscaper
{
    public static string Escape(string value)
    {
        return value
            .Replace("\\", @"\\")
            .Replace("\"", "\\\"")
            .Replace("\r", "\\r")
            .Replace("\n", "\\n");
    }
}
