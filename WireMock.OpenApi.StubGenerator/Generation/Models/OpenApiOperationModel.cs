namespace OpenApiStub.Generation.Models;

public sealed record OpenApiOperationModel(
    string OperationId,
    string HttpMethod,
    string Path,
    IReadOnlyList<OpenApiQueryParameterModel> QueryParameters,
    string? RequestBodyTypeName,
    bool RequestBodyRequired,
    string? ResponseBodyTypeName,
    int ResponseStatusCode,
    string ResponseContentType);
