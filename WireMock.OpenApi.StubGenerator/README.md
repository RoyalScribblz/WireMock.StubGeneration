# WireMock.OpenApi.StubGenerator

Generates WireMock stub classes and DTOs from an OpenAPI specification.

## Usage

```csharp
using WireMock.OpenApi.StubGenerator;

var generator = new OpenApiWireMockStubGenerator();
var files = generator.Generate(
    openApiFilePath: "openapi.json",
    targetNamespace: "Generated.WireMockStubs");

generator.GenerateToDirectory(
    openApiFilePath: "openapi.json",
    targetNamespace: "Generated.WireMockStubs",
    outputDirectory: "GeneratedStubs");
```
