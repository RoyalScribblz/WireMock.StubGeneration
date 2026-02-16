using System.Text.Json;
using OpenApiStub.Generation.Models;
using OpenApiStub.Generation.Parsing;

namespace OpenApiStub.Generation;

public sealed class OpenApiSpecificationReader
{
    public OpenApiDocumentModel ReadFromFile(string filePath)
    {
        using var stream = File.OpenRead(filePath);
        using var document = JsonDocument.Parse(stream);

        var root = document.RootElement;
        var apiName = OpenApiApiNameResolver.Resolve(root);
        var componentSchemas = OpenApiComponentSchemaRepositoryBuilder.Build(root);
        var schemas = OpenApiSchemaModelFactory.Create(componentSchemas);
        var operations = OpenApiOperationModelFactory.Create(root, componentSchemas);

        return new OpenApiDocumentModel(apiName, operations, schemas);
    }
}
