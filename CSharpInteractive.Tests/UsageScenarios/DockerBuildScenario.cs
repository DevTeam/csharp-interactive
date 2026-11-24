// ReSharper disable StringLiteralTypo
// ReSharper disable ObjectCreationAsStatement
// ReSharper disable ReturnValueOfPureMethodIsNotUsed
namespace CSharpInteractive.Tests.UsageScenarios;

using System.Diagnostics.CodeAnalysis;

[CollectionDefinition("Integration", DisableParallelization = true)]
[Trait("Integration", "True")]
[Trait("Docker", "True")]
public class DockerBuildScenario(ITestOutputHelper output) : BaseScenario(output)
{
    [SuppressMessage("Usage", "xUnit1004:Test methods should not be skipped")]
    [Fact(Skip = "")]
    public void Run()
    {
        // $visible=true
        // $tag=06 Docker CLI
        // $priority=02
        // $description=Building an image
        // {
        // ## using HostApi;

        // Creates a Dockerfile in the current directory
        File.WriteAllText("Dockerfile", "FROM mcr.microsoft.com/dotnet/sdk\nRUN dotnet --version\n");

        // Builds the image from the Dockerfile
        var result = new DockerBuild()
            .WithPath(".")
            .WithTags("my-image:1.0")
            .Run().EnsureSuccess();
        // }
    }
}
