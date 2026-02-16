using OpenApiStub.Generation;

namespace WireMock.OpenApi.StubGenerator;

public sealed class OpenApiWireMockStubGenerator
{
    private readonly OpenApiSpecificationReader _specificationReader = new();
    private readonly WireMockStubClassGenerator _stubClassGenerator = new();
    private readonly GeneratedStubWriter _stubWriter = new();

    public IReadOnlyList<GeneratedSourceFile> Generate(string openApiFilePath, string targetNamespace)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(openApiFilePath);
        ArgumentException.ThrowIfNullOrWhiteSpace(targetNamespace);

        var document = _specificationReader.ReadFromFile(openApiFilePath);
        var generatedClasses = _stubClassGenerator.Generate(document, targetNamespace);

        return generatedClasses
            .Select(generated => new GeneratedSourceFile(
                generated.ClassName,
                generated.FileName,
                generated.SourceCode))
            .ToList();
    }

    public void GenerateToDirectory(string openApiFilePath, string targetNamespace, string outputDirectory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(outputDirectory);

        var document = _specificationReader.ReadFromFile(openApiFilePath);
        var generatedClasses = _stubClassGenerator.Generate(document, targetNamespace);
        _stubWriter.WriteToDirectory(generatedClasses, outputDirectory);
    }
}
