namespace OpenApiStub.Generation.Models;

public sealed record OpenApiDocumentModel(
    string ApiName,
    IReadOnlyList<OpenApiOperationModel> Operations,
    IReadOnlyList<OpenApiSchemaModel> Schemas);
