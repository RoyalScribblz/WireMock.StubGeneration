using OpenApiStub.Generation.CodeGen;
using OpenApiStub.Generation.Models;

namespace OpenApiStub.Generation;

public sealed class WireMockStubClassGenerator
{
    private readonly WireMockDtoClassGenerator _dtoClassGenerator = new();
    private readonly WireMockApiStubClassGenerator _apiStubClassGenerator = new();

    public IReadOnlyList<GeneratedStubClass> Generate(OpenApiDocumentModel document, string targetNamespace)
    {
        var apiClassName = CSharpIdentifierFormatter.EnsureIdentifier(
            CSharpIdentifierFormatter.ToPascalCase(document.ApiName) + "Stub");
        
        var generatedFiles = new List<GeneratedStubClass>
        {
            _dtoClassGenerator.Generate(document.Schemas, targetNamespace, apiClassName + "Dtos"),
            _apiStubClassGenerator.Generate(document.Operations, targetNamespace, apiClassName),
        };

        return generatedFiles;
    }
}
