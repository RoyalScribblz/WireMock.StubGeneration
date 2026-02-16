namespace OpenApiStub.Generation.Models;

public sealed record OpenApiPropertyModel(
    string Name,
    string TypeName,
    bool IsNullable,
    bool IsValueType,
    bool IsCollection);
