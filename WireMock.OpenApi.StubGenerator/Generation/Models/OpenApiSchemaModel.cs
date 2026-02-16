namespace OpenApiStub.Generation.Models;

public sealed record OpenApiSchemaModel(
    string Name,
    IReadOnlyList<OpenApiPropertyModel> Properties,
    bool IsEnum,
    IReadOnlyList<string> EnumValues);
