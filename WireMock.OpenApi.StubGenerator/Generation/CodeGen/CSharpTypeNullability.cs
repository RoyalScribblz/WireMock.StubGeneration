namespace OpenApiStub.Generation.CodeGen;

internal static class CSharpTypeNullability
{
    public static bool IsValueType(string typeName)
    {
        return typeName is
            "int" or
            "long" or
            "float" or
            "double" or
            "decimal" or
            "bool" or
            "Guid" or
            "DateTimeOffset" or
            "DateOnly" or
            "TimeOnly";
    }

    public static string MakeNullable(string typeName, bool isValueType, bool isCollection)
    {
        if (isCollection)
        {
            return typeName;
        }

        if (isValueType)
        {
            return typeName + "?";
        }

        if (typeName.EndsWith('?'))
        {
            return typeName;
        }

        return typeName + "?";
    }
}
