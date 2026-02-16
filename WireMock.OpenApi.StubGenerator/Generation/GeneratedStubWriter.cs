using OpenApiStub.Generation.Models;

namespace OpenApiStub.Generation;

public sealed class GeneratedStubWriter
{
    public void WriteToDirectory(IReadOnlyCollection<GeneratedStubClass> generatedClasses, string outputDirectory)
    {
        Directory.CreateDirectory(outputDirectory);
        DeleteExistingGeneratedFiles(outputDirectory);

        foreach (var generatedClass in generatedClasses)
        {
            var filePath = Path.Combine(outputDirectory, generatedClass.FileName);
            File.WriteAllText(filePath, generatedClass.SourceCode);
        }
    }

    private static void DeleteExistingGeneratedFiles(string outputDirectory)
    {
        foreach (var existingFile in Directory.EnumerateFiles(outputDirectory, "*.cs"))
        {
            File.Delete(existingFile);
        }
    }
}
